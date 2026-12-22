using System.Collections.Generic;
using UnityEngine;

// The tools are scenery. MuseumRoom owns the two simple collision volumes.
public static class FieldKit
{
    public static void Dress(Transform parent)
    {
        var kit = new GameObject("복원반 장비");
        kit.transform.SetParent(parent, false);
        var assets = kit.AddComponent<FieldKitAssets>();
        var model = new Model();
        assets.MakePalette();
        model.Trolley();
        model.Finish(assets, "청소 카트", new(-4, 0, -1.52f));
        model.PackingCase();
        model.Finish(assets, "완충재가 든 운송 상자", new(4.1f, 0, -1.83f));
        model.Cone();
        model.Finish(assets, "안전 고깔", new(5.93f, 0, -2.86f));
    }

    const int Ink = 0, Pine = 1, Jade = 2, Mint = 3, White = 4, Paper = 5, Gold = 6,
        Orange = 7, Cherry = 8, Cocoa = 9, Walnut = 10, Oak = 11, Straw = 12,
        Blue = 13, Foam = 14, Grey = 15;

    sealed class Model
    {
        readonly List<Vector3> v = new();
        readonly List<Vector2> uv = new();
        readonly List<int> indices = new();
        static readonly Vector3 Up = Vector3.up;
        static readonly Vector3 Front = Vector3.back;
        static readonly Vector3 Right = Vector3.right;

        public void Trolley()
        {
            // Two deep shelves, bumper rails, swivelling wheels and their forks.
            foreach (int s in new[] {-1, 1})
            {
                foreach (int f in new[] {-1, 1})
                {
                    var hub = new Vector3(.76f*s, .113f, .321f*f);
                    var axle = Quaternion.Euler(0, 9*s-8*f, 0)*Vector3.forward;
                    Tube(Ink, hub - axle*.041f, hub + axle*.041f, .113f);
                    Tube(Grey, hub - axle*.047f, hub + axle*.047f, .071f);
                    Tube(Pine, hub - axle*.057f, hub + axle*.057f, .029f);
                    Block(Pine, hub+new Vector3(0,.090f,0), new(.048f,.120f,.096f));
                    var post = new Vector3(.789f*s, .265f, .375f*f);
                    Tube(Pine, post, post+Up*.525f, .039f);
                    Tube(Gold, post+Up*.41f, post+Up*.444f, .041f);
                }
            }
            foreach (float h in new[] {.251f, .788f})
            {
                Block(Pine, new(0,h-.019f,0), new(1.85f,.073f,.931f), .081f);
                Block(Jade, new(0,h+.027f,0), new(1.87f,.080f,.95f), .09f);
                Block(Mint, new(0,h+.071f,0), new(1.733f,.017f,.804f), .054f);
                for (int i=-1; i<=1; i+=2)
                    Block(Jade,new(0,h+.08f,i*.439f),new(1.70f,.061f,.067f));
            }
            for (int i=-1;i<=1;i+=2)
            {
                Tube(Jade,new(-.785f,.84f,.33f*i),new(-.997f,1.091f,.33f*i),.035f);
                Tube(Gold,new(-.997f,1.091f,.34f*i),new(-.997f,1.091f,.24f*i),.039f);
            }
            Tube(Pine,new(-.997f,1.091f,-.26f),new(-.997f,1.091f,.26f),.046f);

            // Rolled cleaning cloths, a labelled supply bin, and a towel over the rail.
            Block(Blue,new(-.394f,.477f,0),new(.59f,.295f,.622f),.045f);
            Block(Pine,new(-.394f,.615f,0),new(.611f,.055f,.647f),.047f);
            Block(White,new(-.394f,.48f,-.315f),new(.26f,.145f,.007f));
            Block(Blue,new(-.394f,.48f,-.321f),new(.15f,.036f,.007f));
            for(int i=0;i<3;++i)
            {
                var c = new Vector3(i==2?.312f:.187f+i*.25f,i==2?.638f:.447f,0);
                Tube(i==1?Mint:Paper,c+Front*.32f,c-Front*.34f,.115f);
                Tube(i==1?Jade:Foam,c+Front*.33f,c+Front*.32f,.071f);
                Tube(i==1?Mint:White,c+Front*.333f,c+Front*.33f,.047f);
                Tube(i==1?Pine:Grey,c+Front*.338f,c+Front*.333f,.019f);
            }
            Block(White,new(.545f,.883f,-.311f),new(.336f,.045f,.361f),.012f);
            Block(White,new(.545f,.762f,-.481f),new(.336f,.271f,.033f));
            for(int j=0;j<2;j++)
                Block(Cherry,new(.545f,.661f+.025f*j,-.5f),new(.338f,.013f,.006f));

            // A pail with a folding brass handle and an enamel smiley face.
            var foot = new Vector3(-.416f,.868f,0);
            Tube(Gold,foot,foot+Up*.37f,.204f,.262f);
            Tube(Orange,foot+Up*.34f,foot+Up*.366f,.268f);
            Tube(Gold,foot+Up*.366f,foot+Up*.405f,.279f);
            Tube(Blue,foot+Up*.405f,foot+Up*.407f,.247f);
            for(int i=-1;i<=1;i+=2)
            {
                var pivot=foot+new Vector3(i*.26f,.316f,0);
                Tube(Cocoa,pivot,pivot+Right*i*.021f,.04f);
                Tube(Cocoa,pivot+Right*i*.022f,foot+new Vector3(i*.219f,.155f,-.249f),.011f);
                var eye=foot+new Vector3(i*.079f,.255f,-.223f);
                Tube(Ink,eye,eye+Front*.023f,.021f);
            }
            Tube(Cocoa,foot+new Vector3(-.219f,.155f,-.249f),foot+new Vector3(.219f,.155f,-.249f),.011f);
            Tube(Pine,foot+new Vector3(-.095f,.155f,-.249f),foot+new Vector3(.095f,.155f,-.249f),.023f);
            for(int i=0;i<11;i++)
            {
                float a=i*2.4f, r=.14f*Mathf.Sqrt(i*.1f);
                var c=foot+new Vector3(r*Mathf.Sin(a),.410f+.031f*Mathf.Cos(a),r*Mathf.Cos(a));
                float size=.064f+.019f*Mathf.Sin(i*1.71f);
                Tube(i%2==0?White:Mint,c-Up*size*.4f,c+Up*size*.48f,size,size*.79f);
                Tube(i%2==0?White:Mint,c+Up*size*.48f,c+Up*size*.78f,size*.79f,size*.31f);
            }
            Spray(new(.114f,.868f,-.045f),Mint,Pine,-19);
            Spray(new(.451f,.868f,.123f),White,Cherry,23);
            for(int i=0;i<2;i++)
                Block(i==0?Orange:Gold,new(.682f,.892f+i*.047f,-.126f),new(.217f,.047f,.153f),.028f);
        }

        void Spray(Vector3 p,int body,int cap,int angle)
        {
            var q=Quaternion.Euler(0,angle,0);
            Tube(body,p,p+Up*.194f,.099f);
            Tube(body,p+Up*.194f,p+Up*.26f,.099f,.057f);
            Tube(body,p+Up*.26f,p+Up*.316f,.057f);
            Tube(cap,p+Up*.299f,p+Up*.344f,.068f);
            Tube(cap,p+Up*.056f,p+Up*.16f,.101f);
            Block(cap,p+Up*.37f,new(.207f,.059f,.074f),.017f,q);
            Tube(Gold,p+Up*.369f+q*Right*.093f,p+Up*.369f+q*Right*.133f,.035f);
            Tube(cap,p+Up*.352f+q*Right*.055f,p+Up*.261f+q*Right*.105f,.014f);
            var label=p+Up*.109f+q*Front*.10f;
            Tube(White,label,label+q*Front*.006f,.039f);
        }

        public void PackingCase()
        {
            // Open wooden crate. Slatted outside, recessed corner plates, and a foam insert.
            const float w=.866f, d=.486f;
            Block(Walnut,new(0,.288f,0),new(1.729f,.54f,.974f));
            for(int s=-1;s<=1;s+=2)
            {
                for(int i=0;i<4;i++)
                {
                    float y=.139f+.137f*i;
                    int wood=i%2==1?Oak:Straw;
                    Block(wood,new(0,y,d*s),new(1.704f,.132f,.042f));
                    Block(wood,new(w*s,y,0),new(.046f,.132f,.99f));
                }
                for(int i=0;i<2;i++)
                {
                    float y=.058f+.586f*i;
                    Block(Walnut,new(0,y,d*s),new(1.802f,.116f,.099f));
                    Block(Walnut,new(w*s,y,0),new(.105f,.116f,1.026f));
                }
                foreach(int f in new[]{-1,1})
                {
                    Block(Walnut,new(s*.715f,.353f,d*f),new(.111f,.684f,.123f));
                    foreach(float y in new[]{.08f,.624f})
                    {
                        Block(Pine,new(s*.839f,y,f*.505f),new(.166f,.142f,.078f));
                        Block(Pine,new(s*.891f,y,f*.446f),new(.062f,.142f,.155f));
                        Tube(Gold,new(s*.832f,y,f*.541f),new(s*.832f,y,f*.551f),.016f);
                    }
                }
                Block(Cocoa,new(s*.899f,.451f,0),new(.026f,.163f,.386f));
                Block(Pine,new(s*.919f,.451f,0),new(.027f,.065f,.319f));
                Block(Paper,new(s*.663f,.606f,0),new(.314f,.134f,.864f),.024f);
                Block(Paper,new(0,.60f,s*.366f),new(1.028f,.141f,.134f),.022f);
            }
            Block(Foam,new(0,.551f,0),new(1.626f,.079f,.81f));
            Block(White,new(-.075f,.624f,0),new(.107f,.102f,.624f),.018f);
            for(int j=0;j<5;j++)
                Block(White,new(.205f+j*.048f,.61f+j*.012f,.1f-j*.048f),new(.14f,.069f,.10f),.014f,Quaternion.Euler(0,j*21,0));

            // The half-open lid leans back slightly, still inside the crate's footprint.
            var rotation=Quaternion.Euler(-80,3,0);
            var hinge=new Vector3(.003f,.694f,.313f);
            void Lid(int paint, Vector3 p, Vector3 dimensions)
                => Block(paint,hinge+rotation*p,dimensions,.008f,rotation);
            Lid(Oak,new(0,0,.381f),new(1.73f,.079f,.75f));
            Lid(Foam,new(0,.046f,.381f),new(1.61f,.06f,.637f));
            Lid(Paper,new(0,.072f,.381f),new(1.531f,.031f,.565f));
            for(int s=-1;s<=1;s+=2)
            {
                Lid(Walnut,new(.825f*s,0,.381f),new(.083f,.16f,.746f));
                Lid(Walnut,new(0,0,.381f+s*.341f),new(1.718f,.145f,.078f));
                Lid(Jade,new(.595f*s,.092f,.381f),new(.062f,.019f,.627f));
                Lid(Pine,new(.595f*s,.115f,.356f),new(.098f,.028f,.078f));
                Lid(Gold,new(.595f*s,.131f,.36f),new(.064f,.005f,.031f));
                Lid(Pine,new(.47f*s,.039f,.02f),new(.125f,.122f,.078f));
            }
            // Fragile wineglass and twin orientation arrows, built as raised stencil marks.
            Block(Paper,new(-.324f,.343f,-.514f),new(.322f,.347f,.018f),.007f);
            Tube(Cherry,new(-.324f,.332f,-.528f),new(-.324f,.459f,-.528f),.023f,.09f,.10f);
            Block(Cherry,new(-.324f,.296f,-.534f),new(.025f,.105f,.011f));
            Block(Cherry,new(-.324f,.242f,-.534f),new(.124f,.023f,.011f));
            Block(Paper,new(.198f,.355f,-.515f),new(.45f,.274f,.02f));
            for(int i=0;i<2;i++)
            {
                var x=.1f+.196f*i;
                Block(Cherry,new(x,.342f,-.532f),new(.039f,.151f,.009f));
                for(int s=-1;s<=1;s+=2)
                    Block(Cherry,new(x+.034f*s,.4f,-.534f),new(.038f,.116f,.009f),.003f,Quaternion.Euler(0,0,s*44));
            }
        }

        public void Cone()
        {
            Block(Ink,new(0,.028f,0),new(.412f,.056f,.412f),.041f);
            Block(Orange,new(0,.061f,0),new(.384f,.037f,.384f),.038f);
            float[] h={.078f,.215f,.295f,.382f,.457f,.55f};
            for(int i=1;i<h.Length;++i)
                Tube(i%2==0?Paper:Orange,Up*h[i-1],Up*h[i],.177f-.257f*h[i-1],.177f-.257f*h[i]);
            Tube(Orange,Up*.544f,Up*.57f,.044f);
            Tube(Cocoa,Up*.57f,Up*.572f,.027f);
        }

        // All colours share a point-filtered swatch texture, so each prop needs one draw.
        void Vertex(int paint,Vector3 point)
        {
            indices.Add(v.Count); v.Add(point); uv.Add(new((paint+.5f)/16f,.5f));
        }
        void Face(int paint, Vector3 a, Vector3 b, Vector3 c, Vector3 d)
        {
            int start=v.Count;
            Vertex(paint,a);Vertex(paint,b);Vertex(paint,c);
            indices.Add(start);indices.Add(start+2);Vertex(paint,d);
        }
        void Edge(int paint,Vector3 a,Vector3 b,Vector3 c,Vector3 d,Vector3 bottom,Vector3 top)
        {
            Face(paint,a,b,c,d);
            Vertex(paint,bottom);Vertex(paint,a);Vertex(paint,d);
            Vertex(paint,top);Vertex(paint,c);Vertex(paint,b);
        }
        void Tube(int paint,Vector3 bottom,Vector3 top,float low,float high=-1,float depth=1)
        {
            if(high<0)high=low;
            var dir=(top-bottom).normalized;
            var x=Vector3.Cross(dir,Mathf.Abs(dir.z)<.92f ? Vector3.forward : Right).normalized;
            var y=Vector3.Cross(x,dir);
            const int count=16;
            var prev=x;
            for(int i=1;i<=count;i++)
            {
                float angle=i*2*Mathf.PI/count;
                var step=x*Mathf.Cos(angle)+y*(Mathf.Sin(angle)*depth);
                Edge(paint,bottom+prev*low,top+prev*high,top+step*high,bottom+step*low,bottom,top);
                prev=step;
            }
        }
        void Block(int paint,Vector3 p,Vector3 size,float chamfer=.004f,Quaternion? rotation=null)
        {
            var q=rotation??Quaternion.identity;
            float x=size.x*.5f,z=size.z*.5f,r=Mathf.Min(chamfer,.93f*Mathf.Min(x,z));
            var h=q*(Up*size.y*.5f);
            var a=p+q*new Vector3(-x+r,0,-z);
            for(int j=0;j<8;j++)
            {
                float u=j switch{0=>x-r,1 or 2=>x,3=>x-r,4=>-x+r,5 or 6=>-x,_=>-x+r};
                float t=j switch{0=>-z,1=>-z+r,2=>z-r,3 or 4=>z,5=>z-r,6=>-z+r,_=>-z};
                var b=p+q*new Vector3(u,0,t);
                Edge(paint,a-h,a+h,b+h,b-h,p-h,p+h);
                a=b;
            }
        }
        public void Finish(FieldKitAssets owner,string name,Vector3 position)
        {
            var mesh = new Mesh { name=name };
            mesh.SetVertices(v);mesh.SetUVs(0,uv);mesh.SetTriangles(indices,0);
            mesh.RecalculateNormals();mesh.RecalculateBounds();mesh.UploadMeshData(true);
            var obj=new GameObject(name);
            obj.transform.SetParent(owner.transform,false);
            obj.transform.localPosition=position;
            obj.AddComponent<MeshFilter>().sharedMesh=mesh;
            obj.AddComponent<MeshRenderer>().sharedMaterial=owner.Paint;
            owner.Meshes.Add(mesh);
            v.Clear();indices.Clear();uv.Clear();
        }
    }
}

internal sealed class FieldKitAssets : MonoBehaviour
{
    public readonly List<Mesh> Meshes=new();
    public Material Paint { get; private set; }
    Texture2D swatches;
    public void MakePalette()
    {
        int[] colors={0x362932,0x215756,0x62ad98,0x95e3cd,0xfff8e6,0xffedc9,0xffbb37,
            0xea612b,0xcd4032,0x6c3b27,0xa65e32,0xd88c4d,0xe39b56,0x458ba4,0xc9bda4,0x988e87};
        swatches=new Texture2D(colors.Length,1,TextureFormat.RGBA32,false)
            {name="복원반 장비 색상",filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};
        for(int i=0;i<colors.Length;i++)
        {
            int c=colors[i];
            swatches.SetPixel(i,0,new Color32((byte)(c>>16),(byte)(c>>8),(byte)c,255));
        }
        swatches.Apply(false,true);
        Paint=new Material(Resources.Load<Material>("MuseumBase"))
            {name="복원반 장비 도장",color=Color.white,mainTexture=swatches};
        Paint.SetFloat("_Glossiness",.23f);
    }
    void OnDestroy()
    {
        foreach(var m in Meshes)if(m)Destroy(m);
        if(Paint)Destroy(Paint);
        if(swatches)Destroy(swatches);
    }
}
