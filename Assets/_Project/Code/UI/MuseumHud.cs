using UnityEngine;

// A scale-independent overlay. Keep the central third clear for aiming and carrying.
public sealed partial class MuseumGame
{
    static readonly Color Cocoa=new Color32(49,35,31,231), Vanilla=new Color32(255,244,214,255),
        Honey=new Color32(255,204,78,255), Sea=new Color32(118,226,185,255), Charcoal=new Color32(49,33,25,255);
    GUIStyle lettering;
    static readonly char[] FallbackPunctuation="·→−×◆▶…•–↑※←↓℃".ToCharArray();
    float W,H;
    void Panel(float x,float y,float w,float h,Color color,float radius=13) {
        GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,color,0,radius);
    }
    void Label(float x,float y,float w,float h,string value,int size,Color color,bool centered=false,bool bold=true) {
        if(size>=16 && !opening && value!=null && value.IndexOfAny(FallbackPunctuation)<0){
            FieldText(x,y,w,h,value,size,color,centered);
            return;
        }
        lettering.alignment=centered?TextAnchor.MiddleCenter:TextAnchor.MiddleLeft;
        lettering.fontStyle=bold?FontStyle.Bold:FontStyle.Normal;
        lettering.fontSize=size;lettering.normal.textColor=color;
        GUI.Label(new Rect(x,y,w,h),value,lettering);
    }
    void Icon(string key,float x,float y,float size){
        if(!opening && key=="coin"){Prize(0,x,y,size);return;}
        GUI.DrawTexture(new Rect(x,y,size,size),icons.Get(key));
    }
    void Hint(string msg,float y,Color c,float minWidth=0){
        if(string.IsNullOrEmpty(msg))return;
        lettering.fontSize=18;lettering.fontStyle=FontStyle.Bold;
        float w=Mathf.Max(minWidth,lettering.CalcSize(new GUIContent(msg)).x+42);
        Panel((W-w)/2,y,w,42,Cocoa,18);
        Label((W-w)/2,y,w,42,msg,18,c,true);
    }
    string ContextHint()
    {
        if(pointed&&!Full)return null;
        if(Training && !targetSpot)return LessonHelp();
        if(CurrentRoom!=1&&!Full&&!targetSpot){
            if(focus && focus.TryGetComponent<RelicPiece>(out _))return "E   유물 조각 집기";
            if(!hints)return null;
            if(CurrentRoom==0 && controller.transform.position.z>-13 && Mathf.Abs(controller.transform.position.x)<3 && !FinishedRoom(0))return "대회랑의 잔해를 쓸고 양쪽 전시실을 복원하세요";
            if(CurrentRoom>1 && FinishedRoom(CurrentRoom))return "이 방은 복원 완료!   M으로 다음 전시실 찾기";

            if(controller.transform.position.z>MuseumPlan.First && MuseumPlan.Level(controller.transform.position)==0 && Mathf.Abs(controller.transform.position.x)<8.7f)
            {
                if(Mathf.Abs(eyes.transform.forward.x)>.69f)
                    return "2층은 로비 양옆 계단을 이용하세요";
                if(eyes.transform.forward.z>.4f)return "북쪽 01 유물 복원실    ·    M 안내도";
                return "앞쪽 1층 전시실    ·    양옆 2층 계단    ·    뒤쪽 유물 복원실";
            }
            return null;
        }
        if(carried){
            if(carried.Case.RoomId!=CurrentRoom)return MuseumPlan.Sign(carried.Case.RoomId)+"에 있는 진열장으로 가져가세요";
            if(station==null||!station.Near)return carried.Case.Name+" 전시 위치에서 빈 모양을 찾으세요";
            if(station.Fits(carried))return "E   여기에 끼우기";
            if(station.Complete)return "복원이 끝난 진열장이에요";
            if(carried.Case!=station)return "이 유물의 조각이 아니에요";
            if(station.Hover>=0&&station.Parts[station.Hover].Fitted)return "이미 채워진 자리예요";
            return "모양이 같은 부분을 조준하세요";
        }
        if(targetSpot&&!targetSpot.Finished){
            if(targetSpot.RequiredTool!=tool)return targetSpot.RequiredTool==MuseumTool.Cloth?"2   걸레로 바꾸기":"1   빗자루로 바꾸기";
            return "좌클릭 유지    "+targetSpot.Label+" 청소";
        }
        if(focus&&focus.TryGetComponent<RelicPiece>(out _))return "E   유물 조각 집기";
        if(station!=null && station.Near && !station.Complete)return station.Name+"   ·   빈 부분에 맞는 조각을 가져오세요";
        if(focus==crew.Helper)return "E   반장님 찔러 보기";
        if(!hints)return null;
        if(FinishedRoom(1))return "복원실 정리 완료    ·    뒤쪽 대회랑으로 나가세요";
        return placed[1]==sizes[1]?"남은 잔해와 진열장 얼룩을 청소하세요":null;
    }
    void SnapFlash(){
        float u=(Time.time-impact)/.52f;
        if(u>=1||u<0)return;
        var p=eyes.WorldToScreenPoint(burstPoint);
        if(p.z<=0)return;
        for(int i=0;i<10;i++){
            float a=i*Mathf.PI/5;
            float d=(54+(i%3)*18)*(1-(1-u)*(1-u))+.5f;
            float x=p.x*W/Screen.width+Mathf.Cos(a)*d;
            float y=H-p.y*H/Screen.height+Mathf.Sin(a)*d-15*u;
            float size=(.1f+Mathf.Sin(u*Mathf.PI))*(i%2==0?18:11);
            Icon("sparkle",x-size*.5f,y-size*.5f,size);
        }
    }
    void OnGUI()
    {
        if(icons==null||Event.current.type!=EventType.Repaint)return;
        lettering??=new GUIStyle(){font=InterfaceFont};
        var prev=GUI.matrix;
        float k=HudScale;
        W=Screen.width/k;H=Screen.height/k;
        GUI.matrix=Matrix4x4.Scale(new(k,k,1));
        if(opening){DrawOpening();GUI.matrix=prev;return;}
        if(shopOpen){DrawUpgrades();GUI.matrix=prev;return;}
        if(!Training && (previewMap || Input.GetKey(KeyCode.M))){FloorPlan();GUI.matrix=prev;return;}
        if(!Training && (previewLedger || Input.GetKey(KeyCode.Tab))){DrawLedger();GUI.matrix=prev;return;}
        float cx=W/2,cy=H/2;
        if(Training)LessonCard();else WorkCard();
        DrawShopShortcut();
        if(Reopened && (CurrentRoom==1||Time.time-openedAt<3)) {
            float t=Mathf.Clamp01((Time.time-openedAt)*2.5f);
            float y=H*.17f+12*(1-t);
            Panel(cx-212,y,424,113,Cocoa,24);
            Icon("star",cx-166,y+21,55);
            Icon("star",cx+111,y+21,55);
            Label(cx-153,y+11,306,53,"박물관 재개관!",31,Honey,true);
            Label(cx-197,y+64,394,34,"복원반 수고했어요    ·    R 다시 하기",17,Vanilla,true);
            for(int i=0;i<44;i++){
                float f=(Time.time-openedAt-i*.02f)*.55f;
                if(f<0||f>1)continue;
                float x=Mathf.Repeat(i*.618f,1)*W+Mathf.Sin(f*9+i)*24;
                Panel(x,H*f*f,7,12,i%3==0?Sea:i%3==1?Honey:Vanilla,3);
            }
        } else {
            bool active=testing||Cursor.lockState==CursorLockMode.Locked;
            if(active){
                Panel(cx-5,cy-5,10,10,Cocoa,5);
                bool aligned=station!=null&&station.Fits(carried);
                Panel(cx-3,cy-3,6,6,aligned?Sea:focus?Honey:Vanilla,3);
                if(aligned){
                    Panel(cx-17,cy-2,8,4,Sea,2);Panel(cx+9,cy-2,8,4,Sea,2);
                    Panel(cx-2,cy-17,4,8,Sea,2);Panel(cx-2,cy+9,4,8,Sea,2);
                }
                DrawExhibitProgress();
                SnapFlash();
                if(targetSpot&&!targetSpot.Finished&&!Full&&targetSpot.RequiredTool==tool){
                    if(targetSpot.RoomId==OceanId)OceanMeter(cx,cy,targetSpot.Progress);
                    else{
                        Panel(cx-66,cy+22,132,13,Cocoa,7);
                        if(targetSpot.Progress>0)Panel(cx-63,cy+25,126*targetSpot.Progress,7,Sea,4);
                    }
                }
                Hint(ContextHint(),H-119,aligned?Sea:Vanilla);
                if(Time.time<noticeUntil)Hint(notice,Mathf.Max(132,H*.20f),Honey);
            }else Hint("클릭해서 계속하기",H-114,Honey);
            if(carried){
                Panel(cx-194,H-68,388,48,Cocoa,15);
                Icon("jar",cx-185,H-64,39);
                Label(cx-142,H-64,154,40,carried.Label,carried.Label.Length>9?14:17,Honey);
                Label(cx+6,H-64,180,40,"Q 놓기    ·    우클릭 던지기",14,Vanilla,true);
            }
            else for(int i=0;i<2;i++){
                float left=cx-132+i*137;
                bool equipped=(int)tool==i;
                float top=H-(equipped?71:63);
                var saved=TiltAt(left+63,top+22,equipped?-3:2);
                FieldStock(left,top,124,43,equipped?FieldGold:FieldPage);
                FieldKey(left+5,top+10,22,(i+1).ToString());
                if(i==0)KitArt(1,left+27,top-9,52,54);
                else Icon("cloth",left+28,top-2,46);
                FieldText(left+74,top+1,50,40,i==0?"빗자루":"걸레",18,FieldInk,true);
                GUI.matrix=saved;
            }
            if(hints) {
                Panel(20,H-54,363,36,Cocoa,12);
                Label(20,H-54,363,36,Training?"WASD 이동   ·   마우스 시점   ·   T 조각 회수":"WASD 이동   ·   M 안내도   ·   T 회수   ·   H 안내",14,Vanilla,true);
            }
        }
        if(!Reopened)DrawOceanFeedback();
        if(Time.time<rewardUntil&&!OceanPaying)DrawReward();
        GUI.matrix=prev;
    }
}
