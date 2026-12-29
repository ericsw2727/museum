using UnityEngine;

// A two-page equipment journal. Controls use the same untransformed page
// coordinates as UpgradeWindow, including at non-16:9 window sizes.
public sealed partial class MuseumGame
{
    static readonly Color Vermilion=MapInk(0xc8381f), DeepJade=MapInk(0x07514c),
        PaperWhite=MapInk(0xfff8e8),BookBrown=MapInk(0x805938),Ochre=MapInk(0xe59617);
    bool FullBook=>gear.Total==UpgradeBook.TotalLimit;
    bool ShowingResult=>Time.unscaledTime-lastPurchaseAt<(shopMilestone?3.2f:2.1f);
    void DrawShopShortcut(){
        float w=Training?120:267,x=W-w-20;
        FieldStock(x,21,w,49,FieldTeal);
        Prize(0,x-8,17,55);
        FieldText(x+44,22,w>130?75:69,44,coins.ToString(),coins>9999?19:24,FieldGold,true);
        if(Training)return;
        Rect b=OpenButton(W);
        Panel(b.x-6,24,143,43,FieldGold,4);
        FieldKey(b.x,34,27,"U");
        FieldText(b.x+31,25,102,40,FullBook?"강화 완료":"장비 강화",21,FieldInk,true);
    }
    void PageRule(float x,float y,float w){
        for(int i=0;i<w-4;i+=11)Panel(x+i,y,7,2,FieldRule,0);
    }
    void PaperTitle(){
        var save=TiltAt(195,88,-3);
        StampLine(103,97,182,-1,FieldGold,13);
        StampLine(127,110,134,-1,Vermilion,3);
        FieldText(103,48,182,70,"장비 강화",42,FieldInk,true);
        GUI.matrix=save;
        save=TiltAt(408,83,1.8f);
        Panel(327,62,181,45,FieldInk,6);
        Panel(330,65,175,38,DeepJade,4);
        Prize(0,312,55,56);
        FieldText(365,63,132,41,coins.ToString("N0",System.Globalization.CultureInfo.InvariantCulture)+" 코인",23,FieldGold,true);
        GUI.matrix=save;

        var close=ShopClose;
        save=TiltAt(close.center.x,close.center.y,closeHovered?11:5,closeHovered?1.1f:1);
        Panel(close.x,close.y+4,56,55,FieldInk,13);
        Panel(close.x,close.y,56,55,FieldInk,13);
        Panel(close.x+4,close.y+4,48,46,closeHovered?MapInk(0xff713d):FieldRed,10);
        var cross=TiltAt(close.center.x,close.center.y,45);
        Panel(close.x+11,close.y+24,34,8,PaperWhite,2);
        Panel(close.x+24,close.y+11,8,34,PaperWhite,2);
        GUI.matrix=cross;GUI.matrix=save;
    }
    void Sticker(int i){
        var slot=StatSlot(i);
        float x=slot.x, y=slot.y, cx=slot.center.x;
        bool active=i==selectedStat,hot=i==hoveredSlot;
        int lv=gear[(Stat)i];
        bool max=lv==UpgradeBook.Limit;
        var save=TiltAt(cx,y+76,active?-3.4f:hot?2.4f:0);
        if(active||hot){
            Panel(x+3,y+5,138,154,new Color(.21f,.1f,.03f,.28f),10);
            Panel(x-1,y-1,140,156,FieldInk,10);
            Panel(x+3,y+3,132,148,active?FieldGold:PaperWhite,7);
            Panel(x+8,y+8,122,138,active?MapInk(0xffdb63):FieldPage,5);
        }
        float bounce=hot&&!active?5:0;
        if(active)bounce+=3+2*Mathf.Sin(Time.unscaledTime*3);
        KitArt(i,x+13,y+7-bounce,112,86+bounce);
        if(active){
            StampLine(x+3,y+35,14,-167,FieldInk,4);
            StampLine(x+7,y+27,19,-137,FieldInk,4);
            StampLine(x+16,y+19,13,-109,FieldInk,4);
        }
        FieldText(x-1,y+91,140,31,StatNames[i],21,FieldInk,true);
        if(max){
            var m=TiltAt(cx,y+134,-5);
            Panel(cx-38,y+121,76,24,Vermilion,2);
            FieldText(cx-38,y+120,76,26,"MAX",19,PaperWhite,true);
            GUI.matrix=m;
        }else{
            FieldText(x+8,y+119,122,27,"Lv. "+lv,18,active?Vermilion:DeepJade,true);
        }
        GUI.matrix=save;
    }
    void BookMeter(float x,float y,float width,int value,int limit){
        float segment=width/6;
        float progress=value*6f/limit;
        Panel(x-2,y-2,width+4,16,FieldInk,4);
        for(int i=0;i<6;i++){
            float w=segment-2,at=x+i*segment+1;
            Panel(at,y,w,12,MapInk(0xcdb797),2);
            float amount=w*Mathf.Clamp01(progress-i);
            if(amount>.01f)Panel(at,y,amount,12,value==limit?FieldGold:MapInk(0x18bba4),2);
        }
    }
    void BookRank(){
        PageRule(76,460,433);
        int rank=gear.Total/UpgradeBook.Limit;
        bool feedback=ShowingResult;
        int pose=feedback?(shopError?2:1):FullBook?1:0;
        float t=Time.unscaledTime-lastPurchaseAt;
        float jolt=t<.55f?Mathf.Sin(t*16)*14*(1-t/.55f):0;
        var save=TiltAt(134,536,-6+jolt);
        CrewStamp(pose,45,464-Mathf.Abs(jolt),167,147);
        GUI.matrix=save;
        string quote=feedback?shopMessage:FullBook?"반장님, 제가 해냈어요!":Advice[selectedStat];
        Panel(211,477,298,48,FieldInk,19);
        var tail=TiltAt(214,505,44);
        Panel(203,498,19,19,FieldInk,1);
        Panel(208,501,15,14,PaperWhite,1);
        GUI.matrix=tail;
        Panel(214,480,292,42,PaperWhite,16);
        FieldText(217,478,286,46,quote,19,feedback&&shopError?Vermilion:FieldInk,true);
        FieldText(217,528,170,35,Ranks[rank],23,DeepJade);
        FieldText(382,528,136,35,$"{gear.Total} / {UpgradeBook.TotalLimit}",20,FieldInk,true);
        BookMeter(218,567,286,gear.Total,UpgradeBook.TotalLimit);
    }
    void GearPortrait(Stat stat,bool max){
        var t=Time.unscaledTime;
        float age=t-selectionTime;
        float since=t-lastPurchaseAt;
        int i=(int)stat;
        FieldText(599,56,228,53,StatNames[i],35,FieldInk);
        FieldText(871,62,150,39,$"Lv. {gear[stat]} / {UpgradeBook.Limit}",23,DeepJade,true);
        BookMeter(879,100,136,gear[stat],UpgradeBook.Limit);
        GUI.DrawTexture(new Rect(580,116,462,186),fieldBlast,ScaleMode.StretchToFill);
        float enter=age<.26f?Mathf.Sin(age*12)*.15f:0;
        float kick=since<.46f?Mathf.Sin(since*13)*Mathf.Pow(1-since/.46f,2):0;
        float rot=shopError?kick*24:kick*-14;
        float bob=testing?0:3*Mathf.Sin(t*2.7f);
        var save=TiltAt(810,205,rot+(testing?0:2*Mathf.Sin(t*2)),1+enter+kick*.27f);
        KitArt(i,676,113+bob,265,185);
        GUI.matrix=save;
        save=TiltAt(943,274,-6);
        Panel(867,253,153,37,FieldInk,2);
        FieldText(867,252,153,38,KitNames[i],20,PaperWhite,true);
        GUI.matrix=save;
        if(max){
            save=TiltAt(657,166,-13);
            Panel(597,135,120,57,Vermilion,3);
            Panel(601,139,112,49,PaperWhite,2);
            Panel(604,142,106,43,Vermilion,1);
            FieldText(602,138,111,51,"MAX",33,PaperWhite,true);
            GUI.matrix=save;
        }
        FieldText(586,303,449,38,StatTips[i],19,FieldInk,true);
        PageRule(597,345,425);
    }
    void BookEffect(Stat stat){
        bool lucky=hotButton==1;
        int gain=gear.Gain(stat,lucky);
        FieldText(586,352,186,30,"현재 효과",17,BookBrown,true);
        FieldText(586,375,186,58,StatValue(gear,stat),31,FieldInk,true);
        float xx=788+(lucky?4:0);
        Panel(xx,398,38,8,FieldInk,2);
        StampLine(xx+24,384,25,40,FieldInk,7);
        StampLine(xx+20,414,25,-40,FieldInk,7);
        FieldText(843,352,186,30,lucky?"도박 성공 시":"확정 강화 후",17,lucky?Vermilion:DeepJade,true);
        StampLine(873,413,127,-2,FieldGold,11);
        FieldText(843,375,186,58,StatValue(gear,stat,gain),34,lucky?Vermilion:DeepJade,true);
    }
    void BookAction(Stat stat,bool gamble){
        bool available=coins>=UpgradeBook.Price;
        bool hot=hotButton==(gamble?1:0);
        bool pressed=Time.unscaledTime-lastPurchaseAt<.12f && lastLucky==gamble;
        var r=PurchaseBox(gamble);
        float x=r.x,y=r.y+(pressed?4:hot?-3:0);
        var save=TiltAt(r.center.x,r.center.y,hot?(gamble?1.5f:-1.5f):0);
        Color fill=available?(gamble?FieldGold:MapInk(0x58d7b4)):MapInk(0xcfc3ac);
        Color edge=available?(gamble?MapInk(0xd76821):MapInk(0x11766e)):MapInk(0x94816c);
        Panel(x,r.y+6,r.width,r.height,FieldInk,12);
        Panel(x,y,r.width,r.height,FieldInk,12);
        Panel(x+4,y+5,r.width-8,r.height-5,edge,8);
        Panel(x+4,y+4,r.width-8,r.height-11,hot&&available?Color.Lerp(fill,PaperWhite,.18f):fill,8);
        Panel(x+11,y+6,r.width-22,4,new Color(1,1,1,.55f),2);
        FieldKey(x+9,y+9,27,gamble?"G":"F");
        var tilt=TiltAt(x+52,y+44,hot?Mathf.Sin(Time.unscaledTime*12)*8:0);
        Prize(gamble?2:1,x+19,y+17,57);
        GUI.matrix=tilt;
        FieldText(x+76,y+9,126,37,gamble?"도박 강화":"확정 강화",23,FieldInk,true);
        FieldText(x+76,y+43,53,30,"+"+gear.Gain(stat,gamble),23,FieldInk,true);
        Panel(x+128,y+46,2,22,new Color(.22f,.1f,0,.38f),0);
        Prize(0,x+137,y+44,26);
        FieldText(x+164,y+42,37,32,UpgradeBook.Price.ToString(),20,FieldInk,true);
        GUI.matrix=save;
    }
    void GearChoice(){
        var stat=(Stat)selectedStat;
        bool max=gear[stat]==UpgradeBook.Limit;
        GearPortrait(stat,max);
        if(max){
            FieldText(588,355,442,36,"최종 효과",20,DeepJade,true);
            StampLine(740,423,138,-3,FieldGold,13);
            FieldText(588,377,442,66,StatValue(gear,stat),43,FieldInk,true);
            var seal=TiltAt(808,511,-4);
            Color c=FieldRed;
            Panel(628,467,361,93,c,6);
            Panel(632,471,353,85,FieldPage,4);
            Panel(637,476,343,75,c,2);
            Panel(640,479,337,69,FieldPage,2);
            FieldText(642,477,333,70,FullBook?"박물관의 전설":"최고 단계 달성!",37,Vermilion,true);
            GUI.matrix=seal;
            return;
        }
        BookEffect(stat);
        BookAction(stat,false);BookAction(stat,true);
        string info=coins<UpgradeBook.Price?"유물 한 점을 완성하면 30코인을 받아요!":"도박 성공률 50%   /   실패해도 현재 단계는 유지돼요.";
        if(ShowingResult)info=lastGain>0?StatNames[(int)stat]+"   +"+lastGain+"단계     /     30코인 사용":
            (!shopPaid?"보유 코인이 부족해요.":"도박 실패!   단계 유지   /   30코인 사용");
        FieldText(581,550,454,36,info,17,ShowingResult && shopError?Vermilion:BookBrown,true);
    }
    void ShopConfetti(){
        if(lastGain==0)return;
        float elapsed=Time.unscaledTime-lastPurchaseAt;
        if(elapsed>2.6f)return;
        var save=GUI.matrix;
        if(elapsed<.8f)for(int i=0;i<12;i++){
            float a=i*Mathf.PI/6,d=58+(53+i%3*23)*Mathf.Sin(elapsed*2);
            float size=(1-elapsed/.8f)*36;
            Icon("sparkle",809+Mathf.Cos(a)*d-size/2,204+Mathf.Sin(a)*.7f*d-size/2,size);
        }
        if(!shopMilestone)return;
        for(int i=0;i<(FullBook?116:45);i++){
            float u=(elapsed-(i%13)*.037f)/(FullBook?2.08f:1.48f);
            if(u<0||u>1)continue;
            float y=ShopHeight-12-((i*47)%218+481)*4*u*(1-u);
            float x=-43+(i*71)%109+39*Mathf.Sin(i*8+u*11);
            if(i%2==1)x=ShopWidth-x;
            GUI.matrix=save*Matrix4x4.TRS(new Vector3(x,y,0),Quaternion.Euler(0,0,113*i+u*510),Vector3.one);
            Color c=i%3==0?Sea:i%3==1?FieldGold:FieldRed;
            c.a=Mathf.Clamp01(4-4*u);
            Panel(-4,-6,8,12,c,1);
        }
        GUI.matrix=save;
    }
    void DrawUpgrades(){
        Panel(0,0,W,H,new Color(.052f,.044f,.026f,.72f),0);
        var prev=GUI.matrix;
        var origin=ShopOrigin;
        GUI.matrix=prev*Matrix4x4.Translate(new Vector3(origin.x,origin.y,0));
        var normal=GUI.matrix;
        float u=testing?1:Mathf.Clamp01((Time.unscaledTime-openedBookAt)*7);
        if(u<1)TiltAt(550,335,-3*(1-u),1-.055f*(1-u)*(1-u));
        var color=GUI.color;
        GUI.color=new Color(0,0,0,.55f);
        GUI.DrawTexture(new Rect(1,10,1100,690),fieldJournal);
        GUI.color=color;
        GUI.DrawTexture(new Rect(-4,0,1100,690),fieldJournal);
        PaperTitle();
        for(int i=0;i<UpgradeBook.Count;i++)Sticker(i);
        BookRank();
        GearChoice();
        ShopConfetti();
        GUI.matrix=normal;
        Panel(300,649,505,41,new Color(.085f,.05f,.035f,.87f),6);
        FieldText(306,648,490,42,"WASD 선택      F 확정      G 도박      U / Esc 닫기",18,PaperWhite,true);
        GUI.matrix=prev;
    }
}
