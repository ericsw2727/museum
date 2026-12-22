using UnityEngine;

public sealed partial class MuseumGame
{
    // Resting fragments explicitly ignore the player's capsule. Don't rule
    // out a clear standing position just because another piece lies at our feet.
    readonly Collider[] aisleHits=new Collider[16];
    bool Walkable(Vector3 feet){
        int n=Physics.OverlapCapsuleNonAlloc(feet+Vector3.up*.285f,feet+Vector3.up*1.405f,
            .272f,aisleHits,WorldMask,QueryTriggerInteraction.Ignore);
        for(int i=0;i<n;i++)
            if(!Physics.GetIgnoreCollision(aisleHits[i],controller))return false;
        return n<aisleHits.Length;
    }
    bool FindOnFloor(RelicPiece p){
        float y=p.Case.RoomId==1?0:MuseumPlan.Center(p.Case.RoomId).y;
        // A fragment's landing pivot can be outside its visible, pickable face.
        // Aim at the centre of the actual collider, retaining the normal movement and ray checks.
        Physics.SyncTransforms();
        Vector3 target=p.GetComponent<Collider>().bounds.center;
        int angles=0;
        for(int j=0;j<64;j++){
            var off=Quaternion.Euler(0,j*22.5f,0)*Vector3.back*(j<16?1.32f:j<32?.86f:j<48?1.91f:.46f);
            var feet=target+off;feet.y=y+.017f;
            if(MuseumPlan.At(feet)!=p.Case.RoomId)continue;
            if(!Walkable(feet))continue;
            angles++;
            Look(feet,target);
            if(pointed==p&&focus==p.transform)return true;
        }
        var box=p.GetComponent<Collider>();
        var ray=new Ray(eyes.transform.position,eyes.transform.forward);
        bool direct=box.Raycast(ray,out var own,4);
        Debug.LogWarning($"Miss {p.Case.RoomId} {p.name} angles {angles} feet {controller.transform.position} eye {ray.origin} home {p.Home} actual {p.transform.position} body {p.Body.position} target {target} bounds {box.bounds} direct {direct} {own.distance} focus {(focus?focus.name:"none")} layer {p.gameObject.layer} enabled {box.enabled} active {p.gameObject.activeInHierarchy} fitted {p.Fitted} range {gear.PickupRange}");
        foreach(var h in Physics.RaycastAll(ray,4,-1,QueryTriggerInteraction.Collide))Debug.Log("Obstacle "+h.transform.name+" "+h.distance);
        return false;
    }
    bool StudyExhibit(PuzzleCase c,RelicPiece p){
        float ground=c.RoomId==1?0:MuseumPlan.Center(c.RoomId).y;
        var mesh=p.GetComponent<MeshFilter>().sharedMesh;
        var verts=mesh.vertices;
        // Try real triangle centres from the front, then oblique views where a lip overhangs.
        var idx=mesh.triangles;
        foreach(int yaw in new[]{0,-27,27,-54,54,92,-92,150,180}){
            var feet=c.Pin.position+c.Pin.rotation*Quaternion.Euler(0,yaw,0)*Vector3.back*(c.Big?4.66f:2.43f);
            feet.y=ground+.012f;
            if(MuseumPlan.At(feet)!=c.RoomId||Physics.CheckSphere(feet+Vector3.up*.91f,.26f,WorldMask,QueryTriggerInteraction.Ignore))continue;
            Look(feet,p.StartPoint);
            if(station==c&&c.Fits(p))return true;
            if(!c.Near)continue;
            var eye=eyes.transform.position;
            int stride=3*Mathf.Max(1,idx.Length/900);
            for(int k=0;k<idx.Length;k+=stride){
                var point=(verts[idx[k]]+verts[idx[k+1]]+verts[idx[k+2]])/3;
                var world=c.Pin.TransformPoint(p.Socket+point);
                if(c.Trace(new Ray(eye,world-eye))!=p.Order)continue;
                eyes.transform.LookAt(world);Aim();
                if(station==c&&c.Fits(p))return true;
            }
        }
        return false;
    }
}
