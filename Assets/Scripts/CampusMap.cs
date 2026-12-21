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
    void GuideCard(){
        int id=CurrentRoom;
        int level=Level(controller.transform.position);
        Panel(20,19,293,85,Cocoa,17);
        Icon("box",32,29,36);
        Label(78,26,226,35,id==0?Wayfinding():Sign(id),20,Vanilla);
        string category=id>1?Wings[Theme(id)]:id==1?"복원실":level==0?"역사와 자연":"과학과 예술";
        Label(38,62,160,31,(level+1)+"F    "+category,16,Sea);
        Panel(201,65,96,26,Honey,7);
        Label(201,64,96,27,"M   안내도",14,Charcoal,true);
    }
    void FloorPlan(){
        int id=CurrentRoom;
        var pos=controller.transform.position;
        int floor=Level(pos);
        float x=W*.5f-506,y=H*.5f-332;
        Color ink=MapInk(0x243d3c),paper=MapInk(0xf8ecd6),walk=MapInk(0xd8c9ae);
        Panel(0,0,W,H,new Color(.055f,.067f,.084f,.56f),0);
        Panel(x,y,1012,664,ink,24);
        Panel(x+2,y+2,1008,660,paper,22);
        Label(x+31,y+16,245,41,"상설 전시관 안내도",24,ink);
        Label(x+367,y+16,335,40,$"01 복원실   청소 {swept[1]}/{chores[1]}   ·   조각 {placed[1]}/{sizes[1]}",17,ink,true);
        Label(x+738,y+16,247,41,"현재 위치    "+(floor+1)+"F   "+Wayfinding(),16,ink,true);
        for(int f=0;f<2;f++){
            float a=x+24+f*489,mid=a+237;
            bool here=f==floor;
            Panel(a,y+67,474,46,here?ink:MapInk(0x7c705f),10);
            Label(a,y+67,474,46,f==0?"1F    역사와 자연":"2F    과학과 예술",20,here?Honey:Vanilla,true);
            Panel(a+2,y+119,470,35,walk,9);
            Label(a+9,y+119,112,35,"서쪽 계단",14,ink,true);
            Label(a+350,y+119,112,35,"동쪽 계단",14,ink,true);
            Label(a+138,y+119,197,35,f==0?"북쪽 로비":"북쪽 연결 다리",14,ink,true);
            Panel(mid-50,y+157,100,430,walk,7);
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
                    Panel(u,v,183,50,active?Honey:MapInk(Dark[t]),8);
                    Panel(u+6,v+8,35,34,active?ink:MapInk(Accent[t]),6);
                    Label(u+6,v+8,35,34,rid.ToString("00"),16,Color.white,true);
                    var textColor=active?ink:Color.white;
                    Label(u+43,v+1,140,27,Title(rid),15,textColor,true);
                    Label(u+42,v+24,139,23,FinishedRoom(rid)?"복원 완료":$"청소 {swept[rid]}/6   조각 {placed[rid]}/26",12,
                        active?ink:FinishedRoom(rid)?Sea:MapInk(Pale[t]),true);
                }
            }
            Panel(a+2,y+589,470,29,walk,7);
            Label(a,y+588,474,30,"남쪽 계단",14,ink,true);
            if(!here||id>1)continue;
            float px=mid+Mathf.Clamp(pos.x,-9,9)*4.44f;
            float py=y+156+Mathf.Clamp((First-pos.z)/Cell,0,8)*54;
            if(pos.z>First){px=mid+(Mathf.Abs(pos.x)<9?-78:Mathf.Sign(pos.x)*217);py=y+137;}
            if(pos.z<-130.45f && Mathf.Abs(pos.x)<2.4f){px=mid-72;py=y+602;}
            if(id==1){px=x+378;py=y+36;}
            var matrix=GUI.matrix;
            GUIUtility.RotateAroundPivot(eyes.transform.eulerAngles.y,new Vector2(px,py));
            Panel(px-3,py-16,6,15,ink,3);
            Panel(px-1,py-16,2,16,Color.white,1);
            GUI.matrix=matrix;
            Panel(px-9,py-9,18,18,ink,9);Panel(px-7,py-7,14,14,Color.white,7);
            Panel(px-5,py-5,10,10,MapInk(0xf33c35),5);
        }
        Label(x+39,y+624,940,31,$"1층 대회랑 청소   {swept[0]} / {chores[0]}     ·     전체 복원   {completed} / {room.Exhibits.Count}점     ·     M 키를 놓으면 닫혀요",15,ink,true);
    }
}
