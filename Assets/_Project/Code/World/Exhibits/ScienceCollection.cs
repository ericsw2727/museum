using UnityEngine;
using static UnityEngine.Mathf;

// Themes 16–23. Slots 0 and 1 are the main pair. Their companion
// objects use the same local units and the room sets the display scale.
public static class ScienceCollection
{
    public static readonly string[] Names={
        "달 착륙선","우주비행사","기밀 헬멧","월면화","월석","월면차","관측 카메라","탐사 깃발",
        "우주발사체","인공위성","귀환 캡슐","산소통","교신 안테나","추진 노즐","태양 전지판","통신탑",
        "태양계","천체망원경","태양","달","지구","화성","토성","혜성",
        "첨성대","혼천의","윤도","해시계","물시계","측우기","별자리도","규표",
        "증기기관차","경주차","철도 차륜","신호등","주유기","운전대","신호등불","엔진",
        "복엽기","열기구","프로펠러","활공기","비행 안경","낙하산","바람자루","자이로",
        "기계시계","축음기","모래시계","탁상종","음반","박자기","라디오","나팔관",
        "양철로봇","산업 로봇팔","톱니바퀴","피스톤","스패너","나사못","제어 기판","집게손"
    };
    const int Dark=0x20304c,Blue=0x236ac2,Teal=0x0a9192,Sky=0x80d9e8,Silver=0xb8d1d7,
        White=0xfff0d4,Gold=0xffb33d,Brass=0xb86a2b,Red=0xdc4733,Brown=0x633a34,
        Black=0x19202c,Green=0x99cb63,Orange=0xff7a29,Plum=0x7f3b70;
    static readonly Vector3 U=Vector3.up,F=Vector3.back,R=Vector3.right;
    static readonly Quaternion Face=Quaternion.Euler(-90,0,0);
    static readonly int[] S={-1,1};
    const float Tau=2*PI;
    static Vector3 Rad(float a)=>new(Sin(a),0,-Cos(a));
    static Vector3 Dial(float a)=>new(Sin(a),Cos(a),0);

    public static void Build(HallMesh m,int theme,int slot){
        int n=(theme-16)*8+slot;
        if(slot<2){
            switch(n){
                case 0: ScienceHalls.Build(m,4,2);break;
                case 1: ScienceHalls.Build(m,4,5);break;
                case 8: ScienceHalls.Build(m,4,0);break;
                case 9: ScienceHalls.Build(m,4,4);break;
                case 16: ScienceHalls.Build(m,4,1);break;
                case 17: ScienceHalls.Build(m,4,3);break;
                case 24: Tower(m);break;
                case 25: Sphere(m);break;
                case 32: ScienceHalls.Build(m,5,0);break;
                case 33: ScienceHalls.Build(m,5,1);break;
                case 40: ScienceHalls.Build(m,5,3);break;
                case 41: Balloon(m);break;
                case 48: ScienceHalls.Build(m,5,2);break;
                case 49: ScienceHalls.Build(m,5,5);break;
                case 56: ScienceHalls.Build(m,5,4);break;
                case 57: Arm(m);break;
            }
            return;
        }
        if(n<18)Flight(m,n);
        else if(n<32)Stars(m,n);
        else if(n<48)Transport(m,n);
        else Machines(m,n);
    }

    static void Tower(HallMesh m){
        m.Box(U*.12f,new(2.93f,.24f,2.93f),0xb7a386);
        int[] blocks={0xd1c1a6,0xe5d2b4,0xbca688,0xc7b598,0xddc6a7};
        const int count=16;
        for(int k=0;k<22;k++){
            float h=.24f+(k+.5f)*.17f;
            float radius=.91f+.53f*Pow(1-k/21f,2);
            m.Cyl(U*h,radius-.187f,.17f,0x776552,16);
            for(int j=0;j<count;j++){
                if(k>=10&&k<=13&&(j==0||j==count-1))continue;
                float a=(j+.5f+((k>=10&&k<=13)?0:.48f*(k%2)))*Tau/count;
                m.Box(U*h+Rad(a)*(radius-.093f),new(2*radius*Tan(PI/count)-.016f,.162f,.196f),
                    blocks[(j*3+k*k+j*k)%5],Quaternion.Euler(0,-a*Rad2Deg,0));
            }
        }
        m.Box(new(0,2.28f,-.82f),new(.68f,.68f,.095f),0x302d29);
        for(int i=0;i<2;i++){
            m.Box(new(0,1.92f+i*.708f,-1),new(.88f,.105f,.24f),blocks[1]);
            foreach(int s in S)m.Box(new(0,4.087f+i*.216f,.839f*s),new(2.22f,.209f,.443f),blocks[i]);
            foreach(int s in S)m.Box(new(.839f*s,4.087f+i*.216f,0),new(.443f,.209f,1.22f),blocks[4-i]);
        }
    }

    static void Sphere(HallMesh m){
        foreach(int s in S){
            m.Box(new(1.47f*s,.104f,0),new(.48f,.208f,1.81f),Brown);
            m.Box(new(1.47f*s,1.32f,0),new(.24f,2.36f,.28f),Teal);
            m.Cyl(new(1.47f*s,2.51f,0),.221f,.31f,Gold,12);
            m.Rod(new(1.47f*s,.23f,.78f),new(1.47f*s,1.18f,0),.073f,Brass);
            m.Rod(new(1.47f*s,.23f,-.78f),new(1.47f*s,1.18f,0),.073f,Brass);
        }
        m.Box(U*.23f,new(3.16f,.237f,.38f),Brown);
        Vector3 p=U*2.47f;
        m.Ring(p,1.81f,.105f,.217f,Teal,48);
        m.Ring(p,1.74f,.046f,.226f,Gold,48);
        m.Ring(p,1.57f,.14f,.131f,Gold,48,Face);
        m.Ring(p,1.36f,.118f,.15f,Brass,40,Quaternion.Euler(23,0,35));
        m.Ring(p,1.21f,.08f,.09f,Gold,36,Quaternion.Euler(56,11,35));
        m.Ring(p,1.12f,.11f,.102f,Gold,36,Quaternion.Euler(0,0,-56));
        m.Rod(p-(U+R*.65f)*1.39f,p+(U+R*.65f)*1.39f,.053f,Red);
        m.Ball(p,Vector3.one*.94f,Blue);
        m.Ball(p+new Vector3(.72f,.46f,-.46f),Vector3.one*.25f,White);
        for(int k=0;k<24;k++)m.Cyl(p+Rad(k*Tau/24)*1.81f+U*.13f,.041f,.07f,k%3==0?Red:Gold,6);
    }

    static void Balloon(HallMesh m){
        m.Box(U*.346f,new(1.01f,.69f,1.01f),Brass);
        for(int j=0;j<4;j++)m.Box(U*(.09f+j*.188f),new(1.063f,.064f,1.063f),j==3?Brown:Gold);
        foreach(int x in S)foreach(int z in S){
            m.Rod(new(x*.47f,.67f,z*.47f),new(x*.42f,1.65f,z*.42f),.035f,Brown);
            m.Ball(new(.53f*x,.431f,.29f*z),new(.19f,.31f,.21f),White,default,8);
        }
        m.Cyl(U*1.267f,.45f,.183f,Brown);
        m.Frustum(U*1.12f,.12f,.196f,.333f,Gold);
        int[] palette={Red,Orange,Gold,White,Teal,Blue};
        float[] h={1.32f,1.66f,2.31f,3.03f,3.71f,4.18f,4.43f};
        float[] r={.44f,.69f,1.18f,1.38f,1.24f,.83f,.25f};
        for(int i=0;i<16;i++){
            Vector3 a=Rad(i*Tau/16)*.979f,b=Rad((i+.5f)*Tau/16)*1.032f,c=Rad((i+1)*Tau/16)*.979f;
            for(int j=0;j<h.Length-1;j++){
                Vector3 P(Vector3 u,int k)=>u*r[k]+U*h[k];
                int tint=palette[i%palette.Length];
                m.Quad(P(a,j),P(b,j),P(b,j+1),P(a,j+1),tint);
                m.Quad(P(b,j),P(c,j),P(c,j+1),P(b,j+1),tint);
                if(j==2)m.Tri(P(a,j+1),P(b,j)+U*.04f,P(c,j+1),White);
            }
        }
        m.Cyl(U*4.44f,.26f,.079f,Gold,16);
    }

    static void Arm(HallMesh m){
        m.Cyl(U*.164f,1.41f,.328f,Dark,12);
        m.Cyl(U*.36f,1.27f,.09f,Gold,12);
        m.Frustum(U*.61f,1.09f,.772f,.48f,Blue,12);
        Vector3 a=U*1.07f,b=new(-1.037f,2.952f,0),c=new(1.05f,3.64f,0);
        void Link(Vector3 p,Vector3 q){
            var dir=q-p;
            var rot=Quaternion.FromToRotation(U,dir);
            m.Box((p+q)*.5f,new(.54f,dir.magnitude,.71f),Orange,rot);
            m.Box((p+q)*.5f+F*.367f,new(.19f,dir.magnitude*.72f,.043f),Gold,rot);
            m.Rod(p-F*.42f,q-F*.42f,.112f,Silver);
        }
        Link(a,b);Link(b,c);
        foreach(var p in new[]{a,b,c}){
            m.Cyl(p,.45f,.973f,Dark,14,Face);
            m.Cyl(p,.345f,1.031f,Orange,14,Face);
            m.Cyl(p,.169f,1.081f,Silver,8,Face);
        }
        m.Cyl(c-U*.59f,.224f,.48f,Dark);
        m.Cyl(c-U*.79f,.401f,.20f,Gold);
        foreach(int s in S){
            Vector3 d=c-U*1.20f+R*.49f*s;
            m.Rod(c-U*.83f+R*.268f*s,d,.106f,Silver);
            m.Rod(d,c-U*1.61f+R*.23f*s,.13f,Dark);
        }
        m.Box(c-U*1.63f,new(.461f,.502f,.46f),Teal);
    }

    static void Lens(HallMesh m,Vector3 p,float r,int tint){
        m.Cyl(p,r,.3f,Dark,12,Face);
        m.Cyl(p+F*.12f,r*.82f,.205f,tint,12,Face);
        m.Cyl(p+F*.23f+U*r*.37f-R*r*.19f,r*.156f,.03f,White,8,Face);
    }
    static void Flight(HallMesh m,int n){
        Vector3 p=U*1.62f;
        switch(n){
        case 2:
            m.Cyl(U*.27f,1.28f,.54f,Dark);
            m.Cyl(U*.51f,1.36f,.14f,Red);
            m.Ball(p,Vector3.one*3.23f,White,default,16);
            m.Ball(p+F*.71f,new(2.91f,2.47f,2.21f),Dark);
            m.Ball(p+F*.93f,new(2.74f,2.32f,1.96f),Gold);
            m.Ball(p+new Vector3(-.61f,.41f,-1.76f),new(.68f,.241f,.13f),White,Quaternion.Euler(0,0,25),8);
            foreach(int s in S)m.Box(p+R*1.55f*s,new(.21f,.75f,.68f),Silver);
            break;
        case 3:
            foreach(int s in S){
                var o=.861f*s*R;
                m.Box(o+U*.229f,new(1.45f,.452f,2.46f),Dark);
                m.Box(o+U*.812f,new(1.34f,.722f,2.286f),Silver);
                m.Cyl(o+U*1.76f-F*.42f,.717f,2.177f,White,10);
                for(int i=0;i<3;i++)m.Cyl(o+U*(1.504f+i*.555f)-F*.42f,.744f,.203f,i==2?Red:Silver,10);
            }
            break;
        case 4:
            m.Ball(U*1.33f,new(3.33f,2.676f,3.216f),Silver,default,7);
            m.Ball(U*2.22f+R*.47f,new(1.90f,1.214f,1.98f),0x80929e,default,6);
            m.Ball(U*.628f+R*1.02f+F*.604f,Vector3.one*1.251f,Dark,default,6);
            for(int j=0;j<6;j++)m.Ball(new((j%3-1)*.7f,.96f+j/3*.8f,-1.26f),Vector3.one*(.21f+.063f*j),0x74879a,default,6);
            break;
        case 5:
            m.Box(U*.967f,new(2.33f,.678f,2.04f),Gold);
            foreach(int i in S)foreach(int j in S){
                var w=new Vector3(1.27f*i,.587f,.864f*j);
                m.Cyl(w,.587f,.5f,Dark,10,Quaternion.Euler(0,0,90));
                m.Cyl(w,.303f,.58f,Silver,10,Quaternion.Euler(0,0,90));
            }
            m.Cyl(U*1.874f,.112f,1.4f,Silver);
            m.Box(U*2.658f,new(1.38f,.576f,.71f),White);
            foreach(int i in S)Lens(m,U*2.658f+F*.41f+R*i*.364f,.28f,Blue);
            break;
        case 6:
            for(int i=0;i<3;i++)m.Rod(Rad(Tau*i/3)*1.378f,U*1.91f,.117f,Dark);
            m.Box(U*2.428f,new(2.748f,1.61f,1.32f),Silver);
            Lens(m,U*2.41f+F*.784f,.871f,Blue);
            m.Box(U*3.314f+R*.72f,new(.69f,.251f,.57f),Dark);
            break;
        case 7:
            m.Rod(-1.53f*R,-1.53f*R+U*4,.072f,Silver);
            m.Ball(-1.53f*R+U*4,Vector3.one*.25f,Gold);
            m.Box(U*2.77f,new(3.04f,1.97f,.09f),Blue);
            for(int i=0;i<5;i++){
                var q=Dial(i*Tau/5);
                m.Tri(U*2.77f+F*.049f+q*.128f,U*2.77f+F*.049f+q*.839f,U*2.77f+F*.049f+Dial((i+.38f)*Tau/5)*.421f,Gold);
            }
            break;
        case 10:
            m.Cyl(U*.27f,1.563f,.54f,Dark);
            m.Frustum(U*1.75f,1.554f,.583f,2.57f,White);
            m.Cyl(U*3.11f,.666f,.256f,Red);
            Lens(m,U*1.719f+F*1.13f,.464f,Blue);
            break;
        case 11:
            foreach(int s in S){
                m.Cyl(U*1.463f+R*.75f*s,.715f,2.927f,s==1?White:Sky,12);
                m.Frustum(U*3.11f+R*.75f*s,.714f,.24f,.493f,Silver);
                m.Cyl(U*3.46f+R*.75f*s,.28f,.33f,Red,10);
            }
            foreach(float h in new[]{.536f,2.378f})m.Box(U*h,new(3.009f,.305f,1.498f),Dark);
            break;
        case 12:
            m.Frustum(U*.941f,.85f,.251f,1.882f,Silver,8);
            var q1=Quaternion.Euler(-48,0,0);
            m.Frustum(U*2.12f,.343f,1.65f,.91f,Dark,16,q1);
            m.Cyl(U*2.12f+q1*U*.46f,1.587f,.058f,Sky,16,q1);
            for(int i=0;i<3;i++)
                m.Rod(U*2.12f+q1*(U*.52f+Rad(i*Tau/3)*1.41f),U*2.12f+q1*U*1.368f,.063f,Silver);
            m.Ball(U*2.12f+q1*U*1.368f,Vector3.one*.405f,Gold);
            break;
        case 13:
            m.Frustum(U*1.05f,1.617f,.667f,2.1f,Dark);
            m.Cyl(U*2.671f,.77f,1.23f,Silver,12);
            for(int k=0;k<4;k++)m.Cyl(U*(2.21f+.331f*k),.897f,.17f,k%2==0?Gold:Red,12);
            break;
        case 14:
            m.Cyl(U*.669f,.233f,1.33f,Dark);
            m.Box(U*2.38f,new(3.507f,2.566f,.297f),Silver);
            for(int i=0;i<6;i++)for(int j=0;j<4;j++)
                m.Box(new((i-2.5f)*.563f,1.48f+j*.597f,-.183f),new(.501f,.512f,.12f),(j+i)%2==0?Blue:Dark);
            break;
        case 15:
            for(int i=0;i<4;i++){
                var a=Rad(Tau*i/4);
                m.Rod(a*1.329f,U*3.701f,.069f,Dark);
                for(int j=0;j<3;j++)
                    m.Rod(a*(1.329f-.359f*j)+U*j,Rad(Tau*(i+1)/4)*(.97f-.359f*j)+U*(j+1),.041f,Red);
            }
            m.Cyl(U*2.743f,.732f,.189f,Gold);
            m.Ball(U*3.73f,Vector3.one*.536f,Red);
            break;
        }
    }

    static void Stars(HallMesh m,int n){
        Vector3 p=U*1.54f;
        if(n<=23){
            int[] tint={Gold,Silver,Blue,0xd75e33,0xf2c18d,Sky};
            float d=n==22?2.05f:n==23?1.66f:2.91f;
            p=U*(d*.5f);
            m.Ball(p,Vector3.one*d,tint[n-18],default,16);
            if(n==18){
                for(int i=0;i<11;i++){
                    float a=i*Tau/11;
                    if(Cos(a)<-.67f)continue;
                    m.Tri(p+Dial(a-.152f)*1.401f,p+Dial(a)*2.05f,p+Dial(a+.152f)*1.401f,Orange);
                }
            }else if(n==22){
                for(int j=0;j<3;j++)m.Ring(p,1.33f+j*.312f,.241f,.084f,j==1?Gold:Plum,22,Quaternion.Euler(19,0,-14));
            }else if(n==23){
                for(int j=-1;j<=1;j++)
                    m.Frustum(new(.441f*j,2.18f,0),.365f,0,2.98f,j==0?Blue:Sky,7,Quaternion.Euler(0,0,-13*j));
            }else{
                for(int i=0;i<10;i++){
                    float y=Sin(i*2.404f);
                    Vector3 normal=Rad(i*2.218f)*Sqrt(1-y*y)+U*y;
                    int shade=n==20?Green:n==21?Brass:0x849499;
                    m.Ball(p+normal*1.401f,new(.69f,.237f,i%2==0?.682f:1.1f),shade,Quaternion.FromToRotation(U,normal),7);
                }
                if(n!=19)m.Cyl(U*2.809f,.512f,.109f,White,12);
            }
            return;
        }
        switch(n){
        case 26:
            m.Cyl(p,1.536f,.493f,Brown,20,Face);
            m.Cyl(p+F*.26f,1.41f,.09f,Gold,20,Face);
            m.Cyl(p+F*.314f,1.31f,.058f,White,20,Face);
            for(int j=0;j<16;j++){
                var q=Quaternion.Euler(0,0,22.5f*j);
                m.Box(p+q*U*1.143f+F*.36f,new(.055f,.221f,.045f),Dark,q);
            }
            foreach(int s in S)m.Tri(p+F*.41f+R*.226f,p+F*.41f+(U+R*.39f)*s*1.06f,p+F*.41f-R*.226f,s==1?Red:Blue);
            break;
        case 27:
            foreach(int s in S)m.Cyl(R*s*.846f+U*.77f,.215f,1.54f,Brass,10);
            m.Frustum(U*1.697f,.521f,1.627f,1.439f,Teal);
            m.Ring(U*2.416f,1.56f,.163f,.134f,Gold,18);
            m.Tri(U*2.44f+R*1.16f,U*2.44f-R*.84f,U*3.48f-R*.81f,Brass);
            break;
        case 28:
            for(int i=0;i<3;i++){
                float h=1.16f+i*1.08f;Vector3 d1=R*(i-1)*1.054f;
                m.Cyl(d1+U*h*.5f,.23f,h,Brown,8);
                m.Frustum(d1+U*h,.45f,.655f,.944f,Brass);
                m.Cyl(d1+U*(h+.48f),.574f,.043f,Teal);
                m.Box(d1+U*h-R*.62f,new(.61f,.099f,.139f),Gold);
            }
            break;
        case 29:
            m.Box(U*.427f,new(2.12f,.854f,2.12f),Silver);
            m.Cyl(U*1.92f,.92f,2.3f,Teal);
            m.Cyl(U*3.08f,.981f,.12f,Gold);
            m.Cyl(U*3.15f,.852f,.051f,Dark);
            for(int i=0;i<7;i++)m.Box(U*(1.28f+i*.207f)+F*.92f,new(i%2==0?.42f:.236f,.05f,.062f),White);
            break;
        case 30:
            m.Box(U*1.631f,new(3.017f,3.261f,.121f),Dark);
            foreach(int s in S)m.Cyl(U*(1.63f+1.492f*s),.149f,3.605f,Brass,8,Quaternion.Euler(0,0,90));
            Vector3 last=default;
            for(int j=0;j<7;j++){
                Vector3 star=new(-1.148f+j*.37f,1.603f+Sin(j*1.395f)*.734f,-.241f);
                m.Ball(star,Vector3.one*.252f,Gold,default,6);
                if(j>0)m.Rod(last,star,.024f,White,5);
                last=star;
            }
            break;
        case 31:
            m.Box(U*.135f,new(3.774f,.27f,1.106f),Silver);
            m.Box(U*1.93f-R*1.319f,new(.36f,3.622f,.347f),Teal);
            m.Box(U*3.698f-R*1.319f,new(.862f,.159f,.421f),Gold);
            for(int i=0;i<12;i++)m.Box(R*(.221f*i-.88f)+U*.294f,new(.043f,.064f,.706f),Dark);
            break;
        }
    }

    static void Wheel(HallMesh m,float r,int color,int spokes){
        var p=U*(r+.14f);
        m.Ring(p,r,.296f,.412f,color,24,Face);
        m.Cyl(p,.384f,.66f,Silver,10,Face);
        m.Cyl(p,.195f,.734f,Dark,10,Face);
        for(int j=0;j<spokes;j++)m.Rod(p,p+Dial(j*Tau/spokes)*r,.115f,color,6);
    }

    static void Transport(HallMesh m,int n){
        var p=U*1.91f;
        switch(n){
        case 34:Wheel(m,1.61f,Red,9);break;
        case 35:
            m.Cyl(U*.55f,.153f,1.1f,Silver);
            m.Box(U*2.38f,new(1.234f,3.091f,.937f),Dark);
            for(int j=0;j<3;j++)Lens(m,U*(1.413f+j*.959f)+F*.49f,.499f,j==2?Red:j==1?Gold:Green);
            break;
        case 36:
            m.Box(U*1.57f,new(1.87f,3.14f,1.398f),Red);
            m.Box(U*2.43f+F*.735f,new(1.57f,.89f,.18f),White);
            for(int j=0;j<4;j++)m.Box(U*2.411f+R*(j-1.5f)*.337f+F*.84f,new(.206f,.427f,.088f),Dark);
            m.Rod(new(.9f,.39f,0),new(1.61f,.427f,0),.093f,Black);
            m.Rod(new(1.61f,.427f,0),new(1.383f,2.572f,0),.093f,Black);
            m.Rod(new(1.383f,2.572f,0),new(.913f,2.343f,0),.151f,Silver);
            break;
        case 37:Wheel(m,1.39f,Brown,3);break;
        case 38:
            m.Cyl(U*.298f,1.07f,.595f,Brown);
            m.Cyl(U*1.364f,.844f,1.751f,Orange,10);
            m.Frustum(U*2.539f,1.121f,.451f,.74f,Brass,10);
            for(int i=0;i<6;i++)m.Cyl(p-U*.51f+Rad(Tau*i/6)*.841f,.079f,2.1f,Dark,6);
            m.Ring(U*3.02f,.51f,.08f,.08f,Dark,12,Face);
            break;
        case 39:
            m.Box(U*.61f,new(2.578f,1.22f,1.45f),Dark);
            foreach(int sign in S)for(int k=0;k<3;k++){
                var q=Quaternion.Euler(sign*28,0,0);
                var part=R*(k-1)*.784f+U*.927f;
                m.Cyl(part+q*U*.946f,.383f,2.087f,Silver,8,q);
                m.Cyl(part+q*U*1.916f,.421f,.36f,Red,8,q);
            }
            break;
        case 42:
            for(int j=0;j<3;j++){
                var q=Quaternion.Euler(0,0,j*120);
                m.Ball(U*1.42f+q*U*.994f,new(.681f,1.973f,.324f),j==0?Gold:Teal,q,8);
            }
            Lens(m,U*1.42f,.473f,Red);break;
        case 43:
            m.Ball(p,new(.517f,3.796f,.68f),White,default,10);
            m.Tri(U*3.378f,U*1.705f-R*1.973f,U*1.643f+R*1.973f,Teal);
            m.Box(U*.47f,new(1.51f,.367f,.124f),Red);
            m.Ball(p+F*.19f,new(.453f,1.453f,.649f),Blue,default,8);
            break;
        case 44:
            m.Ball(U*1.309f,new(2.707f,2.62f,2.645f),Brown);
            foreach(int s in S)Lens(m,U*1.393f+R*.677f*s+F*1.141f,.761f,Sky);
            m.Box(U*1.33f+F*1.274f,new(.495f,.264f,.31f),Gold);
            break;
        case 45:
            m.Box(U*.42f,new(1.14f,.841f,1.11f),Brass);
            m.Ball(U*2.982f,new(3.734f,1.962f,3.73f),Red,default,12);
            m.Cyl(U*2.778f,1.865f,.367f,White,12);
            for(int i=0;i<8;i++)m.Rod(U*.668f+Rad(i*Tau/8)*.545f,U*2.762f+Rad(i*Tau/8)*1.809f,.036f,Dark);
            break;
        case 46:
            m.Cyl(U*1.749f-R*1.593f,.089f,3.485f,Silver,8);
            for(int i=0;i<5;i++)m.Frustum(new(-1.16f+i*.64f,3.19f-.125f*i,0),.637f-i*.072f,.568f-i*.072f,.681f,
                i%2==0?Red:White,10,Quaternion.Euler(0,0,-101));
            break;
        case 47:
            m.Ring(U*1.616f,1.54f,.153f,.162f,Red,20,Face);
            m.Ring(U*1.616f,1.312f,.134f,.261f,Teal,20,Quaternion.Euler(24,20,35));
            m.Cyl(U*1.616f,.98f,.463f,Gold,12,Quaternion.Euler(0,0,-26));
            m.Rod(U*.36f-R*.659f,U*2.87f+R*.659f,.104f,Silver);
            break;
        }
    }

    static void Machines(HallMesh m,int n){
        Vector3 p=U*1.56f;
        switch(n){
        case 50:
            foreach(int s in S){
                m.Cyl(p+U*1.44f*s,1.195f,.236f,Brown,12);
                m.Frustum(p+U*.664f*s,s>0?.163f:.878f,s>0?.878f:.163f,1.336f,s>0?Sky:Gold,12);
            }
            for(int i=0;i<4;i++)m.Cyl(p+Rad(Tau*(i+.5f)/4)*1.046f,.077f,2.841f,Brass,8);
            break;
        case 51:
            m.Cyl(U*.221f,1.601f,.441f,Dark);
            m.Ball(U*1.166f,new(2.99f,1.78f,2.99f),Gold,default,14);
            m.Cyl(U*2.083f,.192f,.506f,Brown);
            m.Cyl(U*2.36f,.453f,.177f,Gold);
            break;
        case 52:
            m.Cyl(p,1.556f,.18f,Black,24,Face);
            for(int j=0;j<3;j++)m.Ring(p+F*.094f,.873f+j*.223f,.023f,.009f,Dark,24,Face);
            m.Cyl(p,.678f,.213f,Red,16,Face);m.Cyl(p,.147f,.232f,White,10,Face);
            break;
        case 53:
            m.Frustum(p,1.403f,.512f,3.12f,Brown,4,Quaternion.Euler(0,45,0));
            m.Box(p+F*.746f,new(.685f,2.633f,.116f),White,Quaternion.Euler(-11,0,0));
            m.Rod(U*.494f+F*1.06f,U*2.857f+R*.718f+F*.761f,.091f,Dark);
            m.Box(p+R*.38f+F*.929f,new(.531f,.386f,.209f),Gold);
            break;
        case 54:
            m.Box(U*1.226f,new(3.37f,2.452f,1.385f),Teal);
            m.Box(U*1.768f+F*.717f,new(2.79f,.768f,.177f),White);
            for(int i=0;i<9;i++)m.Box(new(-1.218f+i*.3f,1.76f,-.846f),new(.057f,.375f,.089f),i==3?Red:Dark);
            foreach(int s in S)Lens(m,U*.687f+R*1.02f*s+F*.811f,.441f,Gold);
            m.Rod(U*2.45f-R*1.276f,U*3.88f+R*.571f,.046f,Silver);
            break;
        case 55:
            m.Cyl(U*.499f-F*.435f,.591f,.998f,Brass);
            var q=Quaternion.Euler(-25,0,0);
            m.Frustum(U*.763f-F*.435f+q*U*1.213f,.367f,1.475f,2.426f,Gold,12,q);
            m.Cyl(U*.763f-F*.435f+q*U*2.439f,1.277f,.046f,Brown,12,q);
            break;
        case 58:
            Wheel(m,1.311f,Gold,6);
            for(int j=0;j<12;j++)m.Box(U*1.45f+Dial(Tau*j/12)*1.482f,new(.363f,.359f,.394f),Gold,Quaternion.Euler(0,0,-30*j));
            break;
        case 59:
            m.Cyl(U*.538f,.54f,.48f,Dark,12,Face);
            m.Cyl(U*1.508f,.343f,2.061f,Silver,8);
            m.Cyl(U*2.871f,.879f,1.402f,Silver,12);
            for(int i=0;i<3;i++)m.Cyl(U*(2.912f+i*.221f),.904f,.067f,Dark,12);
            break;
        case 60:
            m.Ring(U*.484f,.409f,.156f,.195f,Dark,10,Face);
            m.Box(U*1.811f,new(.421f,2.189f,.304f),Silver);
            foreach(int s in S){
                m.Rod(U*2.656f,U*3.045f+R*.612f*s,.238f,Silver);
                m.Rod(U*3.045f+R*.612f*s,U*3.786f+R*.539f*s,.231f,Silver);
            }
            break;
        case 61:
            m.Cyl(U*1.325f,.476f,2.65f,Dark,12);
            for(int i=0;i<7;i++)m.Cyl(U*(.19f+i*.372f),.648f,.16f,Silver,12,Quaternion.Euler(0,0,11));
            m.Cyl(U*2.946f,1.107f,.715f,Silver,6);
            m.Cyl(U*3.314f,.625f,.072f,Dark,6);break;
        case 62:
            m.Box(p,new(2.92f,3.12f,.236f),Teal);
            m.Box(p+F*.25f,new(1.48f,1.48f,.367f),Black);
            for(int i=-2;i<=2;i++)foreach(int s in S){
                m.Box(p+R*i*.257f+U*1.002f*s+F*.147f,new(.119f,.501f,.101f),Gold);
                m.Box(p+U*i*.257f+R*1.003f*s+F*.147f,new(.493f,.111f,.101f),Gold);
            }
            break;
        case 63:
            m.Cyl(U*.547f,.808f,1.094f,Orange);
            m.Cyl(U*1.181f,.991f,.29f,Dark);
            foreach(int s in S){
                var joint=U*2.648f+R*1.176f*s;
                m.Rod(U*1.231f+R*.569f*s,joint,.277f,Silver);
                m.Rod(joint,U*3.613f+R*.61f*s,.204f,Dark);
                m.Cyl(joint,.314f,.649f,Gold,8,Face);
            }
            break;
        }
    }
}
