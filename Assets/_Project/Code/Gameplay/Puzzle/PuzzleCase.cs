using UnityEngine;
using UnityEngine.Rendering;

// A station is always tied to its own five meshes. The colliders use the complete
// authoring mesh. Only the guide rendering is inset to expose the fracture lines.
public sealed class PuzzleCase
{
    public const int Count=5, GuideLayer=29;
    public static readonly string[] Models={"PlumJar","CraneVase","Starfall"};
    public static readonly string[] Names={"청화백자","운학문 청자","신라 금관"};
    public readonly Transform Pin, Shell;
    public readonly int Id;
    public readonly RelicPiece[] Parts=new RelicPiece[Count];
    readonly string displayName;
    public int RoomId {get;}=1;
    public bool Cut=>displayName!=null;
    public bool Big {get;}
    public string Name=>displayName??Names[Id];
    public int Installed{get;private set;}
    public bool Complete=>Installed==Parts.Length;
    public int Percent=>(Installed*100+Parts.Length/2)/Parts.Length;
    public bool Near{get;private set;}
    public int Hover{get;private set;}=-1;
    readonly MeshRenderer[] guides=new MeshRenderer[Count];
    readonly MeshCollider[] regions=new MeshCollider[Count];
    readonly GameObject[] marks;
    readonly GameObject glass, seal, lamp;
    readonly Light glow;
    readonly Material frost, alternate, hover, match;
    readonly TextMesh count;
    RelicPiece lastHeld;
    Bounds displayBounds;
    // The upper halves of display models have no blocking physics shapes.
    // Use local-space bounds for labels only, never for picking or fitting.
    public bool Inspect(Ray view,ref float distance){
        var local=new Ray(Pin.InverseTransformPoint(view.origin),Pin.InverseTransformDirection(view.direction));
        if(!displayBounds.IntersectRay(local,out float hit)||hit>=distance||hit<.02f)return false;
        distance=hit;
        return true;
    }
    public PuzzleCase(int id,Transform pin,Transform shell,GameObject[] marks,TextMesh count,
                      GameObject glass,GameObject seal,GameObject lamp,Light glow,Material[] finishes)
    {
        Pin=pin;Shell=shell;Id=id;this.marks=marks;this.count=count;
        this.glass=glass;this.seal=seal;this.lamp=lamp;this.glow=glow;
        frost=finishes[0];alternate=finishes[1];hover=finishes[2];match=finishes[3];
        lamp.SetActive(false);glass.SetActive(false);
    }

    public PuzzleCase(Transform pin,Transform shell,int id,int slot,string name,Material[] finishes,
                      Mesh[] sections,Material material,float scale,Vector3[] homes,System.Random random){
        Pin=pin;Shell=shell;Id=slot+10;RoomId=id;displayName=name;Big=id>1 && slot<2;
        Parts=new RelicPiece[sections.Length];
        frost=finishes[0];alternate=finishes[1];hover=finishes[2];match=finishes[3];
        for(int i=0;i<Parts.Length;i++){
            Mesh mesh=sections[i];var center=mesh.bounds.center;
            var coords=mesh.vertices;
            for(int j=0;j<coords.Length;j++)coords[j]=(coords[j]-center)*scale;
            mesh.vertices=coords;mesh.RecalculateBounds();
            Transform Child(string title){
                var t=new GameObject(title).transform;
                t.SetParent(Pin,false);
                t.localPosition=center*scale;
                return t;
            }
            var bounds=mesh.bounds;
            bounds.center+=center*scale;
            if(i==0)displayBounds=bounds;else displayBounds.Encapsulate(bounds);
            var source=Child(name+" · "+(i+1)).gameObject;
            source.AddComponent<MeshFilter>().sharedMesh=mesh;
            var r=source.AddComponent<MeshRenderer>();r.sharedMaterial=material;
            r.shadowCastingMode=ShadowCastingMode.Off;
            var part=Parts[i]=source.AddComponent<RelicPiece>();
            Quaternion spin=Quaternion.Euler(random.Next(-76,66),random.Next(-178,178),random.Next(-61,62));
            part.FromCut(this,i,Pin.parent,homes[i],spin,Big?1.11f:id==1?.55f:.68f);
        }
    }
    // The campus has hundreds of slices. Only allocate the exact guide colliders for visited displays.
    void MakeGuides(){
        if(guides[0])return;
        for(int i=0;i<Parts.Length;i++){
            var piece=Parts[i];
            var mesh=piece.GetComponent<MeshFilter>().sharedMesh;
            var zone=new GameObject("조립 위치 "+(i+1));zone.layer=GuideLayer;
            zone.transform.SetParent(Pin,false);zone.transform.localPosition=piece.Socket;
            regions[i]=zone.AddComponent<MeshCollider>();regions[i].sharedMesh=mesh;
            var preview=new GameObject("파단면");
            preview.transform.SetParent(zone.transform,false);
            preview.transform.localScale=Vector3.one*.96f;
            preview.AddComponent<MeshFilter>().sharedMesh=mesh;
            var r=guides[i]=preview.AddComponent<MeshRenderer>();
            r.shadowCastingMode=ShadowCastingMode.Off;r.receiveShadows=false;
            Paint(i,Base(i));r.enabled=false;
        }
    }
    public void Preview(bool active){
        if(Cut)return;
        seal.SetActive(!active);count.text=active?"":Installed+" / "+Count;
        lamp.SetActive(active);
    }

    public void Scatter(Transform floor,Vector3[] locations,System.Random rng)
    {
        var template=Resources.Load<GameObject>("Puzzles/"+Models[Id]);
        if(!template)throw new System.InvalidOperationException("Bake puzzle prefabs using the Museum menu first.");
        var model=Object.Instantiate(template,Pin,false).transform;
        for(int i=0;i<Count;i++){
            Transform part=model.GetChild(0);
            var mesh=part.GetComponent<MeshFilter>().sharedMesh;
            var zone=new GameObject(Name+" · "+(i+1));
            zone.layer=GuideLayer;
            zone.transform.SetParent(Pin,false);
            zone.transform.localPosition=part.localPosition;
            regions[i]=zone.AddComponent<MeshCollider>();
            regions[i].sharedMesh=mesh;
            var preview=new GameObject("복원 가이드");
            preview.transform.SetParent(zone.transform,false);
            preview.transform.localScale=Vector3.one*(Id==2?.958f:.949f);
            preview.AddComponent<MeshFilter>().sharedMesh=mesh;
            var r=guides[i]=preview.AddComponent<MeshRenderer>();
            r.shadowCastingMode=ShadowCastingMode.Off;
            r.receiveShadows=false;
            // Material slots follow the source submeshes, including the thin cut faces.
            Paint(i,Base(i));
            r.enabled=false;
            var piece=Parts[i]=part.gameObject.AddComponent<RelicPiece>();
            float tilt=Id==2?(i<2?0:89):(i==0?0:i==4?2:i==2?78:90);
            float turn=Id==2?0:i==1?-52:i==3?52:0;
            Quaternion rot=Quaternion.Euler(0,rng.Next(-150,151),0)
                          *Quaternion.Euler(tilt,0,0)*Quaternion.Euler(0,turn,0);
            piece.Initialize(this,i,floor,locations[i],rot);
        }
        // Anything after the five pieces is a fixed stand.
        while(model.childCount>0)model.GetChild(0).SetParent(Pin,false);
        Object.Destroy(model.gameObject);
        UpdateProgress();
    }

    Material Base(int i)=>i==0||i==2||i==4?frost:alternate;
    void Paint(int i,Material mat){
        var slots=new Material[regions[i].sharedMesh.subMeshCount];
        for(int k=0;k<slots.Length;k++)slots[k]=mat;
        guides[i].sharedMaterials=slots;
    }

    public int Trace(Ray ray,float extraReach=0)
    {
        float best=(Big?7.9f:4.6f)+extraReach;
        int selected=-1;
        for(int i=0;i<Parts.Length;i++){
            if(regions[i].Raycast(ray,out var hit,best)){
                best=hit.distance;
                selected=i;
            }
        }
        return selected;
    }

    public void UpdateGuide(Vector3 eye,Ray ray,bool facing,RelicPiece held,float extraReach)
    {
        Vector3 delta=eye-Pin.position;
        float radius=2.48f+extraReach;
        bool near=!Complete && delta.z<-.55f && new Vector2(delta.x,delta.z+.62f).sqrMagnitude<=radius*radius;
        if(Cut){
            radius=(Big?5.45f:2.73f)+extraReach;
            near=!Complete && (held||facing) && Mathf.Abs(delta.y)<2.4f &&
                delta.x*delta.x+delta.z*delta.z<=radius*radius;
            if(near)MakeGuides();
        }
        if(Near!=near){
            Near=near;
            for(int i=0;i<Parts.Length;i++){
                guides[i].enabled=near&&!Parts[i].Fitted;
                if(Cut)regions[i].enabled=near;
            }
            if(!Cut){
                seal.SetActive(!near && !Complete && Installed==0);
                glow.intensity=near?1.08f:Complete?1.76f:.58f;
            }
        }
        int next=Near&&(facing||Cut&&held)?Trace(ray,extraReach):-1;
        // A roof overhang or hollow ring can hide an entire slice from a standing
        // player's eye. Its actual centre remains an aimable point within that display.
        if(Cut && Near && held && held.Case==this && next!=held.Order){
            var d=held.StartPoint-eye;
            float z=Vector3.Dot(d,ray.direction);
            float tolerance=Big?.245f:.11f;
            if(z>.15f && (d-ray.direction*z).sqrMagnitude<tolerance*tolerance)
                next=held.Order;
        }
        if(next==Hover && lastHeld==held)return;
        lastHeld=held;
        if(Hover>=0)Paint(Hover,Base(Hover));
        Hover=next;
        if(next>=0&&!Parts[next].Fitted && held)
            Paint(next,held==Parts[next]?match:hover);
    }

    public bool Fits(RelicPiece piece) =>
        piece && !piece.Fitted && Near && Hover>=0 && Parts[Hover]==piece;

    public void Install(RelicPiece piece)
    {
        if(!Fits(piece))throw new System.InvalidOperationException("Invalid puzzle fit");
        piece.LockToCase();
        guides[piece.Order].enabled=false;
        Installed++;
        UpdateProgress();
        if(Complete){
            Near=false;Hover=-1;
            if(Cut){foreach(var region in regions)if(region)region.enabled=false;}
            else {glass.SetActive(true);lamp.SetActive(true);glow.intensity=1.76f;}
        }
    }
    void UpdateProgress(){
        if(Cut)return;
        count.text=Complete?"복원 완료":Installed+" / "+Count;
        for(int i=0;i<Count;i++) marks[i].SetActive(Parts[i].Fitted);
        if(Installed>0)seal.SetActive(false);
    }
}
