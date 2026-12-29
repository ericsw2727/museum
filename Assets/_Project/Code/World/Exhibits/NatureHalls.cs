using UnityEngine;
using static UnityEngine.Mathf;

// Permanently displayed pieces. Coordinates are local to the top of the plinth.
public static class NatureHalls
{
    public static readonly string[] Names = {
        "혹등고래","대항해","등대섬","해저탐사","앵무조개","대왕오징어",
        "천년고목","야생화","버섯숲","호랑나비","공룡시대","고대화석"
    };

    public static void Build(HallMesh m,int theme,int index)
    {
        switch((theme-2)*6+index)
        {
            case 0: Whale(m); break;
            case 1: Ship(m); break;
            case 2: Beacon(m); break;
            case 3: Sub(m); break;
            case 4: Nautilus(m); break;
            case 5: Squid(m); break;
            case 6: Forest(m); break;
            case 7: Meadow(m); break;
            case 8: Mushrooms(m); break;
            case 9: Butterfly(m); break;
            case 10: Dinosaur(m); break;
            case 11: Fossil(m); break;
        }
    }

    const int Milk=0xfff3ce, Gold=0xfbb237, Ink=0x1d2d42, Wood=0x68372d, Rust=0xcf502f;
    static Quaternion Z(float angle)=>Quaternion.Euler(0,0,angle);
    static Vector3 Rad(float a)=>new(Cos(a),0,Sin(a));
    static void Stem(HallMesh m,Vector3 a,Vector3 b,float r,float end,int color,int n=9)
    {
        m.Frustum((a+b)*.5f,r,end,(b-a).magnitude,color,n,Quaternion.FromToRotation(Vector3.up,b-a));
    }
    static void Oval(HallMesh m,Vector3 a,Vector3 b,float width,float depth,int color,int sides=10)
    {
        m.Ball((a+b)*.5f,new(width,(a-b).magnitude,depth),color,Quaternion.FromToRotation(Vector3.up,b-a),sides);
    }
    static void Eye(HallMesh m,Vector3 p,int side,float r)
    {
        m.Ball(p,new(2*r,2*r,r),Ink,default,10);
        m.Ball(p+new Vector3(-.28f,.3f,.45f*side)*r,new Vector3(.54f,.54f,.24f)*r,Milk,default,8);
    }
    static void Waves(HallMesh m)
    {
        for(int i=0;i<9;i++){
            float x=(i-4)*.4f, h=.23f+.10f*Cos(i*4);
            m.Ball(new(x,.17f,0),new(.84f,.36f+h,1.65f-.20f*Abs(i-4)),i%2==0?0x237993:0x389fb5,Z(-13),8);
            m.Ball(new(x-.05f,.23f,-.38f),new(.62f,h+.09f,.75f),0x81dad4,Z(-15),8);
            m.Ball(new(x-.20f,.32f+h*.27f,-.50f),new(.28f,.14f,.23f),Milk,Z(-17),8);
        }
    }

    static void Whale(HallMesh m)
    {
        Waves(m);
        const int Blue=0x226ab1, Sky=0x4299d4, Ice=0xd8f6ff, Foam=0x79dfef;
        // Elliptical cross-sections from the round snout to the tail stock.
        // The pale throat shares vertices with the body so no detail is buried
        // inside another solid when the four puzzle pieces lock together.
        Vector4[] rings={
            new(-1.97f,2.76f,.02f,.03f), new(-1.87f,2.75f,.40f,.48f),
            new(-1.61f,2.72f,.65f,.73f), new(-1.20f,2.62f,.86f,.87f),
            new(-.72f,2.47f,.97f,.93f), new(-.27f,2.25f,.93f,.91f),
            new(.13f,1.99f,.79f,.76f), new(.49f,1.69f,.60f,.60f),
            new(.76f,1.34f,.42f,.43f), new(.94f,1.01f,.29f,.31f),
            new(1.11f,.75f,.19f,.24f)
        };
        Vector3 Skin(int i,float j,float lift=0){
            var b=rings[i];
            float a=j*PI/10;
            return new(b.x,b.y+(b.z+lift)*Sin(a),-(b.w+lift)*Cos(a));
        }
        for(int i=0;i<rings.Length-1;i++){
            for(int j=0;j<20;j++){
                int tint=j>=11&&j<19?Ice:j==10||j==19?0x154887:j<2||j>=8?Blue:Sky;
                m.Quad(Skin(i,j),Skin(i,j+1),Skin(i+1,j+1),Skin(i+1,j),tint);
            }
            if(i<7)for(int k=12;k<=18;k++)
                m.Rod(Skin(i,k,.005f),Skin(i+1,k,.005f),.014f,0x76bdca,6);
        }
        for(int s=-1;s<=1;s+=2){
            int lip=s<0?19:11;
            for(int j=0;j<3;j++)m.Rod(Skin(j,lip,.012f),Skin(j+1,lip,.012f),.032f,Ink,7);
            m.Rod(Skin(3,lip,.012f),new(-1.12f,2.43f,.884f*s),.033f,Ink);
            Eye(m,new(-1.20f,2.70f,.87f*s),s,.153f);
            m.Ball(new(-.935f,2.44f,.921f*s),new(.218f,.105f,.047f),0xff9c72,Z(-11),10);
            for(int j=0;j<4;j++){
                var spot=Skin(3+j,s<0?1.8f:8.2f,.015f);
                m.Ball(spot,new(.142f,.064f,.081f),0x97dcff,Z(-19),8);
            }
            // Long pectoral flippers with pale edges and paired flukes.
            Oval(m,new(-.47f,2.14f,.74f*s),new(1.01f,1.48f,1.42f*s),.49f,.25f,0x184f93,12);
            Oval(m,new(-.44f,2.16f,.81f*s),new(.91f,1.52f,1.48f*s),.39f,.26f,Sky,12);
            Oval(m,new(.97f,.67f,0),new(1.78f,1.04f,1.03f*s),.46f,.21f,Blue);
            for(int j=0;j<4;j++){
                float h=.25f+j*.18f;
                m.Ball(new(.65f+j*.17f,.52f+h*.36f,s*(.36f+j*.14f)),new(.24f,h,.25f),j%2==0?Ice:Foam,Z(-20),8);
            }
        }
        Stem(m,new(.32f,2.35f,0),new(.89f,2.46f,0),.25f,0,Sky);
        for(int k=-1;k<=1;k++){
            var p=new Vector3(-.79f,3.36f,0);
            for(int j=1;j<=6;j++){
                var next=new Vector3(-.79f+.115f*j*k,3.37f+.31f*j-(k==0?.028f:.038f)*j*j,.03f*j*k);
                Stem(m,p,next,.04f,.037f,Foam,7);p=next;
            }
            m.Ball(p,new(.21f,.27f,.21f),0x62d7f4,Z(k*32),10);
            m.Ball(p+new Vector3(-.024f,.054f,-.085f),Vector3.one*.07f,Ice,default,7);
        }
    }

    static void Ship(HallMesh m)
    {
        Waves(m);
        // Curved bow, clinker planking, twin masts and visibly billowing canvas.
        for(int i=0;i<5;i++){
            float len=2.68f+.26f*i;
            m.Box(new(0,.48f+i*.135f,0),new(len,.139f,.78f+i*.10f),
                i==4?Gold:i==3?0x304e63:i%2==0?Wood:0x9f5230);
        }
        for(int s=-1;s<=1;s+=2){
            m.Rod(new(1.19f*s,.43f,0),new(2.12f*s,1.33f,0),.086f,Wood);
            for(int i=-3;i<=3;i++)m.Rod(new(i*.49f,.87f,.54f*s),new(i*.49f,.87f,.58f*s),.083f,Gold);
        }
        for(int i=0;i<2;i++){
            float x=i==0?-.75f:.87f, h=i==0?4.35f:3.55f;
            m.Cyl(new(x,(h+1)*.5f,0),.055f,h-1,Wood);
            m.Ball(new(x,h,0),new(.16f,.16f,.16f),Gold,default,8);
            m.Tri(new(x,h-.03f,0),new(x+.75f,h-.17f,-.06f),new(x,h-.36f,0),Rust);
            m.Rod(new(x,h-.28f,0),new(i==0?-1.87f:1.87f,1.16f,0),.018f,Wood);
            for(int tier=0;tier<2;tier++){
                float lo=1.24f+tier*(h-1.66f)*.5f, hi=lo+(h-1.66f)*.5f-.07f;
                float w=tier==0?.79f:.64f;
                m.Rod(new(x-w,hi,-.12f),new(x+w,hi,-.12f),.041f,Wood);
                Vector3 P(int k,int j) {
                    float t=j/6f;
                    return new(x+w*(k/2.5f-1)*(.93f-.13f*t),Lerp(lo,hi,t),-.106f-.33f*Sin(PI*t));
                }
                for(int k=0;k<5;k++)
                    for(int j=0;j<6;j++)
                        m.Quad(P(k,j),P(k,j+1),P(k+1,j+1),P(k+1,j),k%2==0?Milk:0xdf5637);
            }
        }
    }

    static void Beacon(HallMesh m)
    {
        Waves(m);
        for(int k=0;k<11;k++){
            var p=Rad(k*2.4f)*(k*.126f)+Vector3.up*.34f;
            m.Ball(p,new(1.33f,.85f+.32f*Cos(k),1.23f),k%2==0?0x797e81:0x575b69,Z(k*9),7);
        }
        for(int k=0;k<5;k++){
            float r=.74f-.06f*k;
            m.Frustum(new(0,.77f+.52f*k,0),r,r-.06f,.52f,k%2==0?Milk:Rust,16);
            if(k%2!=0)m.Box(new(0,.77f+.52f*k,-r),new(.19f,.29f,.08f),Ink);
        }
        m.Cyl(new(0,3.17f,0),.77f,.14f,Ink);
        m.Cyl(new(0,3.58f,0),.45f,.69f,0xffdf7d);
        for(int i=0;i<12;i++){
            var d=Rad(i*PI/6f);
            m.Rod(d*.70f+Vector3.up*3.22f,d*.70f+Vector3.up*3.56f,.019f,Ink,6);
            m.Rod(d*.70f+Vector3.up*3.56f,Rad((i+1)*PI/6f)*.70f+Vector3.up*3.56f,.024f,Ink,6);
            if(i%2==0)m.Rod(d*.45f+Vector3.up*3.22f,d*.45f+Vector3.up*3.95f,.044f,Ink,6);
        }
        m.Frustum(new(0,4.12f,0),.7f,.12f,.46f,Rust,12);
        m.Ball(new(0,4.41f,0),new(.23f,.23f,.23f),Gold,default,8);
        for(int i=0;i<2;i++)for(int s=-1;s<=1;s+=2){
            var p=new Vector3(i==0?-1.33f:1.53f,2.4f+i*.49f,-.18f);
            Oval(m,p,p+new Vector3(.50f*s,.19f,0),.10f,.21f,Milk);
        }
    }

    static void Sub(HallMesh m)
    {
        Waves(m);
        m.Cyl(new(0,.78f,0),.11f,1.35f,Ink);
        m.Ball(new(-.12f,1.85f,0),new(3.62f,1.83f,1.76f),0xffb223,default,16);
        m.Ball(new(-.26f,1.42f,0),new(3.09f,1.05f,1.55f),0xda632a);
        m.Cyl(new(-.20f,2.75f,0),.54f,.6f,Gold);
        m.Cyl(new(-.20f,3.01f,0),.59f,.10f,Rust);
        m.Cyl(new(-.32f,3.44f,0),.11f,.91f,Ink);
        m.Rod(new(-.32f,3.78f,0),new(-.89f,3.78f,0),.13f,Ink);
        m.Rod(new(-.91f,3.78f,0),new(-1.04f,3.78f,0),.18f,Rust);
        m.Box(new(1.36f,1.83f,0),new(.44f,1.89f,.17f),Rust,Z(10));
        m.Rod(new(1.48f,1.88f,0),new(1.98f,1.88f,0),.12f,Ink);
        for(int i=0;i<3;i++){
            var p=new Vector3(1.9f,1.88f,0);
            Oval(m,p,p+Quaternion.Euler(i*120+15,0,0)*Vector3.up*.69f,.13f,.29f,Gold);
        }
        for(int s=-1;s<=1;s+=2)for(int i=-1;i<=1;i++){
            var p=new Vector3(i*.79f-.15f,1.90f,(.91f-.12f*Abs(i))*s);
            m.Rod(p,p+Vector3.back*.23f*s,.29f,Ink,16);
            m.Rod(p,p+Vector3.forward*.03f*s,.232f,Milk,16);
            m.Rod(p,p+Vector3.forward*.05f*s,.19f,0x2798b6,16);
            m.Ball(p+new Vector3(-.06f,.07f,.05f*s),new(.084f,.084f,.049f),Milk,default,8);
        }
        for(int k=0;k<5;k++)
            m.Ball(new(1.3f+.28f*Cos(k*3.6f),3.03f+k*.30f,0),Vector3.one*(.19f+.09f*Cos(k*2)),0x77c8d6,default,8);
    }

    static void Nautilus(HallMesh m)
    {
        m.Cyl(new(0,.8f,0),.10f,1.6f,Gold);
        Vector3 center=new(-.44f,2.41f,0);
        m.Ball(center,new(2.99f,3.01f,1.67f),0xffddb0,default,20);
        for(int s=-1;s<=1;s+=2){
            Vector3 Spiral(float t){
                float a=t*12.566f-1.11f, r=.043f+1.42f*t;
                return center+new Vector3(r*Cos(a),r*Sin(a),s*.858f*Sqrt(1-r*r/2.25f));
            }
            for(int i=0;i<92;i++)m.Rod(Spiral(i/92f),Spiral((i+1)/92f),.037f,Rust,5);
            for(int k=0;k<16;k++){
                float a=k*PI/8;
                Vector3 P(float angle,float t)=>center+new Vector3(1.507f*Cos(angle)*Sin(t),1.517f*Sin(angle)*Sin(t),s*.854f*Cos(t));
                for(int j=0;j<6;j++){
                    float u=.66f+j*.155f,v=u+.155f,b=a+.029f*j;
                    m.Quad(P(b,u),P(b+.029f,v),P(b+.059f+j*.022f,v),P(b+.03f+j*.022f,u),0xcb5f33);
                }
            }
        }
        m.Ball(new(.85f,1.47f,0),new(1.51f,1.27f,1.46f),0xdf7850);
        m.Ball(new(1.02f,1.95f,0),new(1.46f,.60f,1.34f),Milk,Z(-12));
        for(int s=-1;s<=1;s+=2){
            Eye(m,new(1.13f,1.55f,s*.67f),s,.155f);
            for(int i=0;i<5;i++){
                var p=new Vector3(1.16f,1.29f,i*.13f*s);
                for(int j=1;j<=7;j++){
                    var q=new Vector3(1.16f+.90f*Sin(j*.336f)-i*.117f,1.29f-j*.15f+i*.032f,s*(.12f*i+j*.061f));
                    Stem(m,p,q,.096f-j*.009f,.088f-j*.009f,i%2==0?0xf79770:0xc05442,6);p=q;
                }
            }
        }
    }

    static void Squid(HallMesh m)
    {
        m.Cyl(new(0,.86f,0),.096f,1.72f,Gold);
        m.Ball(new(0,2.94f,0),new(1.26f,2.49f,1.22f),0xe65c48);
        m.Frustum(new(0,3.84f,0),.516f,.021f,1.19f,0xe65c48);
        m.Ball(new(0,1.94f,0),new(1.47f,1.11f,1.36f),0xfc8961);
        for(int s=-1;s<=1;s+=2){
            Oval(m,new(0,4.28f,.16f),new(s*1.14f,2.88f,.22f),.65f,.27f,Rust);
            m.Ball(new(.47f*s,2,-.42f),new(.54f,.54f,.54f),Milk);
            Eye(m,new(.47f*s,2,-.655f),-1,.155f);
        }
        for(int i=0;i<10;i++){
            var d=Rad(i*PI*.2f);
            var p=d*.34f+Vector3.up*1.81f;
            for(int j=1;j<=12;j++){
                float t=j/12f;
                var q=Rad(i*PI*.2f+t*t*.91f)*(.34f+1.65f*t)+Vector3.up*(1.81f-1.49f*Sin(t*2.51f)+.18f*Cos(4*i+t*7));
                Stem(m,p,q,.191f-.145f*t,.178f-.145f*t,i%2==0?0xe65c48:0xf98862,7);
                if(j%2==0)m.Ball(q-Vector3.up*(.165f-.14f*t),Vector3.one*(.156f-.089f*t),Milk,default,7);
                p=q;
            }
        }
    }

    static void Forest(HallMesh m)
    {
        m.Frustum(new(0,1.21f,0),.59f,.32f,2.42f,Wood,10);
        m.Frustum(new(0,.30f,0),.89f,.49f,.60f,Wood,10);
        for(int k=0;k<13;k++){
            var d=Rad(k*2.40f);
            Stem(m,d*.35f+Vector3.up*.54f,d*1.62f+Vector3.up*.065f,.25f,.061f,k%2==0?Wood:0x864834);
            var a=Vector3.up*(1.16f+.09f*k);
            var b=a+d*.80f+Vector3.up*.38f;
            var c=b+d*(.53f-.03f*k)+Vector3.up*.63f;
            Stem(m,a,b,.23f,.16f,Wood);
            Stem(m,b,c,.17f,.075f,Wood);
            m.Ball(c,new(1.68f,1.21f,1.68f),k%3==0?0x1d7661:k%3==1?0x4e9d5f:0x9fbb49,default,9);
            m.Ball(c+Vector3.up*.33f,new(1.36f,.74f,1.42f),k%2==0?0x93be56:0x6eaa52,default,8);
            m.Ball(d*1.24f+Vector3.up*.13f,new(.73f,.38f,.74f),0x5c954d,default,8);
        }
        m.Ball(new(0,3.78f,0),new(2.59f,1.51f,2.5f),0x99c855,default,10);
    }

    static void Meadow(HallMesh m)
    {
        for(int k=0;k<7;k++){
            float h=k==0?3.55f:2.23f+.69f*Cos(3.6f*k);
            var d=Rad(k*PI/3f);
            var p=(k==0?Vector3.zero:d*1.31f)+Vector3.up*h;
            Stem(m,d*.47f,p,.083f,.056f,0x3c8251);
            Oval(m,d*.27f,d*1.90f+Vector3.up*1.65f,.55f,.37f,0x7ca644);
            var facing=Quaternion.FromToRotation(Vector3.forward,
                k==0?new(.13f,-.14f,1): -d-Vector3.up*.49f);
            int tint=k%3==0?0xf87276:k%3==1?0xffcd43:Milk;
            for(int j=0;j<10;j++){
                var rot=facing*Z(36*j);
                m.Ball(p+rot*Vector3.up*.44f,new(.35f,.78f,.20f),tint,rot,8);
            }
            m.Ball(p,new(.65f,.65f,.47f),k%3==1?0xa65831:Gold,facing,10);
            for(int j=0;j<9;j++)
                m.Ball(p+facing*(Z(j*40)*Vector3.up*.21f+Vector3.back*.173f),Vector3.one*.093f,Milk,default,7);
        }
    }

    static void Mushrooms(HallMesh m)
    {
        for(int k=0;k<7;k++){
            float scale=k==0?1f:.28f+.13f*Cos(3.58f*k);
            var foot=k==0?new Vector3(0,0,.26f):Rad(k*PI/3)*1.44f;
            Vector3 P(float h)=>foot+Vector3.up*(scale*h);
            m.Frustum(P(1.44f),.51f*scale,.27f*scale,2.88f*scale,Milk);
            m.Frustum(P(2.24f),.59f*scale,.27f*scale,.52f*scale,0xfddcad);
            m.Frustum(P(2.81f),.89f*scale,1.74f*scale,.32f*scale,0xf7c585);
            int tint=k%2==0?0xe54935:0xe58f27;
            m.Frustum(P(3.35f),1.79f*scale,1.17f*scale,.78f*scale,tint);
            m.Frustum(P(3.96f),1.17f*scale,.58f*scale,.44f*scale,tint);
            m.Frustum(P(4.22f),.58f*scale,.32f*scale,.08f*scale,tint);
            for(int i=0;i<14;i++){
                var d=Rad(i*2.4f); float r=i%2==0?1.47f:.84f;
                m.Ball(P(i%2==0?3.34f:3.98f)+d*r*scale,Vector3.one*(scale*.38f),Milk,default,7);
            }
        }
    }

    static void Butterfly(HallMesh m)
    {
        m.Cyl(new(0,.89f,.09f),.062f,1.78f,Gold);
        m.Ball(new(0,2.29f,0),new(.35f,1.94f,.35f),Ink);
        m.Ball(new(0,3.14f,0),new(.43f,.44f,.43f),Ink);
        Vector2[] edge={new(.13f,3),new(.91f,3.68f),new(1.73f,4.05f),new(2.07f,3.92f),
            new(2.12f,3.51f),new(1.92f,2.86f),new(1.47f,2.40f),new(1.75f,2.05f),
            new(1.66f,1.49f),new(1.18f,1.12f),new(1.11f,.49f),new(.84f,1.05f),new(.52f,1.09f),new(.1f,1.93f)};
        for(int s=-1;s<=1;s+=2){
            var root=new Vector3(.07f*s,2.50f,0);
            m.Rod(new(.08f*s,3.22f,0),new(.46f*s,3.97f,0),.026f,Ink);
            m.Ball(new(.46f*s,3.97f,0),Vector3.one*.13f,Gold);
            for(int i=1;i<edge.Length;i++){
                Vector3 P(Vector2 e)=>new(e.x*s,e.y,-.17f*e.x);
                var a=P(edge[i-1]);var b=P(edge[i]);
                m.Tri(root,a,b,Ink);
                Vector3 q=(a+b)*.5f;
                for(int t=-1;t<=1;t+=2){
                    var d=Vector3.forward*.009f*t;
                    var u=Vector3.Lerp(root,q,.13f)+d;
                    var v=Vector3.Lerp(root,Vector3.Lerp(a,b,.10f),.82f)+d;
                    var w=Vector3.Lerp(root,Vector3.Lerp(b,a,.10f),.82f)+d;
                    m.Tri(u,v,w,i<7?0xffb334:0xe77529);
                }
                m.Ball(Vector3.Lerp(root,q,.92f),new(.103f,.107f,.06f),i<7?Milk:0x72d9d4,default,7);
            }
        }
    }

    static void Dinosaur(HallMesh m)
    {
        const int Green=0x42967c,Light=0xbcd570;
        m.Ball(new(.04f,1.48f,0),new(2.48f,1.68f,1.64f),Green,default,14);
        m.Ball(new(0,1.17f,0),new(2.08f,1.12f,1.59f),Light);
        for(int i=-1;i<=1;i+=2)for(int s=-1;s<=1;s+=2){
            float x=.62f*i;
            Stem(m,new(x,.09f,s*.49f),new(x,1.59f,s*.49f),.24f,.36f,Green);
            m.Ball(new(x-.056f,.16f,s*.49f),new(.61f,.38f,.51f),Green);
            for(int j=-1;j<=1;j++)m.Ball(new(x-.28f,.093f,s*.49f+.13f*j),new(.21f,.18f,.14f),Milk,default,8);
        }
        Stem(m,new(-.69f,1.66f,0),new(-1.25f,3.78f,0),.50f,.23f,Green,14);
        Stem(m,new(-.95f,1.63f,-.01f),new(-1.38f,3.73f,0),.31f,.14f,Light);
        m.Ball(new(-1.43f,3.88f,0),new(1.25f,.84f,.86f),Green);
        m.Ball(new(-1.67f,3.72f,0),new(.98f,.49f,.76f),Light);
        for(int s=-1;s<=1;s+=2)Eye(m,new(-1.50f,3.98f,s*.406f),s,.094f);
        Stem(m,new(.73f,1.55f,0),new(1.76f,1.18f,0),.51f,.19f,Green);
        Stem(m,new(1.67f,1.18f,0),new(2.14f,1.6f,.13f),.19f,.04f,Green);
        for(int j=0;j<6;j++)
            m.Frustum(new(-.56f+j*.29f,2.32f-.04f*(j-2)*(j-2),0),.19f,.029f,.42f,Gold,7);
    }

    static void Fossil(HallMesh m)
    {
        // A suspended theropod skeleton with open jaw, ribs and jointed hind limbs.
        const int Bone=0xffde98;
        Vector3 hip=new(.44f,1.93f,0);
        m.Cyl(new(.44f,.97f,0),.046f,1.94f,Ink);
        for(int s=-1;s<=1;s+=2){
            var knee=new Vector3(-.14f+s*.20f,1.21f,.41f*s);
            var ankle=new Vector3(.43f+s*.34f,.61f,.41f*s);
            var toe=new Vector3(s*.31f,.126f,.41f*s);
            m.Rod(hip,knee,.149f,Bone);
            m.Rod(knee,ankle,.10f,Bone);
            m.Rod(ankle,toe,.08f,Bone);
            foreach(var p in new[]{knee,ankle,toe})m.Ball(p,Vector3.one*.29f,Bone,default,8);
            for(int i=-1;i<=1;i++)Stem(m,toe,toe+new Vector3(-.54f,-.063f,.18f*i),.085f,.025f,Milk);
            m.Rod(new(-.57f,2.43f,0),new(-.62f,1.98f,.41f*s),.058f,Bone);
            m.Rod(new(-.62f,1.98f,.41f*s),new(-1.07f,2.08f,.41f*s),.047f,Bone);
        }
        Vector3 Spine(float t)=>new(2.10f-3.26f*t,1.34f+.44f*t+1.39f*t*t,.14f*Sin(t*6));
        for(int i=0;i<20;i++){
            float t=i/20f;
            var a=Spine(t);var b=Spine(t+.05f);
            m.Rod(a,b,.064f+.071f*t,Bone);
            m.Ball(a,Vector3.one*(.18f+.14f*t),Milk,default,7);
            if(i<10||i>16)continue;
            for(int s=-1;s<=1;s+=2){
                var p=a+new Vector3(-.10f,-.31f,s*.49f);
                m.Rod(a,p,.054f,Bone);m.Rod(p,a+new Vector3(-.11f,-.72f,s*.24f),.048f,Bone);
            }
        }
        m.Ball(new(-1.34f,3.48f,0),new(.89f,1.03f,.78f),Bone,Z(-21));
        m.Box(new(-1.71f,3.63f,0),new(.81f,.37f,.61f),Bone,Z(-6));
        m.Box(new(-1.57f,3.02f,0),new(1.08f,.16f,.48f),Bone,Z(17));
        for(int s=-1;s<=1;s+=2){
            m.Ball(new(-1.27f,3.61f,s*.37f),new(.34f,.37f,.094f),Wood);
            for(int j=0;j<6;j++){
                m.Frustum(new(-2.03f+.114f*j,3.42f-.015f*j,s*.24f),.005f,.059f,.21f,Milk,6);
                m.Frustum(new(-2.03f+.114f*j,3.05f+.033f*j,s*.18f),.05f,.004f,.15f,Milk,6);
            }
        }
    }
}
