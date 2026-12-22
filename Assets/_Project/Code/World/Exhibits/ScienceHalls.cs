using UnityEngine;

// Static models in metres around the origin of each exhibition stand.
// These models are scenery only; none participate in the restoration puzzle.
public static class ScienceHalls
{
    public static readonly string[] Names = {
        "우주발사체", "태양계", "달 착륙선", "천체망원경", "인공위성", "우주비행사",
        "증기기관차", "경주차", "기계시계", "복엽기", "양철로봇", "축음기"
    };

    const int Ink=0x19263c, Steel=0x485d78, Blue=0x2168ac, Sky=0x7cdfea,
              Pearl=0xfcf2d8, Silver=0xb1c6cf, Cream=0xffdd97,
              Brass=0xf5b541, Bronze=0xa65f2c, Copper=0xd68441,
              Coral=0xec4638, Orange=0xff7832, Teal=0x128582,
              Wood=0x663541, Walnut=0x3c2230;
    static readonly Vector3 Y=Vector3.up, X=Vector3.right, F=Vector3.back;
    static readonly Quaternion Face=Quaternion.Euler(-90,0,0);
    static readonly int[] Both={-1,1};
    const float Tau=Mathf.PI*2;

    public static void Build(HallMesh m,int theme,int index)
    {
        switch((theme-4)*6+index){
            case 0: Launch(m);break;
            case 1: Orrery(m);break;
            case 2: Lander(m);break;
            case 3: Telescope(m);break;
            case 4: Orbiter(m);break;
            case 5: Suit(m);break;
            case 6: Locomotive(m);break;
            case 7: Roadster(m);break;
            case 8: Clock(m);break;
            case 9: Biplane(m);break;
            case 10: Robot(m);break;
            case 11: Gramophone(m);break;
        }
    }

    static Vector3 Radial(float a)=>new(Mathf.Sin(a),0,-Mathf.Cos(a));
    static void Rim(HallMesh m, Vector3 p, Quaternion q,float r,float width,int color,int n=36)
    {
        Vector3 a=p+q*(F*r);
        for(int j=1;j<=n;j++){
            Vector3 b=p+q*(Radial(Tau*j/n)*r);
            m.Rod(a,b,width,color,6);
            a=b;
        }
    }
    static void Disk(HallMesh m,Vector3 p,Vector3 axis,float r,float length,int color,int sides=16)
    {
        m.Cyl(p,r,length,color,sides,Quaternion.FromToRotation(Y,axis));
    }

    static void Launch(HallMesh m)
    {
        m.Cyl(.09f*Y,1.58f,.18f,Steel,12);
        m.Cyl(.205f*Y,1.46f,.07f,Brass,12);
        m.Cyl(.27f*Y,1.34f,.08f,Ink,12);
        m.Frustum(.49f*Y,.53f,.25f,.39f,Steel);
        m.Cyl(.4f*Y,.51f,.08f,Silver);
        m.Frustum(.88f*Y,.37f,.62f,.51f,Blue);
        m.Cyl(2.23f*Y,.62f,2.21f,Pearl,24);
        m.Cyl(1.2f*Y,.635f,.2f,Coral,24);
        m.Cyl(1.49f*Y,.627f,.07f,Orange,24);
        m.Cyl(3.29f*Y,.63f,.18f,Blue,24);
        m.Frustum(3.66f*Y,.62f,.46f,.58f,Pearl,24);
        m.Frustum(4.27f*Y,.46f,.026f,.65f,Coral,24);
        for(int i=0;i<5;i++){
            var v=Radial(Tau*i/5);
            var p=2.7f*Y+.6f*v;
            Disk(m,p,v,.254f,.085f,Brass);
            Disk(m,p+.05f*v,v,.198f,.066f,Ink);
            Disk(m,p+.09f*v,v,.146f,.01f,Blue);
            m.Ball(p+.1f*v+.075f*Y,.07f*Vector3.one,Sky,default,6);
        }
        foreach(int s in Both){
            var x=X*s;
            var p=.94f*x;
            m.Frustum(p+.49f*Y,.31f,.19f,.38f,Steel);
            m.Cyl(p+1.42f*Y,.324f,1.57f,Pearl);
            m.Cyl(p+.77f*Y,.33f,.21f,Coral);
            m.Cyl(p+2.14f*Y,.333f,.14f,Blue);
            m.Frustum(p+2.49f*Y,.324f,.017f,.56f,Orange);
            for(int i=0;i<2;i++)m.Box(.617f*x+Y*(.97f+i*.87f),new(.23f,.13f,.3f),Steel);
            var a=p+.26f*x+Y*1.77f;var b=p+.83f*x+Y*.56f;var c=p+.26f*x+Y*.8f;
            var d=.081f*F;
            m.Tri(a+d,b+d,c+d,Coral);m.Tri(a-d,c-d,b-d,Coral);
            m.Quad(a+d,a-d,b-d,b+d,Orange);m.Quad(b+d,b-d,c-d,c+d,Blue);
            for(int i=0;i<3;i++)m.Box(new(s*.17f,1.77f+i*.15f,-.612f),new(.125f,.057f,.055f),Blue);
        }
    }

    static void Orrery(HallMesh m)
    {
        m.Frustum(.15f*Y,1.25f,.85f,.3f,Ink,24);
        m.Cyl(.32f*Y,.88f,.09f,Brass,24);
        m.Frustum(.68f*Y,.63f,.15f,.66f,Steel);
        m.Cyl(1.41f*Y,.128f,1.14f,Brass);
        Vector3 p=2.34f*Y;
        m.Ball(p,1.26f*Vector3.one,0xff9a20,default,24);
        for(int i=0;i<12;i++){
            float a=Tau*i/12;
            var d=new Vector3(Mathf.Cos(a),Mathf.Sin(a),0);
            m.Frustum(p+d*.681f,.103f,.008f,.18f,Brass,6,Quaternion.FromToRotation(Y,d));
        }
        int[] colors={Silver,0xf6b85b,0x3793e8,Coral,0xe89051,Cream,0x73ded1,0x3f69d3};
        float[] radii={.091f,.145f,.166f,.128f,.301f,.242f,.183f,.17f};
        float[] angles={-.45f,1.67f,3.28f,4.65f,1.2f,4.23f,5.15f,2.43f};
        for(int i=0;i<8;i++){
            float r=.88f+.161f*i;
            Quaternion q=Quaternion.Euler(37+i*5,0,(i%2==0?1:-1)*(17+i*3));
            var d=q*Radial(angles[i]);
            var center=p+d*r;
            Rim(m,p,q,r,.013f,i%2==0?Brass:Copper,32);
            m.Rod(p,center,.017f,Brass);
            m.Ball(center,Vector3.one*(2*radii[i]),colors[i]);
            if(i==5||i==4){
                var tilt=Quaternion.Euler(24,0,16);
                Rim(m,center,tilt,i==5?.385f:.297f,.032f,i==5?Brass:Cream,24);
            }
            if(i==2){
                m.Rod(center,center+.26f*X,.01f,Silver);
                m.Ball(center+.26f*X,.112f*Vector3.one,Pearl,default,8);
            }
        }
    }

    static void Lander(HallMesh m)
    {
        m.Frustum(.71f*Y,.41f,.21f,.67f,Steel,12);
        m.Frustum(1.17f*Y,.84f,1.05f,.35f,Copper,8);
        m.Cyl(1.55f*Y,1.05f,.48f,Brass,8);
        m.Cyl(1.84f*Y,1.08f,.113f,Ink,8);
        m.Frustum(2.05f*Y,.93f,.72f,.34f,Silver,8);
        m.Cyl(2.53f*Y,.81f,.68f,Pearl,8);
        m.Frustum(3.04f*Y,.82f,.56f,.35f,Silver,8);
        m.Cyl(3.25f*Y,.54f,.11f,Pearl,8);
        for(int i=0;i<4;i++){
            Vector3 d=Radial((i+.5f)*Tau/4),side=Vector3.Cross(d,Y);
            var foot=d*1.75f+Y*.11f;
            m.Frustum(foot,.299f,.19f,.22f,Brass,10);
            m.Rod(foot,d*.93f+Y*1.72f,.077f,Silver);
            m.Rod(foot,foot-.26f*d+.51f*Y,.097f,Ink);
            foreach(int s in Both)m.Rod(foot,d*.72f+s*.54f*side+Y*1.1f,.039f,Brass);
        }
        foreach(int s in Both){
            var p=.34f*s*X+.751f*F+Y*2.61f;
            var q=Quaternion.Euler(0,-s*22,0);
            m.Box(p,new(.55f,.393f,.13f),Ink,q);
            m.Box(p+q*(.07f*F),new(.412f,.272f,.02f),Blue,q);
            m.Ball(.86f*s*X+2.39f*Y,new(.53f,.72f,.54f),Silver);
            m.Rod(new(.29f*s,.13f,-1.68f),new(.29f*s,1.88f,-1.03f),.035f,Silver);
        }
        for(int j=0;j<9;j++)m.Box(new(0,.13f+j*.208f,-1.68f+j*.077f),new(.59f,.05f,.07f),Steel);
        m.Rod(3.22f*Y,3.94f*Y,.041f,Steel);
        var dir=new Vector3(.8f,.4f,-.42f).normalized;
        var top=3.84f*Y;
        m.Frustum(top,.117f,.54f,.28f,Pearl,16,Quaternion.FromToRotation(Y,dir));
        m.Rod(top,top+.468f*dir,.033f,Ink);
        m.Ball(top+.468f*dir,.128f*Vector3.one,Coral);
    }

    static void Telescope(HallMesh m)
    {
        for(int j=0;j<3;j++){
            Vector3 v=Radial(Tau*j/3);
            m.Cyl(v*1.53f+.05f*Y,.19f,.10f,Ink);
            m.Rod(v*1.53f,2.03f*Y,.101f,Wood);
            m.Rod(v*1.24f+.38f*Y,v*.51f+1.36f*Y,.129f,Copper);
            m.Rod(v*.99f+.69f*Y,Y*.69f,.045f,Steel);
        }
        m.Cyl(.69f*Y,.35f,.11f,Brass);
        m.Cyl(1.94f*Y,.43f,.19f,Brass);
        m.Cyl(2.13f*Y,.28f,.26f,Ink);
        var p=2.61f*Y;
        var d=new Vector3(.71f,.56f,-.425f).normalized;
        var across=Vector3.Cross(Y,d).normalized;
        var up=Vector3.Cross(d,across);
        foreach(int s in Both){
            m.Rod(2.18f*Y+.1f*s*across,p+.47f*s*across,.123f,Brass);
            Disk(m,p+.47f*s*across,across,.24f,.2f,Steel);
            Disk(m,p+.59f*s*across,across,.128f,.073f,Brass);
        }
        Disk(m,p-.98f*d,d,.27f,.85f,Copper);
        Disk(m,p-1.57f*d,d,.14f,.45f,Ink);
        Disk(m,p-1.81f*d,d,.187f,.138f,Brass);
        Disk(m,p+.45f*d,d,.389f,2.08f,Blue,24);
        for(int i=0;i<4;i++)Disk(m,p+(-.55f+i*.65f)*d,d,.419f,.087f,Brass,24);
        Disk(m,p+1.56f*d,d,.51f,.43f,Brass,24);
        Disk(m,p+1.785f*d,d,.443f,.04f,Ink,24);
        Disk(m,p+1.81f*d,d,.352f,.03f,Teal,24);
        m.Ball(p+1.835f*d+.16f*up,.119f*Vector3.one,Sky);
        for(int s=0;s<2;s++)m.Rod(p+d*s*.43f,p+d*s*.43f+up*.6f,.055f,Copper);
        Disk(m,p+.2f*d+up*.61f,d,.094f,1.12f,Pearl);
    }

    static void Orbiter(HallMesh m)
    {
        m.Cyl(.095f*Y,1.05f,.19f,Steel);
        m.Frustum(.27f*Y,.89f,.12f,.18f,Brass);
        m.Cyl(1.11f*Y,.09f,1.58f,Steel);
        var q=Quaternion.Euler(-12,8,19);
        Vector3 p=2.27f*Y;
        Vector3 V(float x,float y,float z=0)=>p+q*new Vector3(x,y,z);
        m.Cyl(p,.57f,1.36f,Brass,8,q);
        foreach(int s in Both){
            m.Cyl(V(0,s*.61f),.584f,.13f,Silver,8,q);
            m.Box(V(.75f*s,0),new(.59f,.17f,.21f),Steel,q);
            m.Box(V(1.47f*s,0),new(1.14f,1.6f,.1f),Silver,q);
            for(int i=0;i<3;i++)for(int j=0;j<5;j++){
                var a=V(s*(1.119f+i*.349f),(j-2)*.302f);
                m.Box(a,new(.327f,.273f,.131f),(i+j)%2==0?Blue:0x253879,q);
                m.Box(a+q*(F*.069f),new(.317f,.018f,.01f),Sky,q);
            }
        }
        Disk(m,V(0,0,-.54f),q*F,.32f,.21f,Ink);
        Disk(m,V(0,0,-.661f),q*F,.232f,.04f,Blue);
        m.Rod(V(0,.65f),V(0,1.22f),.046f,Silver);
        m.Frustum(V(0,1.22f),.148f,.609f,.305f,Pearl,16,q);
        m.Rod(V(0,1.37f),V(0,1.8f),.034f,Ink);
        m.Ball(V(0,1.81f),.155f*Vector3.one,Coral);
        m.Frustum(V(0,-.85f),.28f,.145f,.36f,Steel,12,q);
    }

    static void Suit(HallMesh m)
    {
        m.Box(new(0,2.18f,.52f),new(1.64f,1.63f,.67f),Silver);
        m.Box(new(0,2.03f,0),new(1.62f,1.21f,1.05f),Pearl);
        m.Box(Y*1.54f,new(1.67f,.213f,1.07f),Blue);
        m.Box(new(0,2.15f,-.61f),new(1.04f,.669f,.26f),Steel);
        m.Box(new(-.183f,2.15f,-.75f),new(.467f,.416f,.03f),Sky);
        for(int i=0;i<3;i++)Disk(m,new(.25f,1.99f+i*.17f,-.76f),F,.056f,.048f,i==0?Coral:Brass);
        m.Cyl(2.72f*Y,.767f,.272f,Orange);
        m.Ball(Y*3.49f,new(2.06f,1.89f,1.87f),Pearl,default,20);
        m.Ball(new(0,3.43f,-.545f),new(1.803f,1.466f,1.053f),Brass,default,20);
        m.Ball(new(0,3.43f,-.628f),new(1.61f,1.292f,.981f),Ink,default,20);
        m.Ball(new(-.328f,3.694f,-1.038f),new(.411f,.127f,.066f),Sky,Quaternion.Euler(0,16,25));
        m.Ball(new(-.526f,3.518f,-.983f),.105f*Vector3.one,Pearl);
        foreach(int s in Both){
            Vector3 leg=.447f*s*X;
            m.Cyl(leg+.92f*Y,.386f,1.31f,Pearl,12);
            m.Cyl(leg+.84f*Y,.403f,.19f,Silver,12);
            m.Cyl(leg+.57f*Y,.404f,.107f,Orange,12);
            m.Box(leg+.29f*Y+.106f*F,new(.775f,.41f,.937f),Pearl);
            m.Box(leg+.085f*Y+.106f*F,new(.78f,.17f,.95f),Steel);
            Disk(m,new(s*.955f,3.5f,0),X,.328f,.21f,Silver);
            var shoulder=new Vector3(.806f*s,2.39f,0);
            var elbow=s<0?new Vector3(-1.21f,1.85f,-.24f):new Vector3(1.478f,2.66f,-.19f);
            var palm=s<0?new Vector3(-1.16f,1.29f,-.54f):new Vector3(1.58f,3.48f,-.38f);
            m.Ball(shoulder,.66f*Vector3.one,Pearl);
            m.Rod(shoulder,elbow,.301f,Pearl,12);
            m.Ball(elbow,.609f*Vector3.one,Silver);
            m.Rod(elbow,palm,.269f,Pearl,12);
            m.Rod(Vector3.Lerp(elbow,palm,.47f),Vector3.Lerp(elbow,palm,.65f),.285f,Orange);
            m.Ball(palm,new(.546f,.625f,.436f),Pearl);
            m.Ball(palm-.21f*s*X+.15f*F,.28f*Vector3.one,Pearl);
        }
    }

    static void Wheels(HallMesh m,int count,float x,float spacing,float radius,int rim)
    {
        foreach(int s in Both){
            for(int j=0;j<count;j++){
                Vector3 p=new(s*x,radius,(j-(count-1)*.5f)*spacing);
                Disk(m,p,X,radius,.258f,Ink,24);
                p+=s*X*.133f;
                Disk(m,p,X,.81f*radius,.035f,rim,24);
                Disk(m,p+s*X*.02f,X,.675f*radius,.032f,Steel);
                for(int k=0;k<6;k++){
                    m.Box(p+s*X*.047f,new(.048f,radius*1.375f,.037f),Silver,Quaternion.Euler(30*k,0,0));
                }
                Disk(m,p+s*X*.077f,X,.265f*radius,.092f,Brass);
            }
        }
    }
    static void Locomotive(HallMesh m)
    {
        Wheels(m,3,.908f,1.061f,.472f,Coral);
        m.Box(Y*.718f,new(1.69f,.438f,3.57f),Steel);
        m.Box(Y*.96f,new(1.9f,.13f,3.57f),Coral);
        var p=new Vector3(0,1.708f,-.521f);
        Disk(m,p,F,.684f,2.437f,Teal,24);
        for(int i=0;i<4;i++)Disk(m,p+F*(i*.709f-1),F,.718f,.082f,Brass,24);
        Disk(m,p+F*1.233f,F,.659f,.17f,Ink);
        Disk(m,p+F*1.338f,F,.506f,.068f,Steel);
        Disk(m,p+F*1.389f,F,.159f,.116f,Brass);
        m.Box(new(0,1.53f,1.141f),new(1.735f,1.02f,1.21f),Coral);
        m.Box(new(0,3.091f,1.125f),new(2.011f,.235f,1.61f),Ink);
        m.Box(new(0,2.951f,1.125f),new(1.91f,.078f,1.58f),Brass);
        foreach(int s in Both){
            foreach(int d in Both)m.Box(new(.78f*s,2.44f,1.14f+.50f*d),new(.15f,1.07f,.17f),Coral);
            m.Box(new(s*1.155f,.44f,0),new(.087f,.118f,2.26f),Silver);
            m.Box(new(s*.723f,.69f,-1.89f),new(.277f,.27f,.231f),Ink);
        }
        m.Cyl(new(0,2.49f,-.077f),.301f,.457f,Brass);
        m.Cyl(new(0,2.53f,-1.064f),.217f,.613f,Ink);
        m.Frustum(new(0,3.01f,-1.064f),.217f,.412f,.407f,Steel);
        m.Cyl(new(0,3.26f,-1.064f),.444f,.121f,Brass);
        Disk(m,new(0,2.412f,-1.59f),F,.199f,.287f,Brass);
        Disk(m,new(0,2.412f,-1.75f),F,.151f,.054f,Pearl);
    }

    static void Roadster(HallMesh m)
    {
        Wheels(m,2,1.038f,2.39f,.487f,Brass);
        m.Box(.539f*Y,new(1.38f,.335f,3.61f),Coral);
        m.Box(new(0,.884f,-.865f),new(1.282f,.637f,1.952f),Coral);
        m.Box(new(0,1.213f,-.865f),new(.251f,.029f,1.93f),Pearl);
        m.Box(new(0,.866f,-1.86f),new(.976f,.639f,.067f),Brass);
        m.Box(new(0,.866f,-1.91f),new(.862f,.514f,.049f),Ink);
        for(int j=-4;j<=4;j++)m.Box(new(.084f*j,.866f,-1.94f),new(.025f,.482f,.03f),Silver);
        m.Box(new(0,.871f,1.294f),new(1.301f,.566f,1.16f),Coral);
        m.Box(new(0,1.172f,1.294f),new(.251f,.042f,1.16f),Pearl);
        m.Box(new(0,1.142f,.794f),new(.9f,.862f,.253f),Wood,Quaternion.Euler(11,0,0));
        m.Box(new(0,1.39f,.055f),new(1.18f,.396f,.04f),Sky,Quaternion.Euler(20,0,0));
        foreach(int s in Both){
            m.Box(new(.564f*s,1.39f,.055f),new(.068f,.416f,.068f),Brass,Quaternion.Euler(20,0,0));
            m.Box(new(.59f*s,.841f,.46f),new(.159f,.399f,.827f),Coral);
            var p=new Vector3(s*.807f,.909f,-1.716f);
            Disk(m,p,F,.199f,.275f,Brass);
            Disk(m,p+.142f*F,F,.159f,.03f,Pearl);
            for(int i=0;i<7;i++)m.Box(new(.654f*s,.896f,-.963f+i*.111f),new(.05f,.315f,.034f),Ink,Quaternion.Euler(17,0,0));
            for(int i=0;i<2;i++)Disk(m,new(s*.751f,.468f+.149f*i,.28f),F,.064f,1.57f,Silver);
        }
        m.Rod(new(0,1.02f,0),new(0,1.262f,.359f),.065f,Steel);
        Rim(m,new(0,1.262f,.359f),Quaternion.Euler(54,0,0),.254f,.035f,Ink,16);
    }

    static void Clock(HallMesh m)
    {
        m.Box(.16f*Y,new(2.46f,.32f,1.16f),Walnut);
        m.Box(.363f*Y,new(2.233f,.104f,1.049f),Brass);
        m.Box(new(0,1.406f,.297f),new(1.83f,2.016f,.245f),Wood);
        foreach(int s in Both){
            m.Cyl(new(s*.819f,1.385f,0),.133f,1.992f,Copper);
            m.Cyl(new(s*.819f,.513f,0),.182f,.166f,Brass);
            m.Cyl(new(s*.819f,2.29f,0),.182f,.166f,Brass);
        }
        m.Rod(new(0,2.298f,-.445f),new(.241f,1.027f,-.445f),.053f,Brass);
        Disk(m,new(.241f,1.027f,-.445f),F,.369f,.126f,Brass);
        Disk(m,new(.241f,1.027f,-.523f),F,.262f,.066f,Copper);
        for(int j=0;j<2;j++){
            float radius=j==0?.445f:.282f;
            Vector3 c=new(j==0?-.205f:.432f,j==0?1.813f:1.376f,-.124f);
            Disk(m,c,F,radius,.186f,Brass);
            Disk(m,c+.097f*F,F,radius*.704f,.05f,Wood);
            for(int k=0;k<12;k++){
                var q=Quaternion.Euler(0,0,30*k);
                m.Box(c+q*Y*radius,new(.113f,.127f,.132f),Brass,q);
            }
            Disk(m,c+.139f*F,F,.113f,.097f,Copper);
        }
        Vector3 p=Y*3.247f;
        Disk(m,p,F,1.305f,.953f,Walnut,36);
        Disk(m,p+F*.472f,F,1.201f,.17f,Brass,36);
        Disk(m,p+F*.567f,F,1.098f,.041f,Pearl,36);
        for(int j=0;j<60;j++){
            var q=Quaternion.Euler(0,0,j*6);
            m.Box(p+.609f*F+q*(.959f*Y),new(j%5==0?.089f:.027f,j%5==0?.202f:.064f,.037f),Wood,q);
        }
        foreach(int s in Both){
            var q=Quaternion.Euler(0,0,s*58);
            float l=s<0?.874f:.586f;
            m.Box(p+.654f*F+q*(l*.5f*Y),new(.09f,l,.076f),Ink,q);
        }
        Disk(m,p+.724f*F,F,.144f,.107f,Coral);
    }

    static void Biplane(HallMesh m)
    {
        Wheels(m,1,.549f,.5f,.316f,Brass);
        Vector3 p=1.333f*Y;
        m.Frustum(p,.147f,.513f,3.199f,Brass,16,Face);
        Disk(m,p+1.514f*F,F,.522f,.291f,Coral);
        Disk(m,p+1.724f*F,F,.194f,.222f,Steel);
        m.Box(p+1.817f*F,new(.136f,1.963f,.076f),Wood,Quaternion.Euler(0,0,23));
        m.Ball(p+1.895f*F,.302f*Vector3.one,Silver);
        for(int i=0;i<2;i++){
            float h=.991f+1.144f*i;
            m.Box(new(0,h,-.56f),new(3.724f,.13f,1.007f),Brass);
            foreach(int s in Both){
                m.Box(new(1.864f*s,h,-.56f),new(.245f,.136f,1.012f),Coral);
                m.Box(new(1.521f*s,h,-.56f),new(.142f,.136f,1.012f),Pearl);
            }
        }
        foreach(int s in Both){
            m.Rod(new(.55f*s,.32f,0),new(.14f*s,1.157f,-.609f),.05f,Steel);
            m.Rod(new(.55f*s,.32f,0),new(.14f*s,1.21f,.479f),.05f,Steel);
            foreach(int a in Both){
                m.Rod(new(1.48f*s,1,-.55f+a*.38f),new(1.48f*s,2.144f,-.55f+a*.38f),.045f,Wood);
                m.Rod(new(.37f*s,1,-.55f+a*.38f),new(.65f*s,2.144f,-.55f+a*.38f),.047f,Wood);
            }
            m.Rod(new(.37f*s,1,-.17f),new(1.48f*s,2.144f,-.17f),.017f,Steel);
        }
        m.Ball(new(0,1.58f,.239f),new(.474f,.54f,.69f),Sky);
        m.Box(new(0,1.38f,1.347f),new(1.472f,.079f,.594f),Coral);
        m.Ball(new(0,1.639f,1.456f),new(.125f,.987f,.671f),Coral);
    }

    static void Robot(HallMesh m)
    {
        m.Box(Y*1.836f,new(1.563f,1.411f,1.011f),Teal);
        m.Box(new(0,1.875f,-.543f),new(1.231f,.988f,.13f),Cream);
        m.Box(new(0,1.993f,-.616f),new(1.021f,.517f,.034f),Ink);
        for(int j=-3;j<=3;j++){
            float h=.125f+.098f*(j+3)%.317f;
            m.Box(new(.124f*j,1.80f+h*.5f,-.645f),new(.08f,h,.04f),j<2?Sky:Orange);
        }
        for(int j=-1;j<=1;j++)Disk(m,new(j*.306f,1.563f,-.623f),F,.092f,.12f,j==1?Coral:Brass);
        m.Cyl(2.666f*Y,.472f,.311f,Steel);
        m.Box(3.252f*Y,new(1.872f,1.037f,1.281f),Teal);
        m.Box(new(0,3.26f,-.667f),new(1.618f,.741f,.167f),Ink);
        m.Box(new(0,3.008f,-.754f),new(.49f,.072f,.061f),Silver);
        m.Cyl(Y*3.954f,.053f,.379f,Brass);
        m.Ball(Y*4.21f,.339f*Vector3.one,Coral);
        foreach(int s in Both){
            Vector3 foot=s*.453f*X;
            m.Box(foot+.173f*Y+.08f*F,new(.744f,.346f,1.016f),Blue);
            m.Cyl(foot+.753f*Y,.248f,.843f,Steel);
            for(int j=0;j<4;j++)m.Cyl(foot+Y*(.436f+j*.19f),.285f,.099f,Silver);
            Disk(m,new(s*1.002f,3.223f,0),X,.328f,.199f,Orange);
            Disk(m,new(s*.403f,3.321f,-.774f),F,.226f,.085f,Brass);
            Disk(m,new(s*.403f,3.321f,-.829f),F,.161f,.063f,Sky);
            m.Ball(new(s*.403f-.063f,3.392f,-.872f),.088f*Vector3.one,Pearl);
            Vector3 a=new(.889f*s,2.235f,0),b=new(1.379f*s,1.661f,0),c=new(s*1.443f,1.522f,-.602f);
            m.Ball(a,.599f*Vector3.one,Orange);
            m.Rod(a,b,.223f,Steel);
            m.Ball(b,.524f*Vector3.one,Silver);
            m.Rod(b,c,.216f,Steel);
            Disk(m,c,b-c,.267f,.146f,Blue);
            foreach(int d in Both){
                var knuckle=c+.229f*X*d+.196f*F;
                m.Rod(c,knuckle,.092f,Brass);
                m.Rod(knuckle,knuckle+.254f*F-.082f*d*X,.092f,Brass);
            }
        }
    }

    static void Gramophone(HallMesh m)
    {
        foreach(int s in Both) foreach(int d in Both)
            m.Cyl(new(s*.941f,.158f,d*.856f),.181f,.316f,Walnut,8);
        m.Box(.324f*Y,new(2.57f,.199f,2.35f),Walnut);
        m.Box(.79f*Y,new(2.32f,.816f,2.106f),Wood);
        m.Box(1.224f*Y,new(2.49f,.103f,2.26f),Brass);
        m.Box(1.339f*Y,new(2.6f,.144f,2.38f),Walnut);
        foreach(int s in Both)m.Box(new(s*1.018f,.764f,-1.058f),new(.081f,.634f,.049f),Brass);
        m.Box(new(0,.814f,-1.067f),new(1.414f,.502f,.066f),Bronze);
        for(int j=-4;j<=4;j++)m.Box(new(j*.144f,.814f,-1.115f),new(.057f,.342f,.057f),Walnut);
        var disc=new Vector3(-.116f,1.466f,-.167f);
        m.Cyl(disc,.872f,.123f,Steel,32);
        m.Cyl(disc+.081f*Y,.922f,.058f,Ink,36);
        m.Cyl(disc+.119f*Y,.322f,.037f,Coral,24);
        m.Cyl(disc+.149f*Y,.053f,.109f,Silver);
        m.Rod(new(1.15f,.852f,0),new(1.38f,.852f,0),.057f,Brass);
        m.Rod(new(1.38f,.852f,0),new(1.38f,.5f,-.366f),.057f,Copper);
        m.Rod(new(1.38f,.5f,-.366f),new(1.746f,.5f,-.366f),.088f,Walnut);
        Vector3 joint=new(.844f,1.967f,.669f);
        m.Rod(joint,new(.844f,1.414f,.669f),.151f,Brass);
        m.Rod(joint,new(.757f,1.967f,-.367f),.061f,Silver);
        m.Rod(new(.757f,1.967f,-.367f),new(.379f,1.627f,-.497f),.065f,Silver);
        Disk(m,new(.379f,1.666f,-.497f),X,.118f,.097f,Ink);
        // Curved, fluted horn. Shared rings let the flare change direction continuously.
        Vector3[] path={joint,new(.867f,2.329f,.951f),new(.781f,2.683f,1.086f),
            new(.521f,2.94f,.986f),new(.141f,3.102f,.529f),new(-.21f,3.217f,.033f),new(-.487f,3.317f,-.414f)};
        float[] radius={.111f,.142f,.184f,.256f,.424f,.762f,1.217f};
        Vector3 V(int k,int j){
            Vector3 dir=path[Mathf.Min(path.Length-1,k+1)]-path[Mathf.Max(0,k-1)];
            Quaternion q=Quaternion.LookRotation(dir,new Vector3(.052f,1,0));
            float a=j*Tau/24;
            return path[k]+q*new Vector3(Mathf.Cos(a),Mathf.Sin(a),0)*radius[k]*(j%2==0?1:.94f);
        }
        for(int j=0;j<24;j++){
            for(int k=0;k<path.Length-1;k++){
                var a=V(k,j);var b=V(k,j+1);var c=V(k+1,j+1);var d=V(k+1,j);
                m.Quad(a,b,c,d,k<2?Bronze:j%2==0?Brass:Copper);
                if(k==path.Length-2)m.Rod(c,d,.039f,Cream);
                if(k>=3 && j%2==0)m.Rod(a,d,.022f,Cream,6);
            }
        }
    }
}
