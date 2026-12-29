using UnityEngine;

public sealed partial class MuseumGame
{
    bool previewLedger;
    static readonly Color Forest=new Color32(31,65,62,255),
        Paper=new Color32(255,245,221,255), Iris=new Color32(20,118,99,255);
    void Segments(float x,float y,float width,float height,int n,int total,Color fill,Color track){
        float gap=total>8?3:5;
        float span=(width+gap)/total;
        for(int i=0;i<total;i++)Panel(x+i*span,y,span-gap,height,i<n?fill:track,2);
    }
    void DrawReward(){
        float x=W*.5f-183,y=21;
        bool two=rewardTitle!=null && rewardRoom!=null;
        FieldStock(x,y,366,two?93:57,FieldTeal);
        Panel(x,y,7,two?93:57,FieldGold,2);
        FieldTape(x+176,y+1,76,-4);
        void Row(string label,int value,Color tint,float top){
            Icon("coin",x+15,top+4,31);
            Label(x+55,top,213,39,label,label.Length>14?15:19,tint);
            Label(x+270,top,82,39,"+"+value,24,FieldGold,true);
        }
        if(rewardTitle!=null)Row(rewardTitle,ExhibitReward,Vanilla,y+9);
        if(rewardRoom!=null)Row(rewardRoom,RoomReward,Sea,y+(two?46:9));
    }
    void DrawExhibitProgress(){
        bool pickup=!Full&&pointed;
        PuzzleCase item=Full?carried.Case:pickup?pointed.Case:targetSpot?null:station??inspected;
        if(item==null || item.Complete && Time.time<rewardUntil)return;
        float x=W*.5f-139,y=pickup || Time.time<rewardUntil?H*.5f-116:22;
        FieldStock(x,y,278,87,FieldTeal);
        Panel(x,y,278,4,pickup?FieldGold:Sea,1);
        Label(x+17,y+6,181,32,item.Name,item.Name.Length>9?16:21,FieldPage);
        Label(x+201,y+6,66,32,item.Percent+"%",20,item.Complete?Sea:FieldGold,true);
        Segments(x+18,y+42,242,7,item.Installed,item.Parts.Length,Sea,new Color(1,1,1,.22f));
        Label(x+17,y+53,112,30,$"조립  {item.Installed} / {item.Parts.Length}",16,FieldPage);
        Label(x+132,y+53,138,30,pickup?"E   조각 집기":item.Complete?"복원 완료":$"완성 보상  +{ExhibitReward}",16,item.Complete?Sea:Honey,true);
        if(pickup)Panel(W*.5f-3,H*.5f-23,6,6,Honey,3);
    }

    // Hold Tab for an inventory of the current room. The nave has only
    // cleaning tasks, and the same progress rules apply to its completion.
    void DrawLedger(){
        int id=CurrentRoom,count=0;
        foreach(var c in room.Exhibits)if(c.RoomId==id)count++;
        float w=724,h=258+count*44,x=(W-w)/2,y=(H-h)/2;
        Panel(0,0,W,H,new Color(.075f,.047f,.023f,.64f),0);
        // The cover sticks out beyond the ruled paper. Keep the wire loops
        // outside the checklist so all eight exhibits still fit on one sheet.
        FieldStock(x-27,y-10,w+38,h+22,FieldTeal);
        FieldStock(x-8,y-2,w+11,h+6,FieldRule);
        FieldStock(x-4,y,w+4,h,FieldPage);
        Panel(x+18,y,2,h,MapInk(0xe9ac8a),0);
        int rings=Mathf.Max(3,Mathf.RoundToInt(h/78));
        for(int i=0;i<rings;i++)FieldRing(x-6,y+40+i*(h-80)/(rings-1));
        FieldTape(x+w-43,y+1,96,12);
        Panel(x+31,y-25,138,35,FieldInk,5);
        Panel(x+34,y-22,132,30,FieldGold,3);
        Label(x+34,y-23,132,32,"복원 작업 일지",18,FieldInk,true);
        if(id==OceanId&&roomPaid[id])Medal(x+66,y+53,84);
        else CrewStamp(FinishedRoom(id)?1:0,x+31,y+17,73,73);
        Label(x+114,y+16,344,47,MuseumPlan.Sign(id),29,FieldInk);
        Label(x+473,y+18,119,39,"공간 완성도",18,FieldTeal,true);
        Label(x+595,y+14,99,46,RoomPercent(id)+"%",32,FieldTeal,true);
        RoomMeter(x+113,y+69,w-147,11,id);
        Panel(x+24,y+100,w-47,40,FieldTeal,2);
        Label(x+72,y+102,157,36,count>0?"유물 이름":"작업",17,FieldPage);
        Label(x+270,y+102,199,36,"진행 상황",17,FieldPage,true);
        Label(x+491,y+102,90,36,"수량",17,FieldPage,true);
        Label(x+607,y+102,89,36,"완성도",17,FieldPage,true);
        int row=0;
        void Entry(string name,string stamp,int n,int total,int percent,bool selected){
            float top=y+144+row*44;
            bool done=n==total;
            Color ink=done?FieldTeal:FieldInk;
            if(selected){
                Panel(x+25,top+3,w-50,36,MapInk(0xffd462),2);
                Panel(x+25,top+3,5,36,FieldRed,1);
            }
            Panel(x+25,top+42,w-50,1,FieldRule,0);
            Icon(done?"check":stamp,x+34,top+6,30);
            Label(x+73,top,180,42,name,name.Length>9?16:19,ink);
            Segments(x+258,top+15,223,12,n,total,done?FieldTeal:FieldRed,MapInk(0xd9c49d));
            Label(x+491,top,90,42,$"{n} / {total}",18,ink,true);
            if(done){
                var save=GUI.matrix;
                GUI.matrix=save*Matrix4x4.TRS(new Vector3(x+649,top+21,0),Quaternion.Euler(0,0,-6),Vector3.one);
                Panel(-37,-15,74,30,FieldTeal,3);
                Panel(-35,-13,70,26,FieldPage,1);
                Label(-35,-14,70,28,"100%",19,FieldTeal,true);
                GUI.matrix=save;
            }else Label(x+607,top,89,42,percent+"%",20,ink,true);
            row++;
        }
        var selectedCase=Full?carried.Case:pointed?pointed.Case:station??inspected;
        foreach(var c in room.Exhibits)if(c.RoomId==id)
            Entry(c.Name,"jar",c.Installed,c.Parts.Length,c.Percent,c==selectedCase);
        int cleared=swept[id],total=chores[id];
        Entry(id==0?"대회랑 청소":"실내 청소","sparkle",cleared,total,(cleared*100+total/2)/total,targetSpot&&!targetSpot.Finished);
        Panel(x+26,y+h-58,w-52,2,FieldInk,0);
        Icon("coin",x+27,y+h-46,32);
        string bonus=roomPaid[id]?$"완성 보너스 +{RoomReward} 지급 완료":$"공간 완성 +{RoomReward}";
        Label(x+66,y+h-50,405,40,(count>0?$"유물 한 점 +{ExhibitReward}    ·    ":"")+bonus,16,FieldInk);
        Label(x+490,y+h-50,218,40,$"전체 복원   {completed} / {room.Exhibits.Count}점",17,FieldTeal,true);
    }
}
