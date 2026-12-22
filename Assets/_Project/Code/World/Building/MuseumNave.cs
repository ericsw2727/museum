using UnityEngine;
using static MuseumPlan;
using Finish=HallMesh.Surface;

// Skylit central spine. All open archways are at the actual gallery cell centres.
public sealed partial class MuseumCampus
{
    void Nave(int row){
        Vector3 c=new(0,0,First-(row+.5f)*Cell);
        Start(row<0?"북쪽 로비":"대회랑 "+(row+1));
        m.Frame(c);
        StoneFloor(18,0xf2dabe);
        m.Finish=Finish.Sky;
        B(new(0,15.45f,0),new(18,.31f,16),Ivory);
        m.Finish=Finish.Solid;
        for(int s=-1;s<=1;s+=2){
            int theme=Wing(s,Mathf.Max(0,row));
            int accent=row<0?Ink:Accent[theme];
            B(new(s*6.93f,14.87f,0),new(4.2f,1.12f,16),Ivory);
            for(int j=0;j<4;j++)
                B(new(s*(1.54f*j+.68f),15.07f,0),new(.107f,.31f,16),Walnut);
            B(new(s*7.34f,7.565f,0),new(3.38f,.47f,16),Stone);
            Wood(new(s*5.69f,7.47f,0),new(.22f,.41f,16),Walnut);
            Lit(new(s*5.68f,7.266f,0),new(.126f,.11f,16));
            B(new(s*3.66f,.006f,0),new(.22f,.012f,16),accent);
            B(new(s*3.43f,.006f,0),new(.061f,.012f,16),Gold);
            B(new(s*6.84f,.006f,0),new(.16f,.012f,16),Walnut);
            for(int i=0;i<4;i++)m.Box(new(s*3.66f,.016f,-6+4*i),new(.25f,.014f,.25f),Gold,Quaternion.Euler(0,45,0));
        }
        for(int j=0;j<8;j++)B(new(0,14.97f,-7+2*j),new(10.54f,.286f,.13f),Oak);
        Medallion(row<0?Ink:Dark[Wing(1,row)],row<0?Mint:Accent[Wing(-1,row)]);
        if(row==0||row==2||row==5)Orrery(row);
        for(int s=-1;s<=1;s+=2){
            int theme=Wing(s,Mathf.Max(0,row));
            m.Frame(c+Vector3.right*s*9,s*90);
            if(row<0)continue;
            WingFace(s,row,theme,0);
            m.Frame(c+new Vector3(s*6.89f,0,4.689f),90*s);
            if(row%2==0||row<0)Bench(row<0?Ink:Accent[theme]);
            else Planter(default,Mint);
            m.Frame(c+new Vector3(s*6.89f,0,-4.61f));
            Planter(default,0x95c948);
        }
        m.Frame(c+Vector3.back*8);
        Arcade();
        if(row==Rows-1){
            m.Frame(c+Vector3.back*8,180);
            EndWall();
        }
        if(row<0){
            m.Frame(c+Vector3.forward*8);
            NorthLink();
        }
        Bake(c);
        Start("2층 회랑 "+(row+1));
        c.y=Upper;
        for(int s=-1;s<=1;s+=2){
            m.Frame(c);
            Solid(new(s*7.34f,-.17f,0),new(3.38f,.34f,16));
            B(new(s*6.08f,.012f,0),new(.08f,.024f,16),Gold);
            if(row>=0){
                m.Frame(c+Vector3.right*s*HalfNave,s*90);
                WingFace(s,row,Wing(s,row,1),1);
            }
        }
        Bake(c);
    }
    void Medallion(int a,int b){
        m.Cyl(new(0,.006f,0),2.29f,.012f,a,40);
        m.Cyl(new(0,.016f,0),2.11f,.01f,Gold,40);
        m.Cyl(new(0,.027f,0),2.038f,.013f,Ivory,40);
        for(int j=0;j<16;j++){
            float radius=j%2==0?1.97f:1.28f;
            var q=Quaternion.Euler(0,j*22.5f,0);
            var tip=q*new Vector3(0,.037f,radius);
            var baseP=q*new Vector3(0,.037f,.20f);
            var x=q*new Vector3(.208f,.037f,.76f);
            var y=q*new Vector3(-.208f,.037f,.76f);
            m.Tri(baseP,y,tip,a);m.Tri(baseP,tip,x,b);
        }
        m.Cyl(new(0,.043f,0),.49f,.012f,Gold,16);
        m.Cyl(new(0,.052f,0),.333f,.012f,b,16);
    }
    void Orrery(int seed){
        Vector3 f=new(0,8.92f,0);
        m.Rod(f,new(0,15.1f,0),.035f,Gold);
        m.Ball(f,Vector3.one*2.13f,0xf69635,default,20);
        m.Ring(f,1.51f,.076f,.205f,Ink,32,Quaternion.Euler(21,0,3));
        m.Ring(f,2.346f,.078f,.113f,Gold,40,Quaternion.Euler(59,14,31));
        m.Ring(f,2.94f,.072f,.12f,Gold,48,Quaternion.Euler(19,17,-51));
        m.Finish=Finish.Light;
        m.Ring(f,2.68f,.112f,.145f,Glow,40,Quaternion.Euler(-24,0,12));
        m.Finish=Finish.Solid;
        for(int i=0;i<9;i++){
            float a=(i*40+seed*17)*Mathf.Deg2Rad;
            var pt=f+new Vector3(Mathf.Cos(a)*3.66f,-1.10f+Mathf.Sin(a*3+seed)*1.45f,Mathf.Sin(a)*3.66f);
            m.Rod(pt,new(pt.x,15.1f,pt.z),.012f,Walnut,5);
            var color=i%3==0?0xe55c3b:i%3==1?Gold:0x0f9990;
            m.Ball(pt,Vector3.one*(i%3==0?.87f:.56f),color,default,10);
            if(i%3==0)m.Ring(pt,.64f,.12f,.04f,Gold,16,Quaternion.Euler(10,i*40,23));
        }
    }
    void Arcade(){
        for(int s=-1;s<=1;s+=2){
            Slab(new(s*7.18f,.34f,0),new(1.56f,.68f,1.55f),Walnut);
            B(new(s*7.18f,.71f,0),new(1.46f,.10f,1.50f),Gold);
            Slab(new(s*7.18f,4.28f,0),new(1.12f,7.03f,1.15f),Ivory);
            for(int k=-2;k<=2;k++)
                Wood(new(s*6.589f,4.03f,k*.22f),new(.091f,6.55f,.064f));
            for(int k=0;k<4;k++)
                B(new(s*7.18f,6.55f+.233f*k,0),new(1.25f+k*.254f,.244f,1.26f+k*.213f),k==2?Gold:Ink);
            Wood(new(s*7.03f,13.52f,0),new(.41f,2.5f,.58f));
        }
        Vector3 Pt(float angle,float radius,float z)=>new(Mathf.Cos(angle)*radius,11.02f+Mathf.Sin(angle)*radius*.452f,z);
        for(int k=0;k<24;k++){
            float a=k*Mathf.PI/24,b=(k+1)*Mathf.PI/24;
            Vector3 A=Pt(a,6.27f,0),B2=Pt(b,6.27f,0);
            var q=Quaternion.FromToRotation(Vector3.right,B2-A);
            m.Box((A+B2)/2,new((A-B2).magnitude+.095f,.479f,.584f),Oak,q);
            m.Box((A+B2)/2-q*Vector3.up*.208f,new((A-B2).magnitude+.09f,.086f,.619f),Gold,q);
        }
        B(new(0,14.16f,0),new(17.6f,.47f,.421f),Walnut);
        for(int i=-5;i<=5;i++){
            float h=2.95f-Mathf.Sqrt(1-i*i/39.31f)*2.76f;
            B(new(i,14.08f-h*.5f,0),new(.087f,h,.184f),Gold);
        }
    }
    void NorthLink(){
        // The old display room owns the lower jambs. The nave caps both ends.
        for(int s=-1;s<=1;s+=2){
            Slab(new(s*7.97f,3,0),new(2.12f,6,.36f),Ivory);
            Wood(new(s*4.72f,2.8f,-.286f),new(4.99f,5.6f,.26f));
            for(int j=0;j<12;j++)
                B(new(s*(2.71f+.38f*j),2.73f,-.463f),new(.087f,5.45f,.122f),Walnut);
            Slab(new(s*2.26f,1.885f,-.23f),new(.38f,3.77f,.61f),Ink);
            B(new(s*2.26f,1.853f,-.557f),new(.052f,3.7f,.045f),Gold);
        }
        Slab(new(0,10.5f,-.04f),new(18,10f,.34f),Ivory);
        B(new(0,4.62f,-.33f),new(5.38f,1.831f,.45f),Ink);
        Lit(new(0,3.72f,-.572f),new(5.42f,.084f,.054f));
        Word("01    유물 복원실",new(0,4.54f,-.58f),.501f,Glow);
        B(new(0,7.103f,-.39f),new(17.92f,2.92f,.36f),Ink);
        B(new(0,5.76f,-.594f),new(17.93f,.076f,.08f),Gold);
        Word("국 립 중 앙 박 물 관",new(0,7.113f,-.61f),.964f,Ivory);
        for(int s=-1;s<=1;s+=2)Emblem(new(s*5.91f,7.126f,-.626f),0,.98f,Gold);
    }
    void WingFace(int side,int row,int theme,int level){
        int a=Accent[theme],d=Dark[theme];
        int id=Id(side,row,level);
        for(int s=-1;s<=1;s+=2){
            Slab(new(5.17f*s,2.19f,-.105f),new(5.66f,4.38f,.205f),Ivory);
            Wood(new(5.15f*s,.69f,-.222f),new(5.66f,1.38f,.11f),Oak);
            for(int j=0;j<10;j++)Wood(new((3.22f+.44f*j)*s,3.92f,-.232f),new(.228f,4.96f,.12f));
            Solid(new(5.19f*s,2.6f,-.36f),new(2.84f,5.2f,.29f));
            B(new(5.19f*s,3.632f,-.329f),new(2.84f,3.99f,.196f),d);
            B(new(5.19f*s,3.632f,-.45f),new(2.693f,3.85f,.087f),a);
            Emblem(new(5.19f*s,3.89f,-.54f),theme,1.08f,Glow);
            Word((level+1)+"F    "+id.ToString("00"),new(5.19f*s,2.307f,-.54f),.377f,Glow);
            Slab(new(2.62f*s,3.09f,-.36f),new(.59f,6.18f,.72f),d);
            B(new(2.62f*s,3.09f,-.74f),new(.118f,6.18f,.052f),Gold);
        }
        Slab(new(0,5.885f,-.105f),new(16,3.01f,.205f),Ivory);
        B(new(0,5.374f,-.41f),new(6.53f,1.994f,.68f),d);
        Word(Title(id),new(0,5.654f,-.791f),.522f,Ivory);
        Word(Wings[theme]+"    ·    "+(level+1)+"F",new(0,4.853f,-.791f),.29f,Glow);
        Lit(new(0,4.37f,-.73f),new(6.36f,.067f,.094f));
        B(new(0,6.43f,-.537f),new(6.97f,.22f,.647f),Gold);
        if(level==1)return;
        // A two-sided flag perpendicular to the corridor is legible in either direction.
        m.Frame(new(side*5.29f,0,First-Cell*row-1.06f),180);
        B(new(0,7.31f,0),new(2.88f,.154f,.183f),Gold);
        B(new(0,5.163f,0),new(2.58f,4.19f,.073f),a);
        B(new(0,3.115f,0),new(2.58f,.137f,.082f),Gold);
        for(int k=-1;k<=1;k+=2){
            B(new(k*1.194f,5.14f,0),new(.037f,4.08f,.098f),Gold);
            B(new(k*1.034f,8.057f,0),new(.033f,1.39f,.041f),Gold);
            Emblem(new(0,5.944f,k*.082f),theme,.93f,Glow);
            Word(Title(id),new(0,4.591f,k*.089f),.302f,Ivory,k==1?180:0);
            Word((level+1)+"F    "+id.ToString("00"),new(0,3.822f,k*.089f),.28f,Glow,k==1?180:0);
        }
    }
    void EndWall(){
        Slab(new(0,7.65f,0),new(18,15.3f,.31f),Walnut);
        Solid(new(0,1.8f,-.65f),new(12.72f,3.6f,.84f));
        B(new(0,5.33f,-.25f),new(13,10.54f,.25f),Gold);
        B(new(0,5.32f,-.39f),new(12.81f,10.32f,.068f),Ink);
        m.Cyl(new(0,6.7f,-.47f),2.26f,.062f,Gold,40,FaceOn);
        m.Cyl(new(0,6.7f,-.52f),2.13f,.053f,0xf26636,40,FaceOn);
        for(int k=0;k<3;k++)for(int j=-2;j<=2;j++){
            int color=k==0?0x327c78:k==1?0x4daca0:0x9fd0b2;
            float z=-.59f-.11f*k-j*.013f;
            float x=2.133f*j,h=(k==0?6.26f:k==1?4.591f:2.81f)+Mathf.Sin(2*j+k)*.71f;
            m.Tri(new(x-2.13f,1,z),new(x,h,z),new(x+2.13f,1,z),color);
        }
        B(new(0,1.25f,-.98f),new(12.7f,1.89f,.17f),Ink);
        Word("중 앙 대 회 랑",new(0,1.31f,-1.094f),.58f,Glow);
        for(int s=-1;s<=1;s+=2)Planter(new(4.31f*s,0,-1.84f),Mint);
    }
}
