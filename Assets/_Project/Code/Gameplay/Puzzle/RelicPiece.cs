using UnityEngine;

public sealed class RelicPiece : MonoBehaviour
{
    public int Order { get; private set; }
    public Rigidbody Body { get; private set; }
    public Vector3 Home { get; private set; }
    public Quaternion RestingRotation { get; private set; }
    public PuzzleCase Case { get; private set; }
    public Vector3 Socket { get; private set; }
    public bool Fitted { get; private set; }
    public string Label => Case == null ? name : Case.Name+" 조각";
    public System.Action<Transform> OnBump;
    Transform storage;
    bool airborne;
    Collider shape;
    Mesh collisionMesh;
    public GameObject Contact;
    internal System.Action<bool> SetGalleryShadow;
    public float HoldScale { get; private set; }
    public float Radius { get; private set; }
    public float FloorScale {get;private set;}=1;
    public float Delay {get;private set;}
    public float AirTime {get;private set;}
    public Vector3 StartPoint=>Case.Pin.TransformPoint(Socket);
    // The first spill stays close to its case. T and the contact shadow use
    // the same landing point as the cinematic.
    public void SetLanding(float x,float z){
        Home=new Vector3(x,Home.y,z);
        if(Contact)Contact.transform.position=new(x,Contact.transform.position.y,z);
    }
    public void PrepareTake(){
        Attach(Case.Pin,Socket);
        // Ballistic arc to a pre-validated walkable landing point.
        float distance=(Home-StartPoint).magnitude;
        AirTime=Mathf.Clamp(.58f+distance*.051f,.66f,1.32f);
        float at=Case.RoomId switch {1=>6.5f,10=>7.44f,18=>8.71f,_=>6.71f+(Case.RoomId%8)*.27f};
        Delay=at+Order*.063f+(Case.Id%5)*.036f;
    }
    public void Film(float clock){
        var t=transform;
        float delay=clock-Delay;
        if(delay<0){
            float tremor=Mathf.SmoothStep(0,1,Mathf.InverseLerp(3.6f,5.95f,clock));
            var q=Quaternion.Euler(3*Mathf.Sin(clock*21+Case.Id)*tremor,0,6*Mathf.Sin(clock*27+Case.Id)*tremor);
            t.SetLocalPositionAndRotation(q*Socket,q);return;
        }
        float u=delay/AirTime;
        if(u>=1.27f){
            if(!shape.enabled)ReturnHome();
            return;
        }
        Vector3 a=StartPoint;
        var end=Home;
        var v=Vector3.Lerp(a,end,Mathf.Min(1,u));
        float y=u<=1?4.905f*AirTime*AirTime*u*(1-u):.142f*Mathf.Sin((u-1)*Mathf.PI/.27f);
        float k=Mathf.Min(1,u);
        var spin=Quaternion.AngleAxis(k*360f,new Vector3(.34f+Order,.55f,1));
        t.SetPositionAndRotation(v+Vector3.up*y,Quaternion.Slerp(Case.Pin.rotation,RestingRotation,k)*spin);
        t.localScale=Vector3.one*Mathf.SmoothStep(1,FloorScale,Mathf.Clamp01(k*1.72f));
    }
    public void FromCut(PuzzleCase station,int order,Transform storageRoot,Vector3 pos,Quaternion spin,float desired){
        Case=station;Socket=transform.localPosition;
        transform.SetParent(storageRoot,false);
        Mesh mesh=GetComponent<MeshFilter>().sharedMesh;
        Vector3 size=mesh.bounds.size;
        float span=Mathf.Max(size.x,size.y,size.z,.08f);
        FloorScale=Mathf.Min(1.32f,desired/span);
        Radius=mesh.bounds.extents.magnitude*FloorScale;
        HoldScale=.425f/Mathf.Max(size.x,size.y*1.31f,size.z,.13f);
        var box=gameObject.AddComponent<BoxCollider>();
        box.size=Vector3.Max(size,Vector3.one*(.135f/FloorScale));
        box.center=mesh.bounds.center;
        Configure(order);
        RestingRotation=spin;
        float min=0;
        foreach(var vertex in mesh.vertices)min=Mathf.Min(min,(spin*vertex).y);
        Home=pos+Vector3.up*(.019f-min*FloorScale);
        ReturnHome();
    }

    public void Configure(int order)
    {
        Order=order;
        storage=transform.parent;
        Home=transform.position;
        RestingRotation=transform.rotation;
        shape=GetComponent<Collider>();
        Body=GetComponent<Rigidbody>();
        if(!Body) Body=gameObject.AddComponent<Rigidbody>();
        Body.collisionDetectionMode=CollisionDetectionMode.ContinuousSpeculative;
    }

    public void Initialize(PuzzleCase station,int order,Transform floor,Vector3 pos,Quaternion rotation)
    {
        Case=station;
        Socket=transform.localPosition;
        transform.SetParent(floor,false);
        var mesh=GetComponent<MeshFilter>().sharedMesh;
        var size=mesh.bounds.size;
        // Stable collision hulls keep the hollow lips and narrow ornaments pickable.
        var hull=gameObject.AddComponent<MeshCollider>();
        var vertices=mesh.vertices;
        collisionMesh=CollisionHull(vertices);
        // AddComponent initially binds the detailed render mesh. Replace it before cooking.
        hull.sharedMesh=collisionMesh;
        hull.convex=true;
        Configure(order);
        float low=float.PositiveInfinity;
        foreach(var v in vertices) low=Mathf.Min(low,(rotation*v).y);
        Home=pos+Vector3.up*(.009f-low);
        RestingRotation=rotation;
        Radius=mesh.bounds.extents.magnitude;
        HoldScale=Mathf.Clamp(.43f/Mathf.Max(size.x,size.y*1.33f,size.z),.36f,1.05f);
        ReturnHome();
    }

    public void Attach(Transform anchor,Vector3 localPosition)
    {
        if(Contact)Contact.SetActive(false);
        SetGalleryShadow?.Invoke(false);
        airborne=false;
        if(!Body.isKinematic){Body.linearVelocity=Vector3.zero;Body.angularVelocity=Vector3.zero;}
        Body.interpolation=RigidbodyInterpolation.None;
        Body.isKinematic=true;
        Body.detectCollisions=false;
        shape.enabled=false;
        transform.SetParent(anchor,false);
        transform.localScale=Vector3.one;
        transform.SetLocalPositionAndRotation(localPosition,Quaternion.identity);
    }

    public void LockToCase()
    {
        Attach(Case.Pin,Socket);
        Fitted=true;
    }

    public void Release(Vector3 position,Vector3 velocity)
    {
        if(Fitted)return;
        transform.SetParent(storage,false);
        transform.localScale=Vector3.one*FloorScale;
        transform.SetPositionAndRotation(position,Quaternion.identity);
        shape.enabled=true;
        Body.detectCollisions=true;
        Body.isKinematic=false;
        Body.position=position;
        Body.rotation=Quaternion.identity;
        Body.interpolation=RigidbodyInterpolation.Interpolate;
        Body.linearVelocity=velocity;
        airborne=velocity.sqrMagnitude>1;
        Body.angularVelocity=airborne?new Vector3(4,2,0):Vector3.zero;
        Body.WakeUp();
    }

    public void ReturnHome()
    {
        if(Fitted)return;
        Attach(storage,Vector3.zero);
        transform.localScale=Vector3.one*FloorScale;
        transform.SetPositionAndRotation(Home,RestingRotation);
        Body.position=Home;
        Body.rotation=RestingRotation;
        if(Contact)Contact.SetActive(true);
        SetGalleryShadow?.Invoke(true);
        shape.enabled=true;
        Body.detectCollisions=true;
    }
    // The decorated render mesh can exceed PhysX's convex cooking limit. Use
    // its support points along a low-resolution globe for floor/throw physics.
    // The stationary puzzle target continues to use every original triangle.
    static Mesh CollisionHull(Vector3[] source)
    {
        const int slices=12, rings=8;
        var verts=new Vector3[(rings+1)*slices];
        var faces=new System.Collections.Generic.List<int>();
        for(int y=0;y<=rings;y++){
            float a=(y/(float)rings-.5f)*Mathf.PI;
            for(int x=0;x<slices;x++){
                float b=x*Mathf.PI*2/slices;
                var dir=new Vector3(Mathf.Sin(b)*Mathf.Cos(a),Mathf.Sin(a),Mathf.Cos(b)*Mathf.Cos(a));
                if(y==0||y==rings)dir=y==0?Vector3.down:Vector3.up;
                int k=y*slices+x;
                float best=float.NegativeInfinity;
                foreach(var p in source){
                    float d=Vector3.Dot(p,dir);
                    if(d>best){best=d;verts[k]=p;}
                }
            }
        }
        void Tri(int a,int b,int c){
            if(Vector3.Cross(verts[b]-verts[a],verts[c]-verts[a]).sqrMagnitude<1e-14f)return;
            faces.Add(a);faces.Add(b);faces.Add(c);
        }
        for(int i=0;i<rings;i++)
        for(int j=0;j<slices;j++){
            int k=i*slices+j,next=i*slices+(j+1)%slices;
            Tri(k,next,k+slices);Tri(next,next+slices,k+slices);
        }
        var mesh=new Mesh {name="Low-poly throw hull",vertices=verts};
        mesh.SetTriangles(faces,0);
        return mesh;
    }
    void OnDestroy(){if(collisionMesh)Destroy(collisionMesh);}
    void OnCollisionEnter(Collision hit)
    {
        if(!airborne)return;
        OnBump?.Invoke(hit.collider.transform);
        if(!hit.collider.TryGetComponent<CharacterController>(out _))airborne=false;
    }
}
