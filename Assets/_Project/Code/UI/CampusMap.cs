using UnityEngine;
using static MuseumPlan;

public sealed partial class MuseumGame
{
    bool previewMap;
    int CurrentRoom=>At(controller.transform.position);
    static Color MapInk(int hex)=>new Color32((byte)(hex>>16),(byte)(hex>>8),(byte)hex,255);
    string Wayfinding(){
        int id=CurrentRoom;
        if(id!=0)return Title(id);
        var p=controller.transform.position;
        if(p.z>First&&Mathf.Abs(p.x)>9)return "북쪽 계단";
        if(p.z>First)return Level(p)==0?"북쪽 로비":"북쪽 연결 다리";
        if(p.z<-130.5f&&p.z>-144.5f&&Mathf.Abs(p.x)<2.4f)return "남쪽 계단";
        return Level(p)==0?"중앙 대회랑":"2층 회랑";
    }
    // Shared stationery: offset card stock, binding wire, torn strips and punched key labels.
    static readonly Color FieldInk=MapInk(0x312321),FieldTeal=MapInk(0x105652),FieldRed=MapInk(0xe6532b),
        FieldGold=MapInk(0xffc23d),FieldPage=MapInk(0xfff1cc),FieldRule=MapInk(0xd8bd93);
    void FieldStock(float x,float y,float w,float h,Color sheet){
        Panel(x+1,y+4,w+6,h+6,new Color(.09f,.05f,.02f,.39f),8);
        Panel(x-3,y-3,w+6,h+9,FieldInk,8);
        Panel(x,y,w,h+3,MapInk(0xb78757),5);
        Panel(x,y,w,h,sheet,5);
    }
    void FieldTape(float x,float y,float w,float angle){
        var save=GUI.matrix;
        GUI.matrix=save*Matrix4x4.TRS(new Vector3(x,y,0),Quaternion.Euler(0,0,angle),Vector3.one);
        Panel(-w/2,-6,w,16,new Color(.26f,.15f,.07f,.22f),0);
        Panel(-w/2,-8,w,16,new Color32(255,216,123,227),0);
        Panel(-w/2+3,-6,w-6,2,new Color(1,1,1,.32f),0);
        for(int i=0;i<4;i++)for(int s=-1;s<=1;s+=2)
            Panel(s*(w/2-1)-1,-8+i*4,3,2,MapInk(0xe6ae59),0);
        GUI.matrix=save;
    }
    void FieldRing(float x,float y){
        for(int i=-1;i<=1;i+=2){
            Panel(x+i*12-6,y-5,12,13,FieldRule,6);
            Panel(x+i*12-5,y-5,10,10,FieldInk,5);
        }
        Panel(x-16,y-5,32,10,FieldInk,5);
        Panel(x-14,y-3,28,6,MapInk(0x9b8f81),3);
        Panel(x-12,y-3,23,2,Color.white,1);
    }
    void FieldKey(float x,float y,float width,string key){
        Panel(x,y,width,25,FieldInk,5);
        Panel(x+2,y+2,width-4,18,FieldPage,3);
        Label(x+1,y,width-2,22,key,16,FieldInk,true);
    }
    void GuideCard(){
        int id=CurrentRoom,level=Level(controller.transform.position);
        FieldStock(20,20,290,180,FieldPage);
        Panel(20,20,290,62,FieldTeal,4);
        Panel(20,77,290,6,FieldInk,0);
        Panel(20,76,290,4,FieldGold,0);
        CrewStamp(FinishedRoom(id)?1:0,22,13,69,69);
        Label(94,23,208,30,id==0?Wayfinding():Sign(id),22,FieldPage);
        string category=id>1?Wings[Theme(id)]:id==1?"복원실":level==0?"역사와 자연":"과학과 예술";
        Label(94,51,139,24,(level+1)+"F   "+category,16,FieldGold);
        FieldKey(232,48,25,"M");
        Label(261,48,49,25,"지도",16,FieldPage);
        FieldTape(268,19,62,7);
    }
    void MapMeter(float x,float y,float w,int percent,Color fill,bool light){
        Panel(x,y,w,4,light?new Color(0,0,0,.17f):new Color(1,1,1,.19f),2);
        if(percent>0)Panel(x,y,w*percent/100f,4,fill,2);
    }
    void FloorPlan(){
        int id=CurrentRoom;
        var pos=controller.transform.position;
        int floor=Level(pos);
        float x=W*.5f-506,y=H*.5f-332;
        Color ink=FieldInk,paper=FieldPage,walk=MapInk(0xecd7ac);
        Panel(0,0,W,H,new Color(.055f,.067f,.084f,.56f),0);
        FieldStock(x-8,y-7,1028,678,FieldTeal);
        FieldStock(x,y,1012,664,paper);
        Panel(x+502,y,8,664,FieldRule,0);
        Panel(x+505,y,2,664,MapInk(0x95714b),0);
        Panel(x+510,y,3,664,Color.white,0);
        Panel(x+24,y+48,206,6,FieldGold,0);
        Label(x+27,y+13,240,41,"상설 전시관 안내도",26,ink);
        FieldTape(x+34,y+4,82,-17);
        FieldTape(x+975,y+3,80,17);
        int workshop=RoomPercent(1),hall=RoomPercent(0);
        Color done=MapInk(0x116351);
        Panel(x+284,y+13,426,46,id==1?FieldGold:walk,2);
        Label(x+316,y+14,115,32,"01 유물 복원실",15,ink,true);
        Label(x+440,y+14,81,32,$"청소 {swept[1]}/{chores[1]}",14,ink,true);
        Label(x+529,y+14,94,32,$"조각 {placed[1]}/{sizes[1]}",14,ink,true);
        Label(x+632,y+14,66,32,$"{workshop}%",17,workshop==100?done:ink,true);
        MapMeter(x+312,y+48,382,workshop,workshop==100?done:ink,true);
        Label(x+738,y+16,247,41,"현재 위치    "+(floor+1)+"F   "+Wayfinding(),16,ink,true);
        for(int f=0;f<2;f++){
            float a=x+24+f*489,mid=a+237;
            bool here=f==floor;
            Panel(a,y+67,474,46,ink,4);
            Panel(a+2,y+69,470,40,here?FieldTeal:MapInk(0x82654c),2);
            Panel(a+8,y+73,52,32,here?FieldGold:FieldPage,2);
            Label(a+8,y+73,52,32,(f+1)+"F",21,ink,true);
            Label(a,y+66,474,46,f==0?"역사와 자연":"과학과 예술",23,FieldPage,true);
            if(here)Label(a+360,y+69,92,40,"현재 층",17,FieldGold,true);
            Panel(a+2,y+119,470,35,walk,1);
            Label(a+9,y+119,112,35,"서쪽 계단",14,ink,true);
            Label(a+350,y+119,112,35,"동쪽 계단",14,ink,true);
            Label(a+138,y+119,197,35,f==0?"북쪽 로비":"북쪽 연결 다리",14,ink,true);
            Panel(mid-50,y+152,100,440,walk,1);
            if(f==1){
                Panel(mid-18,y+157,36,199,ink,4);
                Panel(mid-18,y+383,36,197,ink,4);
                Label(mid-46,y+354,92,30,"연결 다리",12,ink,true);
            }
            for(int r=0;r<Rows;r++){
                for(int s=-1;s<=1;s+=2){
                    int rid=Id(s,r,f),t=Theme(rid);
                    bool active=rid==id;
                    float u=s<0?a:a+291,v=y+156+54*r;
                    if(active)Panel(u-2,v-2,187,54,ink,4);
                    Panel(u,v,183,50,active?FieldGold:MapInk(Dark[t]),2);
                    Panel(u+6,v+3,31,19,active?ink:MapInk(Accent[t]),1);
                    Label(u+6,v+2,31,21,rid.ToString("00"),14,Color.white,true);
                    Label(u+38,v+1,139,23,Title(rid),16,active?ink:FieldPage,true);
                    int percent=RoomPercent(rid);
                    bool full=FinishedRoom(rid);
                    Color mark=active?(full?done:ink):full?Sea:MapInk(Pale[t]);
                    if(full)Label(u+6,v+22,118,19,"복원 완료",12,mark,true);
                    else{
                        Label(u+5,v+22,53,19,$"청소 {swept[rid]}/{chores[rid]}",12,mark,true);
                        Label(u+60,v+22,68,19,$"조각 {placed[rid]}/{sizes[rid]}",12,mark,true);
                    }
                    Label(u+127,v+21,51,21,$"{percent}%",16,mark,true);
                    MapMeter(u+8,v+42,167,percent,mark,active);
                }
            }
            Panel(a+2,y+589,470,29,walk,1);
            Label(a,y+588,474,30,"남쪽 계단",14,ink,true);
            if(!here||id>1)continue;
            float px=mid+Mathf.Clamp(pos.x,-9,9)*4.44f;
            float py=y+156+Mathf.Clamp((First-pos.z)/Cell,0,8)*54;
            if(pos.z>First){px=mid+(Mathf.Abs(pos.x)<9?-78:Mathf.Sign(pos.x)*217);py=y+137;}
            if(pos.z<-130.45f && Mathf.Abs(pos.x)<2.4f){px=mid-72;py=y+602;}
            if(id==1){px=x+302;py=y+35;}
            var matrix=GUI.matrix;
            GUIUtility.RotateAroundPivot(eyes.transform.eulerAngles.y,new Vector2(px,py));
            Panel(px-3,py-16,6,15,ink,3);
            Panel(px-1,py-16,2,16,Color.white,1);
            GUI.matrix=matrix;
            Panel(px-9,py-9,18,18,ink,9);Panel(px-7,py-7,14,14,Color.white,7);
            Panel(px-5,py-5,10,10,MapInk(0xf33c35),5);
        }
        FieldRing(x+506,y+90);FieldRing(x+506,y+135);FieldRing(x+506,y+603);
        Panel(x+24,y+622,354,34,id==0?FieldGold:walk,2);
        Panel(x+386,y+622,382,34,paper,0);
        Label(x+32,y+622,235,26,$"로비 · 대회랑    청소 {swept[0]}/{chores[0]}",15,ink,true);
        Label(x+292,y+622,66,26,$"{hall}%",16,hall==100?done:ink,true);
        MapMeter(x+41,y+648,320,hall,hall==100?done:ink,true);
        Label(x+390,y+622,378,34,$"전체   청소 {cleaned}/{room.Spots.Length}   ·   복원 {completed}/{room.Exhibits.Count}점",15,ink,true);
        FieldKey(x+830,y+626,27,"M");
        Label(x+864,y+622,128,32,"놓으면 닫기",16,ink);
    }
}
