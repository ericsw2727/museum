using UnityEngine;
using static MuseumPlan;

// Exercise the same capsule that Move uses. No floor transitions or warps during the tour.
public sealed partial class MuseumGame
{
    void GoTo(Vector3 target){
        var obj=controller.transform;
        Vector3 Gap(){var d=target-obj.position;d.y=0;return d;}
        int limit=80+Mathf.CeilToInt(Gap().magnitude*18);
        for(int i=0;i<limit;i++){
            var diff=Gap();
            if(diff.magnitude<.034f)break;
            var step=Vector3.ClampMagnitude(diff,.172f);
            controller.Move(step-Vector3.up*.108f);
        }
        for(int j=0;j<4;j++)controller.Move(Vector3.down*.092f);
        var p=obj.position;
        if(Gap().magnitude>.16f||Mathf.Abs(p.y-target.y)>.18f)
            throw new System.InvalidOperationException("Passage blocked to "+target+" at "+p);
    }
    void North(int s,bool ascend){
        Vector3[] path={new(s*7.16f,0,-12.1f),new(s*17.8f,Upper/2,-12.1f),
            new(s*17.8f,Upper/2,-17.9f),new(s*7.16f,Upper,-17.9f)};
        for(int i=0;i<path.Length;i++)GoTo(path[ascend?i:path.Length-1-i]);
        Check(Level(controller.transform.position)==(ascend?1:0),"north staircase "+s+" up="+ascend);
    }
    void VerifyBuilding(){
        int pay=coins,restored=joined,tidied=cleaned;
        Check(CurrentRoom==0,"spawn in north lobby");
        GoTo(new(0,0,-4.8f));Check(CurrentRoom==1,"original workshop");
        var token=room.Pieces[6];
        Locate(token);Interact();Check(token==carried,"carry for tour");
        Look(new(0,.02f,-5f),new(0,1.56f,End));GoTo(new(0,0,-12.1f));
        var seen=new System.Collections.Generic.HashSet<string>();
        for(int s=-1;s<=1;s+=2){
            North(s,true);
            GoTo(new(s*7.12f,Upper,Center(Id(s,0,1)).z));
            for(int row=0;row<Rows;row++){
                int id=Id(s,row,1);GoTo(Center(id));
                Check(CurrentRoom==id&&seen.Add(Title(id)),"upper "+Sign(id));
                GoTo(new(s*7.12f,Upper,Center(id).z));GoTo(Center(id));
            }
            GoTo(new(s*7.12f,Upper,Center(Id(s,7,1)).z));
            GoTo(new(s*7.12f,Upper,-86.5f));
            GoTo(new(-s*7.12f,Upper,-86.5f));
            GoTo(new(-s*7.12f,Upper,-17.9f));
            GoTo(new(s*7.12f,Upper,-17.9f));
            North(s,false);GoTo(new(0,0,-12.1f));
        }
        for(int s=-1;s<=1;s+=2){
            GoTo(new(s*4,0,-12.1f));
            GoTo(new(s*4,0,Center(Id(s,0,0)).z));
            for(int row=0;row<Rows;row++){
                int id=Id(s,row,0);GoTo(Center(id));
                Check(CurrentRoom==id&&seen.Add(Title(id)),"lower "+Sign(id));
                GoTo(new(s*7.12f,0,Center(id).z));GoTo(Center(id));
            }
            GoTo(new(s*4,0,Center(Id(s,7,0)).z));
            GoTo(new(s*4,0,-12.1f));GoTo(new(0,0,-12.1f));
        }
        Check(token==carried && seen.Count==32 && coins==pay&&joined==restored&&cleaned==tidied,"32 distinct rooms, no progress changes");
        GoTo(new(0,0,-129.3f));GoTo(new(0,Upper,-146.35f));
        GoTo(new(-7.1f,Upper,-146.35f));GoTo(new(7.1f,Upper,-146.35f));
        GoTo(new(0,Upper,-146.35f));
        Check(Level(controller.transform.position)==1,"south ascent and bridge");
        Release(false);Recover();
        Check(!token.Body.isKinematic&&token.transform.position.y>Upper,"upper-floor drop");
        token.ReturnHome();Physics.IgnoreCollision(token.GetComponent<Collider>(),controller);
        GoTo(new(0,0,-129.3f));GoTo(new(0,0,-5.52f));
        Check(CurrentRoom==1&&token.transform.position==token.Home,"south descent back to workshop");
    }
}
