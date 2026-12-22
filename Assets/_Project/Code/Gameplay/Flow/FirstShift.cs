using UnityEngine;

// The novice's mishap happens in the same room as the rest of the game.
// The repaired jar stays fitted and the two cleaned spots stay clean.
public sealed partial class MuseumGame
{
    enum Lesson { Sweep, Spill, Repair, Wipe, Unlocked, Quake, Museum }
    Lesson lesson;
    const float SpillDuration=5.4f;
    float doorCue;
    bool Training=>lesson!=Lesson.Museum;
    bool Accident=>lesson==Lesson.Spill;
    float CutLength=>Accident?SpillDuration:RunTime;
    OpeningScore CurrentCue=>Accident?mishap:music;
    OpeningScore mishap;
    WorkshopDoor door;
    RookieAccident rookie;
    PuzzleCase Practice=>room.Cases[0];
    CleanupSpot FirstSweep=>room.Spots[2];
    CleanupSpot FirstWipe=>room.Spots[5];

    void BeginLesson(){
        door=new WorkshopDoor(transform);
        PrepareComic();
        mishap=new OpeningScore(eyes.transform,true);
        room.ShowDamage(false);
        foreach(var p in room.Shards)p.PrepareTake();
        foreach(var c in room.Cases)c.Preview(true);
        FirstSweep.transform.position=new(-2.93f,.008f,2.34f);
        FirstSweep.gameObject.SetActive(true);
        // A short fan in front of the plinth, leaving a standing lane.
        Vector2[] landing={new(-2.18f,1.07f),new(-3.52f,1.10f),new(-1.05f,1.44f),
                           new(-2.32f,2.57f),new(-1.15f,2.67f)};
        foreach(var piece in Practice.Parts){
            var p=landing[piece.Order];piece.SetLanding(p.x,p.y);
        }
        lesson=Lesson.Sweep;
        TakeControl(new(-2.93f,.012f,.14f),0,28);
    }

    void TakeControl(Vector3 feet,float yaw,float tilt){
        controller.enabled=false;
        controller.transform.SetPositionAndRotation(feet,Quaternion.Euler(0,yaw,0));
        controller.enabled=true;
        pitch=tilt;gravity=0;working=moving=false;noticeUntil=0;
        eyes.transform.SetLocalPositionAndRotation(new(0,1.56f,0),Quaternion.Euler(pitch,0,0));
        eyes.fieldOfView=62;gloveCamera.enabled=true;
        Physics.SyncTransforms();Aim();
        if(!testing){Lock(true);Input.ResetInputAxes();}
    }

    void ProgressLesson(){
        if(lesson==Lesson.Sweep && FirstSweep.Finished){
            lesson=Lesson.Spill;
            controller.enabled=false;gloveCamera.enabled=false;
            opening=true;rollStart=-1;
            rookie=new RookieAccident(transform,Practice.Pin.position);
            SpillFrame(0);
        }else if(lesson==Lesson.Repair && Practice.Complete){
            lesson=Lesson.Wipe;
            FirstWipe.gameObject.SetActive(true);
            Notify("청화백자 복원 완료!   왼쪽 유리도 닦자.");
        }else if(lesson==Lesson.Wipe && FirstWipe.Finished){
            lesson=Lesson.Unlocked;
            doorCue=Time.time+.86f;
            working=moving=false;
            Notify("첫 근무 완료!   대회랑 개방");
        }
    }

    void Land(RelicPiece p){
        p.ReturnHome();
        Physics.IgnoreCollision(p.GetComponent<Collider>(),controller);
    }

    void EndCut(){
        if(!Accident){EnterMuseum();return;}
        lesson=Lesson.Repair;
        opening=false;
        rookie.Dispose();rookie=null;
        mishap.Stop();
        Practice.Preview(false);
        TakeControl(new(-2.24f,.012f,-.73f),0,25);
        foreach(var p in Practice.Parts)Land(p);
        Physics.SyncTransforms();Aim();
    }

    void SpillFrame(float t){
        frameTime=t;
        rookie.Pose(t);
        Vector3 jar=Practice.Pin.position;
        float u=Mathf.InverseLerp(1.80f,2.45f,t);
        float fall=Mathf.InverseLerp(2.45f,2.94f,t);
        float tilt=Mathf.Sin(u*8.7f)*19*u+u*15;
        var spin=Quaternion.Euler(-tilt*(1-fall)-88*fall,6*u,-15*Mathf.Sin(5*u)*(1-fall)-9*fall);
        var pivot=Vector3.up*.56f;
        var centre=jar+pivot+new Vector3(.23f*u+.16f*fall,.105f*Mathf.Sin(u*3.14f)-1.084f*fall*fall,-.76f*u-.75f*fall);
        foreach(var p in Practice.Parts){
            var pos=centre+spin*(p.Socket-pivot);
            float f=Mathf.Clamp01((t-2.94f)/(.68f+.096f*p.Order));
            float bounce=Mathf.Clamp01((t-2.94f-(.68f+.096f*p.Order))/.26f);
            pos=Vector3.Lerp(pos,p.Home,f)+Vector3.up*((3.1f+.44f*p.Order)*f*(1-f)+.112f*Mathf.Sin(Mathf.PI*bounce));
            var q=Quaternion.Slerp(spin,p.RestingRotation,f)*
                Quaternion.AngleAxis(f*360,new Vector3(1,p.Order*.55f,.61f));
            p.transform.SetPositionAndRotation(pos,q);
            if(p.Contact)p.Contact.SetActive(f>.9f);
        }
        float jolt=Mathf.Clamp01(1-(t-2.94f)*5);
        if(t<1.34f){
            SetShot(new(-2.39f,1.42f,-.60f+t*.18f),new(-2.72f,.73f,2.72f),49,0);
        }else if(t<2.94f){
            SetShot(new(-2.18f,1.45f,.54f-fall*.85f),new(-2.67f+.53f*fall,1.13f-.52f*fall,3.43f),50,
                t>1.8f?.29f*Mathf.Clamp01(1-(t-1.80f)*6):0);
        }else{
            float k=Mathf.SmoothStep(0,1,Mathf.InverseLerp(2.94f,4.40f,t));
            SetShot(new(-2.45f,1.32f+.78f*k,-.54f-.9f*k),new(-2.31f-.14f*k,.83f-.73f*k,2.86f-.78f*k),52,jolt*.72f);
        }
    }
}
