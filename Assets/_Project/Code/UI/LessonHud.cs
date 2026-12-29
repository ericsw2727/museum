using UnityEngine;

public sealed partial class MuseumGame
{
    // Project the current task into the room; when it falls outside the view
    // the pointer stays at the nearest edge, including for targets behind us.
    void Waypoint(Vector3 point,Color color){
        var p=eyes.WorldToViewportPoint(point);
        Vector2 d=new((p.x-.5f)*W,(.5f-p.y)*H);
        if(p.z<0)d=-d;
        bool outside=p.z<=0||Mathf.Abs(d.x)>W*.5f-47||Mathf.Abs(d.y)>H*.5f-144;
        if(p.z<=0 && Mathf.Abs(d.x)<10)d.x=W;
        if(!outside&&d.sqrMagnitude<67*67)return;
        float angle=0;
        if(outside){
            d/=Mathf.Max(Mathf.Abs(d.x)/(W*.5f-47),Mathf.Abs(d.y)/(H*.5f-144));
            angle=Mathf.Atan2(-d.x,d.y)*Mathf.Rad2Deg;
        }
        float x=W*.5f+d.x,y=H*.5f+d.y;
        if(!outside)y-=21+Mathf.Sin(Time.time*4)*4;
        var matrix=GUI.matrix;
        GUIUtility.RotateAroundPivot(angle,new(x,y));
        Panel(x-16,y-16,32,32,Cocoa,16);
        for(int i=-1;i<=1;i+=2){
            var prev=GUI.matrix;
            GUIUtility.RotateAroundPivot(-i*42,new(x+i*5,y));
            Panel(x+i*5-9,y-3,18,6,color,3);
            GUI.matrix=prev;
        }
        GUI.matrix=matrix;
    }

    void LessonCard(){
        bool sweep=lesson==Lesson.Sweep;
        bool repair=lesson==Lesson.Repair;
        bool ready=lesson==Lesson.Unlocked;
        int step=sweep?1:repair?2:3;
        string title=sweep?"빗자루로 바닥 쓸기":repair?$"청화백자   {Practice.Installed}/5   ·   {Practice.Percent}%":
            ready?"첫 근무 완료!":"왼쪽 유리의 손자국 닦기";
        FieldStock(20,20,312,133,FieldPage);
        Panel(20,20,312,65,FieldTeal,4);
        Panel(20,80,312,5,FieldInk,0);
        CrewStamp(ready?1:0,22,13,69,69);
        FieldTape(288,19,64,6);
        Label(96,26,221,23,"신입 교육    0"+step+" / 03",17,FieldGold);
        Label(96,48,233,29,title,20,FieldPage);
        for(int i=0;i<3;i++)Panel(35+i*96,93,89,7,i>=step?FieldRule:i+1==step&&!ready?FieldGold:FieldTeal,2);
        Label(35,107,134,37,"01  복원실 완성도",16,FieldInk);
        RoomMeter(172,121,84,10,1);
        Label(260,106,63,38,RoomPercent(1)+"%",21,FieldTeal,true);
        if(ready||!hints)return;
        if(!repair){
            var spot=sweep?FirstSweep:FirstWipe;
            if(targetSpot!=spot)Waypoint(spot.transform.position+Vector3.up*(sweep?.25f:.17f),Honey);
        }else if(Full){
            if(!Practice.Fits(carried))Waypoint(carried.StartPoint,Sea);
        }else if(!pointed){
            RelicPiece closest=null;float best=float.MaxValue;
            foreach(var p in Practice.Parts){
                if(p.Fitted)continue;
                float d=(p.transform.position-eyes.transform.position).sqrMagnitude;
                if(d<best){best=d;closest=p;}
            }
            if(closest)Waypoint(closest.transform.position+Vector3.up*.14f,Honey);
        }
    }

    string LessonHelp(){
        if(lesson==Lesson.Sweep)return "1   빗자루로 바닥 잔해를 겨냥하고 좌클릭을 길게 누르세요";
        if(lesson==Lesson.Wipe)return "2   걸레를 들고 왼쪽 진열장 손자국에 좌클릭 유지";
        if(lesson!=Lesson.Repair)return null;
        if(!Full)return "바닥에 떨어진 청화백자 조각에 다가가 E로 집으세요";
        if(station!=null && station.Fits(carried))return "E   여기에 끼우기";
        return Practice.Near?"빈자리를 조준해 민트색으로 바뀌면 E를 누르세요":"청화백자 진열장 앞으로 다가가세요";
    }

    void RoomMeter(float x,float y,float w,float h,int id){
        Panel(x-2,y-2,w+4,h+4,FieldInk,4);
        Panel(x,y,w,h,MapInk(0x795e50),2);
        int total=sizes[id]+chores[id],n=placed[id]+swept[id];
        if(n>0)Panel(x,y,w*n/total,h,FinishedRoom(id)?Sea:FieldGold,2);
    }
    void WorkCard(){
        int id=CurrentRoom;
        GuideCard();
        Label(34,87,176,29,FinishedRoom(id)?"복원 완료":id==0?"회랑 완성도":"전시실 완성도",18,FieldInk);
        Label(229,85,74,31,RoomPercent(id)+"%",23,FieldTeal,true);
        RoomMeter(36,117,258,8,id);
        Icon(swept[id]==chores[id]?"check":"sparkle",32,132,25);
        Label(61,130,94,30,$"청소 {swept[id]}/{chores[id]}",16,FieldInk);
        if(id!=0){
            Icon(placed[id]==sizes[id]?"check":"jar",162,132,25);
            Label(192,130,109,30,$"조각 {placed[id]}/{sizes[id]}",16,FieldInk);
        }else Label(141,130,162,30,$"전체 복원 {completed}/{room.Exhibits.Count}점",16,FieldInk,true);
        for(int i=0;i<27;i++)Panel(32+i*10,161,6,2,FieldRule,0);
        FieldKey(32,169,42,"Tab");
        Label(80,167,100,28,id==0?"회랑 현황":"유물별 현황",16,FieldTeal);
        if(roomPaid[id])Label(175,167,125,28,"보상 수령 완료",16,FieldTeal,true);
        else{
            Icon("coin",182,169,24);
            Label(210,167,95,28,$"완성 +{RoomReward}",16,FieldInk);
        }
        if(hints && !Full && !pointed && !targetSpot && !Reopened){
            // Help locate the last smudges, especially in the long open nave.
            if(id==0||placed[id]==sizes[id]||chores[id]-swept[id]<=2){
                CleanupSpot next=null;float distance=float.MaxValue;
                foreach(var s in room.Spots){
                    if(s.RoomId!=id||s.Finished)continue;
                    float d=(s.transform.position-eyes.transform.position).sqrMagnitude;
                    if(d<distance){distance=d;next=s;}
                }
                if(next && (id!=0||controller.transform.position.y<3))
                    Waypoint(next.transform.position+Vector3.up*.20f,Honey);
            }
        }
    }
}
