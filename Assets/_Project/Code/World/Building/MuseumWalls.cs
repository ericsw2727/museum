using UnityEngine;
using static MuseumPlan;
using Finish=HallMesh.Surface;

public sealed partial class MuseumCampus
{
    void Ceiling(int theme,int index){
        int accent=Accent[theme],dark=Dark[theme],pale=Pale[theme];
        bool night=theme==4||theme==6;
        B(new(0,7.63f,0),new(16,.22f,16),night?dark:Ivory);
        if(night){
            for(int j=0;j<63;j++){
                float x=Mathf.Repeat(j*5.13f,14)-7,z=Mathf.Repeat(j*3.4108f+j*j*.053f+index,14)-7;
                float r=j%7==0?.138f:.057f;
                Lit(new(x,7.47f,z),new(r,.073f,r),j%4==0?Glow:pale);
            }
        }else{
            m.Finish=theme<4?Finish.Light:Finish.Sky;
            B(new(0,7.44f,0),new(7.84f,.075f,7.84f),Ivory);
            m.Finish=Finish.Solid;
            for(int j=-2;j<=2;j++){
                B(new(j*1.94f,7.31f,0),new(.11f,.19f,7.91f),Gold);
                B(new(0,7.29f,j*1.94f),new(7.91f,.18f,.11f),Gold);
            }
        }
        for(int j=-1;j<=1;j+=2){
            B(new(j*4,7.14f,0),new(.25f,.35f,16),dark);
            B(new(0,7.16f,j*4),new(16,.38f,.25f),dark);
            Lit(new(j*4,6.95f,0),new(.12f,.04f,15));
            Lit(new(0,6.95f,j*4),new(15,.04f,.12f));
        }
        if(theme==0||theme==1){
            for(int i=0;i<10;i++){
                Wood(new(0,7.306f,4.23f+.358f*i),new(15.7f,.25f,.16f));
                Wood(new(0,7.306f,-4.23f-.358f*i),new(15.7f,.25f,.16f));
            }
        }else if(theme==5){
            for(int i=0;i<4;i++){
                float x=(i%2==0?-1:1)*(5+i/2);
                m.Rod(new(x,7.04f,-7.6f),new(x,7.04f,7.6f),.133f,i<2?accent:Gold);
            }
        }else{
            m.Ring(new(0,7.20f,0),2.43f,.085f,.14f,accent,theme==6?6:24);
            m.Finish=Finish.Light;
            m.Ring(new(0,7.11f,0),2.43f,.078f,.075f,Glow,theme==6?6:24);
            m.Finish=Finish.Solid;
        }
    }
    void RoomWall(int theme,int index,int n,int next){
        int accent=Accent[theme],dark=Dark[theme],pale=Pale[theme];
        int tint=theme switch{0=>0xf7dfb8,1=>0xf2e5c7,2=>0xa2d9e4,3=>0xd6ddae,4=>0x333862,5=>0xd0aa87,6=>0x346278,_=>0xffeede};
        int post=theme==0?0xad412c:theme==1?Walnut:dark;
        int rail=theme==0?0x148073:accent;
        if(next>=0){
            // 4.6m portals. Wall thickness belongs to the room, avoiding coplanar panels.
            Slab(new(0,5.96f,-.10f),new(16,3.16f,.20f),tint);
            for(int s=-1;s<=1;s+=2)
                Slab(new(5.15f*s,2.19f,-.10f),new(5.7f,4.38f,.20f),tint);
            B(new(0,4.53f,-.27f),new(5.38f,.34f,.29f),post);
            Lit(new(0,4.343f,-.31f),new(4.61f,.055f,.17f));
            int color=next==0?Ink:Dark[Theme(next)];
            B(new(0,5.136f,-.271f),new(4.82f,.978f,.18f),Gold);
            B(new(0,5.136f,-.374f),new(4.744f,.90f,.046f),color);
            Word(Sign(next),new(0,5.14f,-.415f),.394f,Glow);
            B(new(0,.007f,-.158f),new(4.59f,.014f,.316f),Gold);
        }else{
            Slab(new(0,3.77f,-.1f),new(16,7.54f,.2f),tint);
            Wood(new(0,3.23f,-.254f),new(4.82f,5.8f,.132f),dark);
            B(new(0,3.23f,-.342f),new(4.32f,5.42f,.059f),Gold);
            B(new(0,3.23f,-.389f),new(4.20f,5.31f,.047f),dark);
            Emblem(new(0,3.96f,-.46f),theme,1.26f,pale);
            Word(Wings[theme],new(0,1.965f,-.44f),.513f,Ivory);
            Word(Sign(2+theme*4+index),new(0,1.202f,-.44f),.277f,Glow);
        }
        B(new(0,6.72f,-.247f),new(16,1.38f,.17f),post);
        B(new(0,6.16f,-.365f),new(16,.22f,.157f),rail);
        B(new(0,6.047f,-.432f),new(16,.061f,.077f),Gold);
        Lit(new(0,7.23f,-.34f),new(15.7f,.072f,.06f));
        for(int s=-1;s<=1;s+=2){
            Wood(new(s*5.15f,.53f,-.24f),new(5.69f,1.06f,.16f),post);
            B(new(s*5.15f,.11f,-.31f),new(5.69f,.22f,.146f),dark);
            B(new(s*5.15f,1.06f,-.32f),new(5.69f,.073f,.09f),Gold);
            float x=s*2.49f;
            Slab(new(x,3,-.337f),new(.38f,6,.29f),post);
            B(new(x,.38f,-.37f),new(.52f,.76f,.43f),dark);
            B(new(x,.784f,-.37f),new(.51f,.077f,.43f),Gold);
            B(new(x,5.83f,-.37f),new(.67f,.40f,.51f),rail);
            B(new(x,5.63f,-.37f),new(.64f,.08f,.51f),Gold);
            if(theme==0||theme==1){
                for(int k=0;k<5;k++)B(new(s*(.7f+1.6f*k),6.83f,-.44f),new(.75f,.198f,.23f),k%2==0?rail:Gold);
                Wood(new(x,6.29f,-.44f),new(1.04f,.11f,.36f),rail);
            }
            if(s==1)Slab(new(7.547f,3.15f,-.453f),new(.51f,6.3f,.51f),post);
            WallArt(theme,index,n,s);
        }
    }
    static readonly Quaternion FaceOn=Quaternion.Euler(90,0,0);
    void WallArt(int t,int index,int wall,int side){
        float x=side*5.098f;
        Solid(new(x,2.5f,-.358f),new(4.19f,5,.32f));
        int a=Accent[t],d=Dark[t],p=Pale[t];
        int mode=(index+wall+(side>0?1:0))%3;
        if(t<=1){
            Wood(new(x,3.43f,-.244f),new(3.84f,3.93f,.107f),Walnut);
            Lit(new(x,3.43f,-.314f),new(3.58f,3.68f,.062f),mode==0?0xffdead:0xffefcf);
            for(int i=-3;i<=3;i++){
                B(new(x+i*.49f,3.43f,-.377f),new(.062f,3.77f,.074f),Oak);
                B(new(x,3.43f+i*.5f,-.377f),new(3.7f,.06f,.076f),Oak);
            }
            if(mode==1){
                B(new(x,3.594f,-.448f),new(1.22f,3.58f,.039f),a);
                B(new(x,2.085f,-.474f),new(1.22f,.083f,.018f),Gold);
                Emblem(new(x,3.66f,-.505f),t,.484f,Glow);
            }
        }else if(t==2||t==4){
            m.Cyl(new(x,3.41f,-.29f),1.89f,.16f,d,24,FaceOn);
            m.Cyl(new(x,3.41f,-.40f),1.72f,.09f,Gold,24,FaceOn);
            m.Cyl(new(x,3.41f,-.47f),1.63f,.06f,mode==1?d:a,24,FaceOn);
            Emblem(new(x,3.41f,-.539f),t,1.24f,mode==1?Glow:p);
        }else if(t==3){
            B(new(x,3.47f,-.292f),new(4.06f,4.26f,.124f),d);
            for(int i=-2;i<=2;i++){
                var q=new Vector3(x+i*.72f,1.46f,-.424f);
                float h=2.11f+.39f*((i+mode+6)%5);
                m.Rod(q,q+Vector3.up*h,.075f,Gold,6);
                for(int j=1;j<=3;j++){
                    var baseP=q+Vector3.up*(h*j/3-.57f);
                    float k=(i+j)%2==0?.39f:-.39f;
                    m.Tri(baseP,baseP+new Vector3(k,.59f,-.019f),baseP+new Vector3(k*.83f,.17f,-.075f),j==2?a:p);
                }
            }
        }else if(t==5){
            for(int j=0;j<5;j++){
                float off=x+(.7f*(j-2));
                m.Cyl(new(off,3.6f,-.34f),.147f,4.97f,j%2==0?a:Walnut,8);
                B(new(off,2.5f+mode*.7f,-.39f),new(.36f,.22f,.37f),Gold);
            }
            B(new(x,5.43f,-.375f),new(4,.177f,.36f),Deep);
        }else{
            for(int j=-1;j<=1;j++){
                int swatch=(j+mode+3)%3;
                float y=3.5f+.42f*(swatch-1);
                var pos=new Vector3(x+1.24f*j,y,-.33f);
                B(pos,new(1.16f,3.45f,.13f),t==6?d:Ivory);
                int color=swatch==0?a:swatch==1?Gold:t==6?p:0x276fcd;
                if(t==6){
                    m.Box(pos+Vector3.back*.132f,new(.60f,1.93f,.15f),color,Quaternion.Euler(0,0,-17));
                }else{
                    m.Cyl(pos+Vector3.back*.15f,.52f,.157f,color,20,FaceOn);
                    B(pos+new Vector3(.21f,-.62f,-.26f),new(.156f,1.19f,.12f),d);
                }
            }
        }
    }
    // Gold pictograms on door banners, end walls and the south rosette.
    void Emblem(Vector3 center,int theme,float r,int ink){
        Vector3 V(float x,float y,float z=0)=>center+new Vector3(x,y,z)*r;
        void L(float x,float y,float a,float b)=>m.Rod(V(x,y),V(a,b),.038f*r,ink,5);
        void Dot(float x,float y,float size)=>m.Cyl(V(x,y),size*r,.023f,ink,12,FaceOn);
        if(theme==0){
            L(-.91f,-.46f,.91f,-.46f);L(-.57f,.15f,-.57f,-.46f);L(.57f,.15f,.57f,-.46f);
            L(-.88f,.15f,.88f,.15f);L(-.88f,.15f,0,.63f);L(0,.63f,.88f,.15f);
            L(-.25f,.15f,-.25f,-.45f);L(.25f,.15f,.25f,-.45f);
        }else if(theme==1){
            L(-.41f,.54f,-.41f,-.44f);L(.57f,.76f,.57f,-.22f);L(-.41f,.54f,.57f,.76f);
            L(-.41f,.38f,.57f,.60f);Dot(-.58f,-.48f,.21f);Dot(.40f,-.27f,.21f);
        }else if(theme==2){
            L(0,-.19f,0,.82f);L(.07f,.7f,.63f,-.095f);L(.63f,-.095f,.07f,-.095f);
            L(-.1f,.47f,-.53f,-.1f);L(-.53f,-.1f,-.1f,-.1f);
            L(-.83f,-.25f,.83f,-.25f);L(.83f,-.25f,.53f,-.58f);
            L(-.83f,-.25f,-.53f,-.58f);L(-.53f,-.58f,.53f,-.58f);
        }else if(theme==3){
            L(-.57f,-.69f,.46f,.48f);L(-.37f,-.44f,-.44f,.13f);L(-.44f,.13f,-.14f,.51f);
            L(-.14f,.51f,.67f,.76f);L(.67f,.76f,.48f,-.03f);L(.48f,-.03f,.09f,-.394f);L(.09f,-.394f,-.37f,-.44f);
        }else if(theme==4||theme==5){
            Dot(0,0,.29f);
            for(int i=0;i<20;i++){
                float a=i*Mathf.PI*.1f,b=(i+1)*Mathf.PI*.1f;
                float y=theme==4?.51f:1;
                L(.93f*Mathf.Cos(a),y*.79f*Mathf.Sin(a+.6f),.93f*Mathf.Cos(b),y*.79f*Mathf.Sin(b+.6f));
                if(theme==5&&i%2==0)Dot(.8f*Mathf.Cos(a),.72f*Mathf.Sin(a+.6f),.134f);
            }
            if(theme==4)Dot(-.68f,.52f,.09f);
        }else if(theme==6){
            L(-.88f,.2f,-.52f,.59f);L(-.52f,.59f,.52f,.59f);L(.52f,.59f,.88f,.2f);L(-.88f,.2f,.88f,.2f);
            for(int s=-1;s<=1;s+=2){L(s*.88f,.2f,0,-.73f);L(s*.33f,.2f,0,-.73f);}
        }else{
            Dot(-.36f,.37f,.343f);L(.37f,.68f,.37f,-.55f);L(-.69f,-.22f,.64f,-.22f);L(-.42f,-.68f,.51f,.42f);
        }
    }
}
