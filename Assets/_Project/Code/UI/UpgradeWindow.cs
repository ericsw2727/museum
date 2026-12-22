using UnityEngine;

// This panel shares the paint scale and cursor mapping with the in-game HUD.
// Input is processed in Update, never in the multiple IMGUI passes per frame.
public sealed partial class MuseumGame
{
    const float ShopWidth=1100,ShopHeight=690;
    static readonly string[] StatNames={
        "이동 속도","청소 속도","청소 범위","줍기 거리","운반 속도","조립 거리"
    };
    static readonly string[] StatTips={
        "빈손이든 양손 가득이든 발걸음이 빨라져요.",
        "빗자루질과 걸레질이 모두 빨라져요.",
        "같은 방에서 같은 종류의 오염을 한꺼번에!",
        "조금 멀리 떨어진 조각도 손에 쏙 들어와요.",
        "조각을 든 동안 이동 속도에 더해져요.",
        "멀리서도 조립 자리가 보이고 끼울 수 있어요."
    };
    static readonly string[] KitNames={
        "날쌘 운동화","먼지 사냥꾼","회오리 걸레","쭉쭉 집게","쌩쌩 손수레","자석 도자기"
    };
    static readonly string[] Ranks={
        "신입 복원사","견습 복원사","정식 복원사","숙련 복원사","수석 복원사","복원 명인","박물관의 전설"
    };
    int hoveredSlot=-1;
    float selectionTime=-10,openedBookAt;
    static readonly string[] Advice={
        "지각할 땐 이게 최고지!","먼지야, 퇴근해라!","한 번에 싹 밀어 볼까?",
        "저쪽 조각도 내 거야!","깨지면... 또 고치지 뭐!","딱 소리가 나면 성공!"
    };
    bool shopOpen,resumeGrab,waitForRelease;
    int selectedStat,hotButton=-1;
    bool closeHovered,lastLucky,shopPaid;
    Vector2 lastPointer;
    float lastPurchaseAt=-10;
    int lastGain;
    string shopMessage;
    bool shopError,shopMilestone;

    static Rect ShopClose=>new(1029,15,56,56);
    static Rect StatSlot(int i)=>new(76+148*(i%3),126+165*(i/3),138,154);
    static Rect PurchaseBox(bool gamble)=>new(gamble?817:593,450,212,86);
    static float HudScale=>Mathf.Min(Screen.height/720f,Screen.width/1100f);
    static Vector2 PointerPosition(){
        var v=Input.mousePosition;
        return new Vector2(v.x,Screen.height-v.y)/HudScale;
    }
    static Vector2 ShopOrigin=>new((Screen.width/HudScale-ShopWidth)*.5f,(Screen.height/HudScale-ShopHeight)*.5f);
    static Rect OpenButton(float width)=>new(width-161,25,133,42);

    void OpenUpgrades(){
        if(Training||opening||shopOpen)return;
        openedBookAt=Time.unscaledTime;hoveredSlot=-1;selectionTime=-10;
        resumeGrab=Cursor.lockState==CursorLockMode.Locked;
        if(!testing)Lock(false);
        shopOpen=true;moving=working=false;
        hotButton=-1;closeHovered=false;lastPurchaseAt=-10;
        lastPointer=PointerPosition()-ShopOrigin;
        noticeUntil=rewardUntil=0;
        sound.Play("grab");
    }
    void CloseUpgrades(){
        shopOpen=false;
        if(!testing){
            waitForRelease=Input.GetMouseButton(0);
            Lock(resumeGrab && !Reopened);
            Input.ResetInputAxes();
        }
    }
    bool HandleShopInput(){
        if(!Input.GetMouseButton(0))waitForRelease=false;
        bool toggle=Input.GetKeyDown(KeyCode.U);
        bool click=Input.GetMouseButtonDown(0);
        if(!shopOpen){
            bool hit=click && Cursor.lockState!=CursorLockMode.Locked &&
                OpenButton(Screen.width/HudScale).Contains(PointerPosition());
            if(!Training && (toggle||hit)){OpenUpgrades();return true;}
            return false;
        }
        if(toggle||Input.GetKeyDown(KeyCode.Escape)){CloseUpgrades();return true;}
        Vector2 pointer=PointerPosition()-ShopOrigin;
        if(click || (pointer-lastPointer).sqrMagnitude>.3f){
            ShopPointer(pointer,click);
            if(click)return true;
        }
        int dx=0,dy=0;
        if(Input.GetKeyDown(KeyCode.UpArrow)||Input.GetKeyDown(KeyCode.W))dy=-1;
        if(Input.GetKeyDown(KeyCode.DownArrow)||Input.GetKeyDown(KeyCode.S))dy=1;
        if(Input.GetKeyDown(KeyCode.LeftArrow)||Input.GetKeyDown(KeyCode.A))dx=-1;
        if(Input.GetKeyDown(KeyCode.RightArrow)||Input.GetKeyDown(KeyCode.D))dx=1;
        if(dx!=0 || dy!=0){
            SelectSlot((selectedStat/3+dy+2)%2*3+(selectedStat%3+dx+3)%3);
            hoveredSlot=-1;closeHovered=false;
        }
        if(Input.GetKeyDown(KeyCode.F))BuyUpgrade((Stat)selectedStat,false);
        else if(Input.GetKeyDown(KeyCode.G))BuyUpgrade((Stat)selectedStat,true);
        return true;
    }
    void SelectSlot(int slot){
        if(slot==selectedStat)return;
        selectedStat=slot;selectionTime=Time.unscaledTime;
        hotButton=-1;lastPurchaseAt=-10;
    }
    void ShopPointer(Vector2 point,bool click){
        if(!shopOpen)return;
        lastPointer=point;
        closeHovered=ShopClose.Contains(point);
        if(closeHovered && click){CloseUpgrades();return;}
        hoveredSlot=hotButton=-1;
        for(int i=0;i<UpgradeBook.Count;i++){
            if(!StatSlot(i).Contains(point))continue;
            hoveredSlot=i;
            // Crossing the intervening page on the way to a button must never change the purchase.
            if(click)SelectSlot(i);
            return;
        }
        if(gear[(Stat)selectedStat]>=UpgradeBook.Limit)return;
        if(PurchaseBox(false).Contains(point))hotButton=0;
        if(PurchaseBox(true).Contains(point))hotButton=1;
        if(click && hotButton>=0)BuyUpgrade((Stat)selectedStat,hotButton==1);
    }
    static string StatValue(UpgradeBook levels,Stat stat,int gain=0){
        int n=levels.Units(stat,gain);
        if(stat==Stat.Pickup||stat==Stat.Radius||stat==Stat.Fit)
            return (stat==Stat.Fit?"+":"")+(n/100f).ToString("F2",System.Globalization.CultureInfo.InvariantCulture)+" m";
        return "+"+n+"%";
    }

    void BuyUpgrade(Stat stat,bool gamble){
        if(!shopOpen||Training||gear[stat]>=UpgradeBook.Limit)return;
        int old=gear[stat];
        int oldGrade=gear.Total/UpgradeBook.Limit;
        selectedStat=(int)stat;
        lastPurchaseAt=Time.unscaledTime;
        lastLucky=gamble;
        shopMilestone=false;
        string name=StatNames[selectedStat];
        shopPaid=gear.TryBuy(stat,gamble,ref coins,out lastGain);
        shopError=!shopPaid || lastGain==0;
        if(!shopPaid)shopMessage=$"{UpgradeBook.Price-coins}코인이 더 필요해요!";
        else if(lastGain==0)shopMessage="꽝!  내 코인 돌려줘...";
        else{
            shopMilestone=gear[stat]/10>old/10 || oldGrade!=gear.Total/UpgradeBook.Limit;
            shopMessage=gear.Total==UpgradeBook.TotalLimit?"반장님, 제가 해냈어요!":
                gear[stat]==UpgradeBook.Limit?name+" 최고 단계!":
                oldGrade!=gear.Total/UpgradeBook.Limit?Ranks[gear.Total/UpgradeBook.Limit]+" 승급!":
                shopMilestone?name+"  "+gear[stat]/10*10+"단계 돌파!":
                (gamble?"대박!   ":"성공!   ")+name+"  +"+lastGain+"단계";
        }
        sound.Play(shopError?"miss":shopMilestone?"open":"upgrade");
    }
}
