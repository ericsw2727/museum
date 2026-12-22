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
        string title=sweep?"빗자루로 바닥 쓸기":repair?"청화백자 복원    "+Practice.Installed+" / 5":
            ready?"첫 근무 완료!":"왼쪽 유리의 손자국 닦기";
        Panel(20,19,314,105,Cocoa,17);
        Icon(ready?"check":sweep?"broom":repair?"jar":"cloth",32,34,44);
        Label(86,27,223,27,"신입 교육    ·    0"+step+" / 03",15,Honey);
        Label(86,54,241,33,title,19,Vanilla);
        for(int i=0;i<3;i++)Panel(39+i*94,99,88,6,i>=step?new Color(1,1,1,.2f):i+1==step&&!ready?Honey:Sea,3);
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

    // Cache once per repaint so the map, current-room HUD and hints agree.
    const int Districts=MuseumPlan.AdditionalRooms+2;
    readonly int[] chores=new int[Districts],swept=new int[Districts],
        sizes=new int[Districts],placed=new int[Districts];
    void CountProgress(){
        for(int i=0;i<Districts;i++)chores[i]=swept[i]=sizes[i]=placed[i]=0;
        foreach(var s in room.Spots){
            chores[s.RoomId]++;
            if(s.Finished)swept[s.RoomId]++;
        }
        foreach(var c in room.Exhibits){
            sizes[c.RoomId]+=c.Parts.Length;
            placed[c.RoomId]+=c.Installed;
        }
    }
    bool FinishedRoom(int id)=>swept[id]==chores[id]&&placed[id]==sizes[id];
    void WorkCard(){
        CountProgress();
        int id=CurrentRoom;
        GuideCard();
        Panel(20,110,293,42,Cocoa,12);
        if(id==0){
            Label(32,110,269,42,$"회랑 청소    {swept[0]} / {chores[0]}",17,FinishedRoom(0)?Sea:Vanilla,true);
        }else{
            Icon(swept[id]==chores[id]?"check":"sparkle",33,116,30);
            Label(73,110,77,42,$"{swept[id]} / {chores[id]}",17,Vanilla);
            Panel(140,119,2,24,new Color(1,.94f,.79f,.28f));
            Icon(placed[id]==sizes[id]?"check":"jar",161,116,30);
            Label(202,110,99,42,$"{placed[id]} / {sizes[id]}",17,FinishedRoom(id)?Sea:Vanilla);
        }
        Panel(20,158,293,31,Cocoa,10);
        Label(20,158,293,31,$"전체   청소 {cleaned}/{room.Spots.Length}   ·   복원 {completed}/{room.Exhibits.Count}점",14,Vanilla,true);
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
