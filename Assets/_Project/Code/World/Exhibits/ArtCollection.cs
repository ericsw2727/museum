using UnityEngine;
using static UnityEngine.Mathf;

// The colour collections are made of solid facets, not transparent shells.
// This keeps individual pieces legible against the displays across the room.
public static class ArtCollection
{
    public static readonly string[] Names = {
        "수정 동굴","자수정","백수정","황수정","수정꽃","방해석","연수정","수정 기둥",
        "에메랄드","루비 원석","사파이어","가닛","페리도트","터키석","황옥","오팔",
        "황금 광맥","은의 나무","금괴","은잔","금팔찌","은화","금관 장식","은 결정",
        "얼음 결정","샘물","고드름","물방울","눈송이","빙산","소용돌이","이슬꽃",
        "색의 탑","구성의 창","쌓은 색","겹친 원","붉은 계단","색의 문","점과 선","무지개",
        "무한 궤도","균형","세 궤도","저울","교차점","일식","평형추","모빌",
        "바람개비","빛의 파도","회오리","돛","잔물결","바람종","기류","파도선",
        "꽃의 행성","공중 정원","동백꽃","붓꽃","민들레","선인장","버섯 정원","연꽃"
    };
    const int Paper=0xffeed2,Gold=0xfebc23,Red=0xed4140,Pink=0xff7fae,Black=0x202947,
        Purple=0x9044d0,Green=0x07986f,Lime=0xa6dc4a,Blue=0x1853bd,Cyan=0x14b6d3,
        Mint=0x6af2cc,Ice=0x98dcff,Silver=0xc2d2e4,Slate=0x586983,White=0xf9fdff;
    static readonly int[] Colors={Red,Gold,Green,Cyan,Blue,Purple,Pink};
    static readonly int[] Main={0,3,1,5,2,-1,4,-1,0,-1,1,3,2,4,5,-1};
    static readonly Vector3 U=Vector3.up;
    static readonly Quaternion Front=Quaternion.Euler(90,0,0);
    static Quaternion Spin(float a)=>Quaternion.Euler(0,a,0);
    static Quaternion Roll(float a)=>Quaternion.Euler(0,0,a);
    public static void Build(HallMesh m,int theme,int slot){
        int t=theme-24;
        if(slot<2){
            int index=Main[t*2+slot];
            if(index>=0)ArtHalls.Build(m,t<4?6:7,index);
            else if(t==2)SilverTree(m);
            else if(t==3)Spring(m);
            else if(t==4)Composition(m);
            else Garden(m);
            return;
        }
        int i=slot-2;
        switch(t){
            case 0: Specimen(m,i);break;
            case 1: Gem(m,i);break;
            case 2: Metal(m,i);break;
            case 3: Water(m,i);break;
            case 4: Blocks(m,i);break;
            case 5: Orbit(m,i);break;
            case 6: Wind(m,i);break;
            case 7: Flowers(m,i);break;
        }
    }
    static void Crystal(HallMesh m,Vector3 foot,Vector3 tip,float radius,int a,int b,int c,int sides=6){
        Vector3 axis=tip-foot;var r=Quaternion.FromToRotation(U,axis);
        for(int i=0;i<sides;i++){
            Vector3 x=r*Spin(i*360f/sides)*Vector3.forward*radius;
            Vector3 y=r*Spin((i+1)*360f/sides)*Vector3.forward*radius;
            Vector3 q=foot+x+axis*.69f,s=foot+y+axis*.69f;
            m.Quad(foot+x,foot+y,s,q,i%3==0?a:b);
            m.Tri(q,s,tip,i%2==0?b:c);
            m.Tri(foot,foot+y,foot+x,a);
        }
    }
    static void SilverTree(HallMesh m){
        Crystal(m,default,U*4.42f,.429f,Slate,Silver,White);
        for(int i=0;i<12;i++){
            float h=.41f+i*.213f,d=1.57f-i*.064f;
            var q=Spin(137*i);
            var p=U*h;
            var tip=p+q*new Vector3(d,1.31f,0);
            Crystal(m,p,tip,.18f,Slate,Silver,White,5);
            for(int k=0;k<3;k++){
                var root=Vector3.Lerp(p,tip,.44f+k*.19f);
                Crystal(m,root,root+q*new Vector3(.127f,.804f,.336f*(k-1)),.134f,Silver,White,Ice,5);
            }
            m.Ball(tip,Vector3.one*.341f,White,default,8);
        }
        for(int i=0;i<7;i++){
            var q=Spin(i*360f/7);
            Crystal(m,q*Vector3.forward*1.33f,U*1.11f,.268f,Slate,Silver,White);
        }
    }
    static void Spring(HallMesh m){
        m.Frustum(U*.232f,1.83f,2,.464f,Blue,28);
        m.Cyl(U*.49f,1.871f,.076f,Cyan,28);
        m.Ring(U*.55f,1.62f,.084f,.075f,Ice);
        for(int i=0;i<11;i++){
            float h=3.38f-i%4*.479f;
            var q=Spin(i*360f/11);
            Vector3 P(float u)=>q*new Vector3(.108f+u*u*1.515f,.495f+h*4*u*(1-u),0);
            for(int k=0;k<13;k++)m.Rod(P(k/13f),P((k+1)/13f),.12f-.004f*k,i%2==0?Ice:Cyan,6);
            m.Ball(P(.68f)+U*.63f,Vector3.one*.191f,White);
        }
        m.Ball(U*4.01f,Vector3.one*.678f,Blue);
    }
    static void Composition(HallMesh m){
        for(int i=0;i<5;i++){
            float h=3.72f-.402f*i;
            float x=.241f*(i-2);
            float z=.5f*(i-2);
            float w=2.67f-.24f*i;
            for(int s=-1;s<=1;s+=2)m.Box(new(x+s*w*.5f,h*.5f,z),new(.193f,h,.229f),Colors[i]);
            m.Box(new(x,h,z),new(w+.193f,.216f,.229f),Colors[i]);
            m.Box(new(x,.122f,z),new(w,.242f,.229f),Colors[i]);
        }
        m.Ball(new(0,2.514f,-.48f),Vector3.one*1.11f,Gold);
        m.Rod(new(0,2.55f,-.48f),new(0,3.269f,-.48f),.029f,Black);
        m.Box(new(.22f,1.211f,.481f),new(1.2f,1.2f,.57f),Pink,Roll(44));
    }
    static void Garden(HallMesh m){
        m.Frustum(U*.537f,.86f,1.32f,1.074f,0xdb6439,12);
        m.Cyl(U*1.058f,1.391f,.178f,Gold,12);
        m.Cyl(U*1.16f,1.271f,.071f,Black,12);
        for(int i=0;i<9;i++){
            float h=4.11f-i*.287f;
            var q=Spin(i*138);
            var tip=q*new Vector3(i*.17f,h,0);
            Stem(m,tip,q*Vector3.right*(i*.06f)+U*1.14f);
            Blossom(m,tip,.41f+i*.016f,Colors[(i+1)%7],Spin(i*39));
        }
    }
    static void Specimen(HallMesh m,int i){
        int[] dark={Silver,0xc28131,Green,0x9b8990,Black,Blue};
        int[] light={White,Gold,Mint,Paper,Slate,Cyan};
        int n=1+i%3*3;
        if(i==3)n=5;
        for(int j=0;j<n;j++){
            var q=Spin(j*137);
            float r=n==1?1.128f:.552f;
            Vector3 tip=q*new Vector3(j==0?0:1.51f,3.804f-j*.387f,0);
            if(i==3)m.Box(q*new Vector3(j*.236f,1.139f+j*.159f,0),new(1.37f,2.255f,.97f),j%2==0?Paper:Silver,q*Roll(j*4));
            else Crystal(m,q*Vector3.right*j*.172f,tip,r,dark[i],light[i],White,i==5?5:7);
        }
    }
    static void Gem(HallMesh m,int i){
        int[] tint={Blue,0x9e1440,Lime,Cyan,Gold,Pink},shine={Ice,Red,Mint,Green,Paper,White};
        int sides=4+i;
        if(i==3||i==5){
            m.Ball(U*1.48f,new(2.59f,2.96f,1.49f),tint[i],default,i==3?8:16);
            m.Ring(U*1.48f,1.39f,.131f,.31f,Gold,16,Front);
            m.Ball(new(-.49f,2.07f,-.61f),new(.35f,.639f,.14f),shine[i],Roll(-26));
        }else{
            float y=1.397f+i*.222f;
            m.Frustum(U*y*.5f,.125f,1.72f,y,tint[i],sides);
            m.Cyl(U*(y+.11f),1.739f,.229f,shine[i],sides);
            m.Frustum(U*(y+.638f),1.72f,.887f,.858f,tint[i],sides);
            m.Cyl(U*(y+1.084f),.877f,.047f,shine[i],sides);
        }
    }
    static void Metal(HallMesh m,int i){
        if(i==0){
            for(int k=0;k<3;k++)for(int j=0;j<3-k;j++)
                m.Box(new((j-1+k*.5f)*1.07f,.41f+k*.82f,0),new(1.019f,.815f,1.97f),k==1?0xc28131:Gold);
        }else if(i==1){
            m.Frustum(U*.315f,1.116f,.299f,.63f,Silver);
            m.Cyl(U*1.073f,.191f,.912f,Slate);
            m.Frustum(U*2.115f,.281f,1.36f,1.423f,Silver);
            m.Cyl(U*2.846f,1.376f,.093f,White);
            m.Cyl(U*2.901f,1.261f,.026f,Slate);
        }else if(i==2||i==3){
            m.Ring(U*1.545f,1.433f,.276f,.55f,i==2?Gold:White,24,Front);
            if(i==3)m.Cyl(U*1.544f,1.413f,.249f,Silver,24,Front);
            for(int k=0;k<12;k++){
                float r=i==2?1.43f:1.012f;
                m.Ball(U*1.54f+Roll(30*k)*U*r+Vector3.back*.25f,Vector3.one*.258f,i==2?Red:Slate,default,6);
            }
            if(i==3)m.Box(new(0,1.542f,-.161f),new(.762f,.762f,.142f),Slate);
        }else if(i==4){
            m.Cyl(U*.383f,1.34f,.766f,Gold,12);
            for(int k=-2;k<=2;k++){
                float h=3.674f-k*k*.45f;
                m.Box(new(k*.559f,h*.5f,-.62f),new(.162f,h,.164f),Gold);
                m.Box(new(k*.559f,h,-.62f),new(.53f,.53f,.23f),Gold,Roll(45));
                m.Ball(new(k*.559f,h,-.767f),Vector3.one*.296f,Green,default,8);
            }
        }else{
            for(int k=0;k<14;k++)Crystal(m,default,Spin(k*137)*new Vector3(1.688f,1.11f+.227f*k,0),.258f,Slate,Silver,White,4);
        }
    }
    static void Water(HallMesh m,int i){
        if(i==0){
            m.Box(U*3.442f,new(3.396f,.314f,.98f),Ice);
            for(int j=-3;j<=3;j++)m.Frustum(new(j*.467f,1.69f+j*j*.083f,0),.011f,.227f,3.35f-j*j*.17f,j%2==0?Cyan:Ice,6);
        }else if(i==1){
            m.Ball(U*1.326f,Vector3.one*2.652f,Cyan);
            m.Frustum(U*2.486f,1.221f,0,2.456f,Cyan);
            m.Ball(new(-.39f,1.44f,-1.191f),new(.313f,.738f,.137f),White,Roll(-28));
        }else if(i==2){
            Vector3 c=U*1.743f;
            for(int j=0;j<6;j++){
                var q=Roll(j*60);
                m.Rod(c,c+q*U*1.75f,.124f,Ice,6);
                for(int s=-1;s<=1;s+=2)m.Rod(c+q*U*.89f,c+q*new Vector3(s*.415f,1.397f,0),.083f,Cyan,6);
            }
        }else if(i==3){
            m.Frustum(U*.726f,1.82f,1.46f,1.452f,Ice,8);
            for(int j=-1;j<=1;j++)Crystal(m,new(j*.799f,1.11f,0),new(j*.81f,3.59f-j*j*.93f,0),.83f,Silver,Ice,White,5);
        }else if(i==4){
            for(int j=0;j<9;j++)m.Ring(U*(.15f+.338f*j),.45f+.131f*j,.214f,.264f,j%2==0?Cyan:Blue,12);
        }else{
            for(int j=0;j<9;j++){
                var q=Spin(j*40);
                m.Ball(q*new Vector3(0,1.051f,.81f),new(.651f,2.59f,.477f),j%2==0?Blue:Ice,q*Quaternion.Euler(41,0,0),8);
            }
            m.Ball(U*2.042f,Vector3.one*1.273f,Cyan);
        }
    }
    static void Blocks(HallMesh m,int i){
        if(i==0){
            for(int j=0;j<5;j++)m.Box(U*(.36f+.723f*j),new(2.257f-j*.217f,.72f,1.647f),Colors[j],Spin(j*31));
        }else if(i==1){
            for(int j=0;j<3;j++)m.Cyl(new(.77f*(j-1),1.111f+j*.613f,(j-1)*.471f),1.11f,.471f,Colors[j*2],16,Front);
        }else if(i==2){
            for(int j=0;j<6;j++){
                float h=.579f*(1+j);
                m.Box(new(j*.574f-1.427f,h*.5f,0),new(.572f,h,1.672f),j%2==0?Red:0xfe6629);
            }
        }else if(i==3){
            for(int j=0;j<3;j++){
                for(int s=-1;s<=1;s+=2)m.Box(new(s*(1.39f-.423f*j),1.65f-j*.34f,0),new(.361f,3.3f-j*.68f,.73f),Colors[j*2]);
                m.Box(U*(3.39f-j*.68f),new(3.143f-j*.846f,.389f,.73f),Colors[j*2]);
            }
        }else if(i==4){
            var p=Vector3.zero;
            for(int j=0;j<4;j++){
                var q=new Vector3(j%2==0?1:-1,.61f+j*.957f,.33f*(j%2));
                m.Rod(p,q,.091f,Black);m.Ball(q,Vector3.one*.889f,Colors[j],default,10);p=q;
            }
        }else for(int j=0;j<7;j++){
            float radius=1.86f-.223f*j;
            Vector3 P(int k)=>U*.657f+Roll(-90+k*12)*U*radius;
            for(int k=0;k<15;k++)m.Rod(P(k),P(k+1),.128f,Colors[j],5);
            for(int s=-1;s<=1;s+=2)m.Cyl(new(s*radius,.346f,0),.128f,.667f,Colors[j],5);
        }
    }
    static void Orbit(HallMesh m,int i){
        if(i==0||i==2){
            for(int j=0;j<3;j++){
                Quaternion q=Spin((i==0?60:26)*j)*Front;
                float r=i==0?1.659f:1.675f-.404f*j;
                m.Ring(U*1.703f,r,.173f,.15f,Colors[(j+i)%7],20,q);
            }
            m.Ball(U*1.703f,Vector3.one*.829f,i==0?Gold:Pink);
        }else if(i==3){
            m.Cyl(U*1.545f,1.545f,.307f,Gold,24,Front);
            m.Cyl(new(.42f,1.931f,-.325f),1.344f,.26f,Black,24,Front);
        }else{
            m.Cyl(U*1.655f,.109f,3.31f,Black);
            m.Ball(U*3.31f,Vector3.one*.409f,Gold);
            int n=i==5?3:1;
            for(int j=0;j<n;j++){
                var mid=U*(3.017f-.972f*j);
                Quaternion q=Spin(j*-39)*Roll(i==1?0:14);
                m.Box(mid,new(3.39f,.127f,.117f),Black,q);
                for(int s=-1;s<=1;s+=2){
                    var p=mid+q*Vector3.right*s*1.329f;
                    var end=p-U*(i==5?.571f:1.371f);
                    m.Rod(p,end,.047f,Gold,5);
                    int tint=Colors[(j*2+s+1)%7];
                    if(i==1)m.Frustum(end,.18f,.637f,.355f,Gold,10);
                    else if(i==4&&s==1)m.Box(end,Vector3.one*.874f,Blue,Roll(45));
                    else m.Ball(end,Vector3.one*(i==5?.579f:1.085f),tint,default,8);
                }
            }
        }
    }
    static void Wind(HallMesh m,int i){
        if(i==0||i==4){
            for(int k=0;k<2;k++){
                Vector3 P(int j){
                    float r=i==0?.279f+j*.049f:1.154f;
                    return U*(.143f+j*.113f)+Spin(24*j+k*180)*Vector3.right*r;
                }
                for(int j=0;j<30;j++)m.Rod(P(j),P(j+1),.169f,Colors[i+k],5);
            }
        }else if(i==1){
            m.Cyl(U*1.94f,.073f,3.88f,Black);
            m.Tri(new(-1.848f,.383f,0),U*3.725f,U*.389f,Red);
            m.Tri(new(1.843f,.428f,0),new(.125f,3.061f,0),new(.125f,.437f,0),Gold);
        }else if(i==3){
            m.Cyl(U*3.387f,1.324f,.157f,Gold);
            for(int j=0;j<7;j++){
                var p=Spin(j*360f/7)*Vector3.right*1.03f;
                m.Rod(p+U*3.39f,p+U*2.47f,.033f,Black,4);
                m.Cyl(p+U*(1.246f+.129f*j),.13f,2.491f-.259f*j,Colors[j],7);
            }
        }else for(int j=0;j<11;j++){
            float h=2.197f+1.132f*Sin(j*.732f+i);
            float x=.312f*(j-5);
            if(i==2)m.Box(new(x,h*.5f,0),new(.297f,h,1.278f),j%2==0?Blue:Cyan);
            else{
                m.Rod(new(x,0,0),new(x,h,0),.053f,Black,5);
                m.Ball(new(x,h,0),Vector3.one*.342f,Colors[j%7],default,8);
            }
        }
    }
    static void Stem(HallMesh m,Vector3 tip,Vector3 bottom){
        m.Rod(bottom,tip,.066f,Green,6);
        for(int s=-1;s<=1;s+=2)
            m.Ball(Vector3.Lerp(bottom,tip,s==1?.45f:.61f)+Vector3.right*s*.311f,new(.345f,.945f,.214f),s>0?Green:Lime,Roll(-54*s),6);
    }
    static void Blossom(HallMesh m,Vector3 p,float r,int tint,Quaternion orient){
        for(int j=0;j<7;j++){
            var q=orient*Roll(j*360f/7);
            m.Ball(p+q*U*r*.622f,new(.543f*r,.916f*r,.345f*r),tint,q,8);
        }
        m.Ball(p,Vector3.one*r*.774f,Gold,default,8);
    }
    static void Flowers(HallMesh m,int i){
        if(i==3){
            m.Ball(U*1.642f,new(1.08f,3.294f,1.19f),Green);
            for(int s=-1;s<=1;s+=2){
                m.Ball(new(s*.72f,1.43f,0),new(1.108f,.655f,.69f),Lime);
                m.Ball(new(s*1.033f,1.992f,0),new(.679f,1.738f,.73f),Lime);
            }
            Blossom(m,U*3.381f,.519f,Pink,Quaternion.identity);
        }else if(i==4){
            for(int j=-1;j<=1;j++){
                float h=j==0?2.75f:1.378f-.32f*j;
                var p=new Vector3(1.104f*j,0,0);
                m.Frustum(p+U*(h*.5f),.411f,.23f,h,Paper,9);
                m.Frustum(p+U*h,.928f,.129f,.871f,Colors[j+1],12);
            }
        }else if(i==2){
            Stem(m,U*2.427f,default);
            for(int j=0;j<22;j++){
                var p=U*2.427f;var tip=p+Spin(j*137)*Roll(8*j)*U*1.189f;
                m.Rod(p,tip,.036f,Gold,4);
                m.Ball(tip,Vector3.one*.417f,Paper,default,6);
            }
        }else{
            Stem(m,U*2.44f,default);
            Blossom(m,U*2.44f,1.36f,i==0?Red:i==1?Purple:Pink,Quaternion.Euler(i==5?65:0,0,0));
            if(i==5)m.Ball(U*.48f,new(3,.348f,2.05f),Green);
        }
    }
}
