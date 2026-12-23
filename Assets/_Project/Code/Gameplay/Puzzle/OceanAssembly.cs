using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

public sealed partial class MuseumGame
{
    const int OceanId=10;
    const float DriftTime=.33f;
    OceanHabitat ocean;
    TideAudio tide;
    Texture2D whaleMedal;
    Material tideGlint;
    float washHit=-10, tideHit=-10, tidePayAt=-10, tideEnd=-10;
    Vector3 tidePoint;
    string washed, tideCaption;
    bool bigCatch, doubleCatch, tideComplete;
    bool OceanPaying=>Time.time<tideEnd;
    void InitOcean(){
        ocean=gameObject.AddComponent<OceanHabitat>();
        tide=new TideAudio(eyes.transform);
        whaleMedal=Resources.Load<Texture2D>("FieldKit/WhaleMedal");
        tideGlint=new Material(Resources.Load<Shader>("TideGlint"));
    }
    void DisposeOcean(){
        tide?.Dispose();
        if(tideGlint)Destroy(tideGlint);
    }
    void OceanClean(CleanupSpot spot){
        if(fastForwardOcean)return;
        noticeUntil=0;
        washed=spot.RequiredTool==MuseumTool.Broom?"싹 쓸었어요!":"반짝반짝!";
        washHit=Time.time;
        tide.Play("clean");
    }
    // Only presentation runs on a timer. The existing ledger is authoritative.
    void OceanReward(PuzzleCase exhibit,bool bonus){
        if(fastForwardOcean){
            if(bonus)ocean.SetRestored(true);
            rewardUntil=0;
            return;
        }
        noticeUntil=0;
        bigCatch=bonus;
        doubleCatch=exhibit!=null && bonus;
        tideCaption=bonus?"고래와 바다":exhibit.Name;
        tidePayAt=Time.time+(exhibit!=null?DriftTime:0);
        rewardUntil=tideEnd=tidePayAt+(bonus?4.35f:2.35f);
        StartCoroutine(PlayTidePrize(tidePayAt,bonus));
    }
    IEnumerator PlayTidePrize(float start,bool bonus){
        while(Time.time<start)yield return null;
        if(bonus)ocean.SetRestored(true);
        if(bonus){
            while(Time.time<start+.5f)yield return null;
            tide.Play("room");
        }
        for(int i=0;i<3;i++){
            while(Time.time<start+.82f+.14f*i)yield return null;
            tide.Play("coin");
        }
    }

    IEnumerator OceanSnap(RelicPiece piece,Vector3 from,Quaternion rotation,bool complete){
        var obj=piece.transform;
        var c=piece.Case;
        var pin=c.Pin;
        var goal=piece.StartPoint;
        Vector3 bow=Vector3.up*(c.Big?.48f:.32f)-eyes.transform.right*.23f;
        float begin=Time.time;
        tide.Play("pull");
        noticeUntil=0;
        while(Time.time-begin<DriftTime){
            float t=(Time.time-begin)/DriftTime;
            float u=Mathf.SmoothStep(0,1,t);
            obj.SetPositionAndRotation(Vector3.Lerp(from,goal,u)+bow*(4*u*(1-u)),
                Quaternion.Slerp(rotation,pin.rotation,u)*Quaternion.Euler(0,0,-13*Mathf.Sin(t*Mathf.PI)));
            obj.localScale=Vector3.one*(Mathf.Lerp(piece.HoldScale,1,u)*(1+.095f*Mathf.Sin(Mathf.PI*t)));
            yield return null;
        }
        obj.SetLocalPositionAndRotation(piece.Socket,Quaternion.identity);
        obj.localScale=Vector3.one;
        tidePoint=goal;
        tideHit=Time.time;
        tideComplete=complete;
        tide.Play("snap");
        if(complete)tide.Play("display");
        CheckOpening();

        // Reuse the actual cut geometry for a continuous glint across the joins.
        var covers=new GameObject[complete?c.Parts.Length:1];
        Bounds whole=default;
        for(int i=0;i<covers.Length;i++){
            var part=complete?c.Parts[i]:piece;
            var bounds=part.GetComponent<MeshRenderer>().bounds;
            if(i==0)whole=bounds;else whole.Encapsulate(bounds);
            var go=covers[i]=new GameObject("물빛 윤광");
            go.transform.SetParent(part.transform,false);
            go.AddComponent<MeshFilter>().sharedMesh=part.GetComponent<MeshFilter>().sharedMesh;
            var r=go.AddComponent<MeshRenderer>();
            r.shadowCastingMode=ShadowCastingMode.Off;
            r.receiveShadows=false;
            r.sharedMaterial=tideGlint;
        }
        var dir=(eyes.transform.right-Vector3.up*.42f).normalized;
        var size=whole.size;
        dir/=Mathf.Max(.1f,Mathf.Abs(dir.x)*size.x+Mathf.Abs(dir.y)*size.y+Mathf.Abs(dir.z)*size.z);
        var sweep=new Vector4(dir.x,dir.y,dir.z,.5f-Vector3.Dot(whole.center,dir));
        var block=new MaterialPropertyBlock();
        block.SetVector("_Sweep",sweep);
        float span=complete?1.05f:.47f;
        float at=Time.time;
        var original=pin.localScale;
        for(float t=0;t<1;t=(Time.time-at)/span){
            if(complete){
                float hop=Mathf.Sin(t*12f)*Mathf.Exp(-6*t);
                pin.localScale=Vector3.Scale(original,new(1-.04f*hop,1+.145f*hop,1-.04f*hop));
            }
            block.SetFloat("_Beat",t);
            foreach(var go in covers)go.GetComponent<MeshRenderer>().SetPropertyBlock(block);
            yield return null;
        }
        if(complete)pin.localScale=original;
        foreach(var go in covers)Destroy(go);
    }
}
