using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public sealed partial class MuseumGame : MonoBehaviour
{
    const int HandsLayer = 30;
    const int WorldMask=Physics.DefaultRaycastLayers & ~(1<<PuzzleCase.GuideLayer);
    int joined, completed;
    Camera gloveCamera;
    RelicPiece pointed;
    PuzzleCase station, inspected;
    Vector3 burstPoint;
    float impact=-5,wrong=-5,guideBlend;
    MuseumRoom room;
    CharacterController controller;
    Camera eyes;
    Transform hands, focus;
    RelicPiece carried;
    MuseumTool tool;
    BoxCrew crew;
    GalleryAudio sound;
    MuseumIcons icons;
    CleanupSpot targetSpot;
    readonly UpgradeBook gear=new();
    int cleaned, coins;
    float pitch=-7f, gravity, nextStroke, noticeUntil, openedAt;
    bool testing, working, moving, hints=true;
    string notice;
    static Font font;
    public static Font InterfaceFont {
        get {
            if(!font) font=Font.CreateDynamicFontFromOSFont(new[]{"Malgun Gothic","맑은 고딕","Arial"},32);
            return font;
        }
    }
    bool Full => carried;
    bool AllRestored => completed==room.Exhibits.Count;
    bool Reopened => AllRestored && cleaned==room.Spots.Length;

    void Start()
    {
        testing=Array.IndexOf(Environment.GetCommandLineArgs(),"-museumSmokeTest")>=0;
        bool oceanPreview=OceanMode(out var capture,out var stills);
        testing|=oceanPreview;
        room=new MuseumRoom(transform,testing?20261218:Environment.TickCount);
        InitializeProgress();
        CreatePlayer();
        crew=new BoxCrew(transform,eyes,room.HelperPosition);
        sound=new GalleryAudio(eyes.transform);
        icons=new MuseumIcons();
        foreach(var p in room.Shards)p.OnBump=OnBump;
        LoadFieldKit();
        InitOcean();
        BeginLesson();
        if(oceanPreview){StartCoroutine(OceanPreview(capture,stills));return;}
        if(Array.IndexOf(Environment.GetCommandLineArgs(),"-museumFilm")>=0){
            testing=true;StartCoroutine(RecordOpening());
        }else if(testing) StartCoroutine(RunChecks());
        else Lock(true);
    }

    void CreatePlayer()
    {
        var player=new GameObject("Restorer");
        // Unity's Ignore Raycast layer keeps our capsule out of pickup and cleaning casts.
        player.layer=LayerMask.NameToLayer("Ignore Raycast");
        player.transform.SetParent(transform,false);
        player.transform.position=new Vector3(0,.017f,-12.25f);
        player.transform.rotation=Quaternion.Euler(0,180,0);
        controller=player.AddComponent<CharacterController>();
        controller.height=1.70f; controller.radius=.28f; controller.center=new Vector3(0,.85f,0);
        controller.stepOffset=.21f;
        eyes=new GameObject("Gallery camera").AddComponent<Camera>();
        eyes.tag="MainCamera";
        eyes.transform.SetParent(player.transform,false);
        eyes.transform.localPosition=new(0,1.56f,0);
        eyes.transform.localRotation=Quaternion.Euler(pitch,0,0);
        eyes.nearClipPlane=.025f;
        eyes.farClipPlane=185;
        eyes.clearFlags=CameraClearFlags.SolidColor;
        eyes.backgroundColor=new Color(.87f,.94f,1);
        eyes.fieldOfView=62;
        eyes.cullingMask=~(1<<HandsLayer);
        eyes.allowHDR=false;
        var overlay=gloveCamera=new GameObject("Glove camera").AddComponent<Camera>();
        overlay.CopyFrom(eyes);
        overlay.transform.SetParent(eyes.transform,false);
        overlay.transform.SetLocalPositionAndRotation(Vector3.zero,Quaternion.identity);
        overlay.ResetWorldToCameraMatrix();
        overlay.ResetProjectionMatrix();
        overlay.clearFlags=CameraClearFlags.Depth;
        overlay.cullingMask=1<<HandsLayer;
        overlay.depth=eyes.depth+1;
        hands=new GameObject("Grip").transform;
        hands.SetParent(eyes.transform,false);
        hands.localPosition=new(0,-.282f,.92f);
    }

    void Update()
    {
        if(room==null||testing)return;
        working=moving=false;
        if(opening){AdvanceOpening();return;}
        if(lesson==Lesson.Unlocked){if(Time.time>=doorCue)BeginOpening();return;}
        if(HandleShopInput())return;
        if(Input.GetKeyDown(KeyCode.R)){SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);return;}
        if(Input.GetKeyDown(KeyCode.Escape)){Lock(false);return;}
        if(Cursor.lockState!=CursorLockMode.Locked){
            if(Input.GetMouseButtonDown(0))Lock(true);
            return;
        }
        if(Input.GetKeyDown(KeyCode.H))hints=!hints;
        if(Input.GetKeyDown(KeyCode.Alpha1))tool=MuseumTool.Broom;
        if(Input.GetKeyDown(KeyCode.Alpha2))tool=MuseumTool.Cloth;
        Move();
        Recover();
        Aim();
        if(Input.GetKeyDown(KeyCode.E))Interact();
        if(!waitForRelease&&Input.GetMouseButton(0)&&!Full&&targetSpot&&targetSpot.RequiredTool==tool&&!targetSpot.Finished){
            ScrubTarget(targetSpot,Time.deltaTime);
        }
        if(carried && (Input.GetMouseButtonDown(1)||Input.GetKeyDown(KeyCode.Q)))Release(Input.GetMouseButtonDown(1));

    }

    void LateUpdate()
    {
        if(crew==null)return;
        if(!Training)room.UpdateVisibility(eyes.transform.position, carried);
        // Move the carried fragment and both mittens aside when studying a socket.
        guideBlend=Mathf.MoveTowards(guideBlend,Full && station!=null && station.Near?1:0,Time.deltaTime*5.5f);
        var offset=new Vector3(.386f,-.047f,.022f)*guideBlend;
        hands.localPosition=new Vector3(0,-.282f,.92f)+offset;
        hands.localRotation=Quaternion.Euler(0,0,Mathf.Sin((Time.time-wrong)*49)*Mathf.Clamp01(1-(Time.time-wrong)*3)*9);
        float lower=Mathf.InverseLerp(-6f,-9f,controller.transform.position.z);
        var contact=working && targetSpot && targetSpot.RoomId==OceanId?targetSpot:null;
        crew.Tick(tool,working,Full,moving,Reopened,offset,lower,contact);
    }

    void Move()
    {
        controller.transform.Rotate(0,Input.GetAxisRaw("Mouse X")*1.83f,0);
        pitch=Mathf.Clamp(pitch-Input.GetAxisRaw("Mouse Y")*1.83f,-82,84);
        eyes.transform.localRotation=Quaternion.Euler(pitch,0,0);
        float x=(Input.GetKey(KeyCode.D)?1:0)-(Input.GetKey(KeyCode.A)?1:0);
        float z=(Input.GetKey(KeyCode.W)?1:0)-(Input.GetKey(KeyCode.S)?1:0);
        moving=x!=0||z!=0;
        Vector3 direction=controller.transform.TransformDirection(Vector3.ClampMagnitude(new(x,0,z),1));
        gravity=controller.isGrounded?-1.8f:gravity-19*Time.deltaTime;
        float speed=gear.WalkSpeed(Full);
        controller.Move((direction*speed+Vector3.up*gravity)*Time.deltaTime);
    }

    void Recover()
    {
        foreach(var p in room.Shards){
            if(p.Body.isKinematic)continue;
            if(!MuseumPlan.InBounds(p.transform.position))
                p.ReturnHome();
        }
        if(Input.GetKeyDown(KeyCode.T)){
            foreach(var p in room.Shards)if(!p.Body.isKinematic){
                p.ReturnHome();Physics.IgnoreCollision(p.GetComponent<Collider>(),controller);
            }
            Notify("놓치거나 던진 조각을 원래 자리로 돌렸어요");
        }
    }

    void Aim()
    {
        focus=null;targetSpot=null;station=null;pointed=null;inspected=null;
        Ray ray=new Ray(eyes.transform.position,eyes.transform.forward);
        const float toolReach=3.13f;
        float pickup=gear.PickupRange;
        bool hitWorld=Physics.Raycast(ray,out var hit,7.95f+gear.ExtraFitRange,WorldMask,QueryTriggerInteraction.Collide);
        if(hitWorld && (hit.distance<=toolReach || hit.distance<=pickup && hit.collider.TryGetComponent<RelicPiece>(out _)))
            focus=hit.collider.transform;
        if(focus){
            focus.TryGetComponent(out targetSpot);
            focus.TryGetComponent(out pointed);
        }
        int here=CurrentRoom;
        float inspectRange=hitWorld?Mathf.Min(6f,hit.distance):6f;
        foreach(var c in room.Exhibits){
            if(Training && (lesson!=Lesson.Repair || c!=Practice))continue;
            if(c.RoomId!=here && !c.Near)continue;
            if(c.Cut && !Full && !targetSpot && !pointed && c.Inspect(ray,ref inspectRange))inspected=c;
            bool facing=hitWorld && hit.collider.transform==c.Shell;
            c.UpdateGuide(eyes.transform.position,ray,facing,carried,gear.ExtraFitRange);
            if(station!=null&&station.Fits(carried))continue;
            if(facing || (c.Cut && c.Near && c.Hover>=0 && (station==null||c==carried?.Case)))station=c;
        }
        if(Full||station!=null||targetSpot||pointed)return;
        // Forgiving pickup only. Fitting requires aiming at a particular 3D region.
        if(Physics.SphereCast(ray,.085f,out var near,pickup,WorldMask,QueryTriggerInteraction.Collide)){
            var t=near.collider.transform;
            if(t.TryGetComponent<RelicPiece>(out var pick)){
                if(!hitWorld||near.distance<=hit.distance+.08f){focus=t;pointed=pick;}
            }else if(near.distance<=toolReach&&t.TryGetComponent(out targetSpot))focus=t;
        }
    }
    void Interact()
    {
        if(station!=null && Full){
            if(!Fit()){
                wrong=Time.time;sound.Play("miss");
                Notify(!station.Near?"진열장 앞으로 더 다가가세요":
                    station!=carried.Case?"다른 유물의 조각이에요":
                    station.Hover<0?"빈 모형을 직접 조준하세요":"다른 자리에 맞는 조각이에요");
            }
        } else if(focus && focus.TryGetComponent<RelicPiece>(out var piece)){
            Grab(piece);
        } else if(focus==crew.Helper){
            crew.Surprise();sound.Play("bonk");
            Notify(Reopened?"반장님도 오늘은 퇴근!":"반장님은 응원 담당입니다");
        }
    }
    void OnBump(Transform other)
    {
        if(testing)Debug.Log("Collision with "+other.name);
        if(other!=crew.Helper)return;
        sound.Play("bonk");crew.Surprise();Notify("취급 주의! 반장님도요");
    }
    static void Layer(Transform obj,int layer){
        obj.gameObject.layer=layer;foreach(Transform child in obj)Layer(child,layer);
    }

    bool Grab(RelicPiece piece)
    {
        if(Full||piece.Fitted||Training && (lesson!=Lesson.Repair||piece.Case!=Practice))return false;
        carried=piece;
        piece.Attach(hands,Vector3.zero);
        piece.transform.localScale=Vector3.one*piece.HoldScale;
        // Present the decorated surface to the player while carrying a curved side.
        float yaw=piece.Case.Cut?0:piece.Case.Id==2?0:piece.Order==1?-50:piece.Order==3?50:0;
        piece.transform.localRotation=Quaternion.Euler(10,yaw,0);
        Layer(piece.transform,HandsLayer);
        if(!fastForwardOcean)sound.Play("grab");
        noticeUntil=0;
        if(!OceanPaying)rewardUntil=0;
        return true;
    }

    void Release(bool toss)
    {
        Vector3 origin=eyes.transform.position;
        Vector3 direction=eyes.transform.forward;
        float radius=Mathf.Min(.57f,carried.Radius);
        float distance=1.01f;
        if(Physics.SphereCast(origin,radius,direction,out var obstacle,distance,WorldMask,QueryTriggerInteraction.Ignore))
            distance=Mathf.Max(0,obstacle.distance-.03f);
        Vector3 pos=origin+direction*distance-Vector3.up*.20f;
        pos.y=Mathf.Max(radius+.035f,pos.y);
        Layer(carried.transform,0);
        carried.Release(pos,toss?direction*6.65f+Vector3.up*1.38f:Vector3.zero);
        Physics.IgnoreCollision(carried.GetComponent<Collider>(),controller);
        carried=null;
        sound.Play(toss?"throw":"grab");
    }

    bool Fit()
    {
        if(station==null||!station.Fits(carried))return false;
        var piece=carried;
        var from=piece.transform.position;
        var rotation=piece.transform.rotation;
        Layer(piece.transform,0);
        station.Install(piece);
        joined++;carried=null;
        // Commit progress on the accepted placement. The delayed animation
        // must never grant currency or depend on where the player looks next.
        bool done=station.Complete;
        placed[station.RoomId]++;
        if(done){
            completed++;
            AwardCompletion(station.RoomId,station);
        }
        if(station.RoomId==OceanId){
            if(!fastForwardOcean)StartCoroutine(OceanSnap(piece,from,rotation,done));
            else CheckOpening();
        }else StartCoroutine(Snap(piece,from,rotation,done));
        return true;
    }
    IEnumerator Snap(RelicPiece piece,Vector3 from,Quaternion rot,bool done)
    {
        var obj=piece.transform;
        var goal=piece.Case.Pin.TransformPoint(piece.Socket);
        // An arcing slide into the slot followed by a small flash at the seam.
        for(float t=0;t<1;t+=Time.deltaTime*4.65f){
            float u=1-(1-t)*(1-t);
            obj.SetPositionAndRotation(Vector3.Lerp(from,goal,u)+Vector3.up*(.1f*Mathf.Sin(Mathf.PI*u)),
                                       Quaternion.Slerp(rot,Quaternion.identity,u));
            obj.localScale=Vector3.one*Mathf.Lerp(piece.HoldScale,1,u);
            yield return null;
        }
        obj.localScale=Vector3.one;
        obj.SetLocalPositionAndRotation(piece.Socket,Quaternion.identity);
        burstPoint=goal;impact=Time.time;
        sound.Play(done?"place":"snap");
        CheckOpening();
    }
    void ScrubTarget(CleanupSpot spot,float seconds)
    {
        working=true;
        if(Time.time>=nextStroke){
            if(spot.RoomId==OceanId)tide.Play(tool==MuseumTool.Broom?"brush":"wipe");
            else sound.Play(tool==MuseumTool.Broom?"sweep":"wipe");
            nextStroke=Time.time+.246f;
        }
        Sweep(spot,seconds);
    }

    void Sweep(CleanupSpot spot,float seconds)
    {
        float dt=seconds*gear.CleanRate;
        Clean(spot,tool,dt);
        if(Training)return;
        foreach(var nearby in room.Spots)
            if(nearby!=spot && !nearby.Finished && nearby.RoomId==spot.RoomId && nearby.RequiredTool==tool &&
               (spot.transform.position-nearby.transform.position).sqrMagnitude<=gear.SweepRadius*gear.SweepRadius)
                Clean(nearby,tool,dt);
    }
    void Clean(CleanupSpot spot,MuseumTool selected,float seconds)
    {
        if(!spot.gameObject.activeInHierarchy||!spot.Apply(selected,seconds))return;
        cleaned++;swept[spot.RoomId]++;
        bool sea=spot.RoomId==OceanId;
        if(sea)OceanClean(spot);
        else sound.Play("clean");
        if(!AwardCompletion(spot.RoomId,null)&&!sea)Notify("말끔해요!");
        CheckOpening();
    }
    void CheckOpening()
    {
        if(Training){ProgressLesson();return;}
        if(!Reopened)return;
        if(openedAt>0)return;
        room.Reopen();openedAt=Time.time;
        sound.Play("open");Lock(false);
    }
    void Notify(string msg){notice=msg;noticeUntil=Time.time+1.65f;}
    static void Lock(bool locked){
        Cursor.lockState=locked?CursorLockMode.Locked:CursorLockMode.None;
        Cursor.visible=!locked;
    }
    void OnDestroy(){
        DisposeOcean();
        ClearOpening();door?.Dispose();Lock(false);room?.Dispose();crew?.Dispose();icons?.Dispose();
    }
}
