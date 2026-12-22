using UnityEngine;
using static UnityEngine.Mathf;

// Each case is authored in local plinth coordinates. The museum applies the
// cabinet scale once to the six smaller specimens and their display mounts.
public static class NatureCollection
{
    public static readonly string[] Names={
        "혹등고래","바다거북","나비고기","흰동가리","불가사리","가오리","달해파리","바다숲",
        "범선","등대섬","닻과 사슬","구명환","선종","나침반","조타륜","망원경",
        "잠수정","대왕오징어","초롱아귀","꼴뚜기","빛해파리","열수 분출공","잠수구","관벌레",
        "앵무조개","산호초","진주조개","가리비","부채산호","말미잘","관산호","소라",
        "천년고목","버섯숲","솔방울","도토리","고사리","꾀꼬리버섯","가문비나무","부엉이",
        "야생화","호랑나비","튤립","데이지","해바라기","꿀벌","잠자리","무당벌레",
        "공룡 골격","고대 화석","송곳니","공룡알","발톱","넓적다리뼈","암모나이트","삼엽충",
        "황제펭귄","북극곰","물범","북극토끼","아기펭귄","빙산","눈 결정","범고래"
    };

    const int Milk=0xfff4d9, White=0xf8ffff, Gold=0xffb73c, Ink=0x172c43,
        Sea=0x167e92, Sky=0x87dbea, Red=0xf04c36, Coral=0xff8265, Pink=0xf6a1ce,
        Jade=0x248d73, Green=0x8ecb4f, Pine=0x175448, Sand=0xdfac69,
        Oak=0x9e5527, Rock=0x586379, Blue=0x254579, Brown=0x6a372c, Ice=0xc6f6ff;
    static readonly Quaternion Front=Quaternion.Euler(-90,0,0);
    static readonly int[] Sides={-1,1};
    static readonly int[] Hero={0,-1,1,2,3,5,4,-2,6,8,7,9,10,11,-3,-4};
    static Quaternion Z(float angle)=>Quaternion.Euler(0,0,angle);
    static Vector3 Rad(float a)=>new(Cos(a),0,Sin(a));
    static Vector3 Dial(float a)=>new(Sin(a),Cos(a),0);
    static Vector3 V(float x,float y,float z=0)=>new(x,y,z);
    static void Ball(HallMesh m,Vector3 p,Vector3 size,int col,float roll=0,int count=8)
        =>m.Ball(p,size,col,Z(roll),count);
    static void Taper(HallMesh m,Vector3 a,Vector3 b,float w,float v,int c,int n=8)
        =>m.Frustum((a+b)*.5f,w,v,(b-a).magnitude,c,n,Quaternion.FromToRotation(Vector3.up,b-a));
    static void Eye(HallMesh m,Vector3 p,float r=.12f){
        Ball(m,p,V(r*2,r*2,r),Ink);
        Ball(m,p+V(-.29f,.35f,-.42f)*r,Vector3.one*(.54f*r),White,0,6);
    }
    static void Pin(HallMesh m,float h=1.5f){
        m.Cyl(V(0,.06f),.54f,.12f,Ink,10);
        m.Cyl(V(0,.14f),.42f,.06f,Gold,10);
        m.Rod(V(0,.13f),V(0,h),.075f,Gold);
    }
    static void Rocks(HallMesh m,int col=Rock){
        for(int i=0;i<5;i++){
            var p=Rad(i*1.2566f);
            Ball(m,V(0,.32f)+p*.69f,V(1.48f,.73f,1.37f),i%2==0?col:col==Rock?0x75869b:Ice,0,7);
        }
    }

    public static void Build(HallMesh m,int theme,int slot){
        int t=theme-8;
        if(slot<2){
            int i=Hero[t*2+slot];
            if(i==-1)Turtle(m);
            else if(i==-2)Reef(m);
            else if(i==-3)Penguin(m,false);
            else if(i==-4)Bear(m);
            else NatureHalls.Build(m,2+i/6,i%6);
            return;
        }
        int k=slot-2;
        switch(t){
            case 0: Lagoon(m,k);break;
            case 1: Sailing(m,k);break;
            case 2: Deep(m,k);break;
            case 3: Shells(m,k);break;
            case 4: Forest(m,k);break;
            case 5: Garden(m,k);break;
            case 6: Fossil(m,k);break;
            case 7: Arctic(m,k);break;
        }
    }

    static void Turtle(HallMesh m){
        Rocks(m);
        for(int j=0;j<7;j++){
            float a=j*2.4f;
            var p=Rad(a)*.59f+V(0,.39f);
            Taper(m,p,p+V(.29f*Sin(a),1.36f+j*.096f,.1f),.16f,.053f,j%2==0?Green:Jade);
        }
        var q=Quaternion.Euler(50,0,0);
        Vector3 P(float x,float y,float z)=>V(0,2.25f)+q*V(x,y,z);
        m.Ball(P(0,.06f,0),V(2.45f,1.05f,2.94f),Pine,q,18);
        m.Ball(P(0,-.17f,0),V(2.39f,.66f,2.91f),0xffdb83,q,16);
        for(int i=0;i<8;i++){
            float a=i*PI/4;
            m.Ball(P(.8f*Cos(a),.4f,.96f*Sin(a)),V(.69f,.26f,.82f),i%2==0?Jade:0x4eaa67,q,8);
        }
        m.Ball(P(0,.55f,0),V(1.09f,.3f,1.39f),Green,q,10);
        for(int j=-1;j<=1;j++){
            m.Ball(P(0,-.477f,j*.73f),V(1.28f,.095f,.7f),Milk,q,10);
        }
        foreach(int s in Sides){
            m.Ball(P(1.44f*s,0,-.44f),V(1.38f,.25f,.61f),Jade,q*Quaternion.Euler(0,s*23,0),12);
            m.Ball(P(.93f*s,0,.99f),V(.56f,.26f,1.14f),Jade,q*Quaternion.Euler(0,31*s,0),10);
            for(int j=0;j<3;j++)
                m.Ball(P(s*(1.22f+.22f*j),-.124f,-.29f-.12f*j),V(.13f,.04f,.127f),Green,q,6);
        }
        Ball(m,V(0,3.58f,-.98f),V(1.13f,1.02f,1.04f),0x68ba5e,0,14);
        Ball(m,V(0,3.38f,-1.19f),V(.94f,.57f,.78f),Milk,0,12);
        for(int s=-1;s<=1;s+=2){
            Eye(m,V(.32f*s,3.71f,-1.382f),.112f);
            m.Rod(V(0,3.37f,-1.584f),V(.214f*s,3.408f,-1.541f),.019f,Ink);
        }
    }

    static void Branch(HallMesh m,Vector3 p,float len,float tilt,int col,int depth){
        var tip=p+V(Sin(tilt),Cos(tilt),.094f)*len;
        Taper(m,p,tip,len*.182f,len*.115f,col,6);
        Ball(m,tip,Vector3.one*len*.26f,depth==0?Gold:col,0,6);
        if(depth==0)return;
        Branch(m,tip,len*.762f,tilt-.53f,col,depth-1);
        Branch(m,tip,len*.8f,tilt+.43f,col,depth-1);
    }
    static void Reef(HallMesh m){
        Rocks(m);
        Branch(m,V(-.14f,.51f,.25f),1.18f,-.058f,Red,3);
        Branch(m,V(.59f,.44f,-.28f),.811f,.22f,Pink,2);
        Branch(m,V(-.57f,.41f,-.42f),.804f,-.31f,0xff8b28,2);
        for(int i=0;i<7;i++){
            var p=V(.35f+i*.172f,.33f,-.92f+.042f*i);
            float h=.39f+(i%3)*.24f;
            Taper(m,p,p+Vector3.up*h,.14f,.21f,0x8853cc);
            m.Cyl(p+Vector3.up*(h+.01f),.13f,.025f,Blue,8);
        }
        Ball(m,V(-.45f,.66f,-.86f),V(.86f,.55f,.67f),Sky,0,12);
    }

    static void Penguin(HallMesh m,bool chick){
        int back=chick?Rock:Ink;
        float h=chick?2.60f:3.46f;
        foreach(int s in Sides){
            Ball(m,V(s*.511f,.16f,-.29f),V(.84f,.32f,1.22f),Gold,0,12);
            Ball(m,V(s*1.091f,h*.57f),V(.427f,h*.61f,.56f),back,s*(chick?38:28),12);
        }
        Ball(m,V(0,h*.52f),V(2.35f,h*.98f,1.96f),back,0,18);
        Ball(m,V(0,h*.475f,-.46f),V(1.96f,h*.77f,1.33f),White,0,14);
        Ball(m,V(0,h),V(chick?2.15f:1.82f,1.68f,1.78f),Ink,0,16);
        foreach(int s in Sides){
            Ball(m,V(s*.362f,h,-.603f),V(.885f,1.117f,.553f),White,0,10);
            if(!chick)Ball(m,V(s*.802f,h-.272f,-.23f),V(.289f,.846f,.469f),Gold,s*14,10);
            Eye(m,V(s*.357f,h+.077f,-.88f),.158f);
        }
        Taper(m,V(0,h-.15f,-.83f),V(0,h-.23f,-1.415f),.306f,.04f,Gold,7);
    }
    static void Bear(HallMesh m){
        Ball(m,V(0,1.56f,.17f),V(2.93f,3.06f,2.55f),0xe5f5fa,0,16);
        Ball(m,V(0,2.996f,-.25f),V(2.52f,2.134f,2.17f),White,0,16);
        for(int s=-1;s<=1;s+=2){
            Ball(m,V(s*.96f,3.824f,-.26f),V(.76f,.81f,.62f),White,0,12);
            Ball(m,V(s*.96f,3.826f,-.477f),V(.46f,.53f,.226f),0x92b3ca,0,10);
            Eye(m,V(s*.508f,3.133f,-1.226f),.149f);
            Ball(m,V(s*1.077f,1.69f,-.50f),V(.88f,1.82f,.92f),White,s*14,12);
            Ball(m,V(s*.925f,.51f,-.758f),V(1.17f,1.02f,1.25f),White,0,12);
            Ball(m,V(s*.925f,.411f,-1.32f),V(.619f,.50f,.153f),0x6993a5,0,10);
            for(int j=-1;j<=1;j++)Ball(m,V(s*.925f+.232f*j,.71f,-1.286f),V(.166f,.162f,.109f),Ink);
        }
        Ball(m,V(0,2.809f,-1.143f),V(1.42f,.919f,1.046f),0xebf8fd,0,14);
        Ball(m,V(0,2.989f,-1.62f),V(.57f,.32f,.264f),Ink,0,10);
        foreach(int s in Sides)m.Rod(V(0,2.771f,-1.672f),V(s*.23f,2.698f,-1.612f),.025f,Ink);
    }

    static void Fish(HallMesh m,int k){
        Pin(m,2);
        int col=k==0?Gold:k==1?0xff6721:k==2?0x462f62:Ink;
        var p=V(-.32f,1.85f);
        float h=k==0?2.37f:k==1?1.66f:1.97f;
        Ball(m,p,V(3,h,1.28f),col,0,12);
        foreach(int s in Sides)
            Ball(m,V(1.49f,1.85f+s*.32f),V(.71f,1.57f,.36f),col,-s*31);
        if(k<2){
            for(int i=0;i<3;i++){
                float f=i-1;
                float width=(i==1?1:.845f);
                Ball(m,p+V(.827f*f,0),V(.37f,h*width+.065f,width*1.32f),k==0?Ink:Milk,0,10);
            }
            m.Tri(V(-.39f,2.39f),V(.71f,3.43f),V(.69f,2.16f),col);
            Ball(m,V(.19f,1.64f,-.60f),V(.89f,.37f,.29f),k==0?Gold:Red,-27);
        }else if(k==2){
            m.Rod(V(-.1f,2.48f),V(-.24f,3.69f),.084f,Blue);
            m.Rod(V(-.24f,3.69f),V(-1.56f,3.34f),.082f,Blue);
            Ball(m,V(-1.56f,3.29f),Vector3.one*.61f,0x9dffe6);
            Ball(m,V(-1.27f,1.42f,-.214f),V(1.13f,.69f,.79f),Ink);
            for(int i=0;i<4;i++)Taper(m,V(-1.66f+i*.23f,1.48f,-.59f),V(-1.67f+i*.23f,1.14f,-.59f),.089f,0,Milk);
        }else{
            Taper(m,V(-.22f,2.49f),V(.32f,3.84f),.48f,0,Ink);
            Ball(m,V(-.22f,1.32f,-.26f),V(2.55f,1.064f,.77f),Milk,0,10);
            Ball(m,V(-.84f,2.183f,-.55f),V(.739f,.314f,.277f),White,19);
        }
        Eye(m,V(-1.27f,2.031f,-.514f),.133f);
    }
    static void Star(HallMesh m,int points,int col){
        Pin(m,2);
        var p=V(0,2);
        for(int j=0;j<points;j++){
            var q=Dial(2*PI*j/points);
            var b=p+q*.31f;
            if(points==5){
                Taper(m,b,p+q*1.83f,.616f,.093f,col,7);
                for(int i=0;i<3;i++)
                    Ball(m,p+q*(.63f+i*.353f)+Vector3.back*(.50f-i*.114f),Vector3.one*.18f,Gold,0,6);
            }else{
                m.Rod(p,p+q*1.77f,.094f,col,6);
                foreach(int s in Sides)
                    for(int k=0;k<2;k++)
                        m.Rod(p+q*(.64f+k*.49f),p+q*(.64f+k*.49f)+Z(45*s)*q*.584f,.073f,Sea,6);
            }
        }
        Ball(m,p,V(1.48f,1.48f,1.28f),points==5?col:Sky,0,10);
    }
    static void Jelly(HallMesh m,int c){
        Pin(m,2.4f);
        Ball(m,V(0,2.66f),V(3.15f,2.19f,2.83f),c,0,12);
        for(int i=0;i<8;i++){
            var p=Rad(i*PI/4)*1.09f+V(0,2.13f);
            Ball(m,p,V(.84f,.71f,.84f),i%2==0?Milk:c);
            for(int j=0;j<3;j++){
                var q=p+V(.226f*Cos(i+j*3),-.54f);
                m.Rod(p,q,.09f,c,6);p=q;
            }
        }
    }
    static void Lagoon(HallMesh m,int k){
        if(k<2){Fish(m,k);return;}
        if(k==2){Star(m,5,Red);return;}
        if(k==4){Jelly(m,Pink);return;}
        if(k==3){
            Pin(m,2);
            Ball(m,V(0,2),V(1.65f,2.08f,.75f),Sea);
            foreach(int s in Sides){
                m.Tri(V(0,3),V(2*s,2.66f),V(.31f*s,1.18f),Sky);
                m.Tri(V(0,3),V(s*.96f,3.5f),V(.52f*s,2.46f),Sea);
                Eye(m,V(.32f*s,2.42f,-.31f));
            }
            m.Rod(V(0,1.22f),V(.71f,.16f),.072f,Sea);
        }else{
            Rocks(m);
            for(int i=-3;i<=3;i++){
                var p=V(.24f*i,.46f,.31f*Sin(i));
                for(int j=0;j<4;j++){
                    var q=p+V(.272f*Sin(i+j*2)+.043f*i,.81f-.117f*Abs(i));
                    Taper(m,p,q,.208f,j<3?.211f:.02f,i%2==0?Jade:Green,5);p=q;
                }
            }
        }
    }

    static void Sailing(HallMesh m,int k){
        var c=V(0,1.99f);
        Pin(m,2);
        if(k==0){
            m.Ring(V(0,3.52f),.396f,.153f,.21f,Gold,12,Front);
            m.Rod(V(0,3.2f),V(0,.43f),.21f,Ink);
            m.Rod(V(-1.17f,2.79f),V(1.17f,2.79f),.17f,Ink);
            foreach(int s in Sides){
                m.Rod(V(0,.43f),V(1.23f*s,.92f),.172f,Ink);
                Taper(m,V(s*1.23f,.86f),V(1.54f*s,1.78f),.38f,0,Ink);
            }
        }else if(k==1||k==4){
            m.Ring(c,1.288f,k==1?.73f:.182f,k==1?.57f:.22f,k==1?White:Oak,24,Front);
            for(int i=0;i<8;i++){
                var d=Dial(i*PI/4);
                if(k==1){
                    if(i%2==0)m.Box(c+d*1.281f,V(.69f,.771f,.607f),Red,Z(-45*i));
                }else{
                    m.Rod(c,c+d*1.83f,.086f,Oak,6);
                    Ball(m,c+d*1.77f,V(.23f,.35f,.23f),Gold,-45*i,6);
                }
            }
            if(k==4)m.Cyl(c,.445f,.416f,Gold,10,Front);
        }else if(k==2){
            m.Frustum(V(0,1.19f),1.6f,1.064f,.565f,Gold);
            m.Frustum(V(0,2),1.12f,.86f,1.37f,Gold);
            Ball(m,V(0,2.526f),V(1.73f,1.14f,1.73f),Gold);
            m.Ring(V(0,3.16f),.365f,.18f,.22f,Oak,12,Front);
            m.Cyl(V(0,.986f),1.63f,.152f,Oak);
            Ball(m,V(0,.88f),Vector3.one*.63f,Brown);
        }else if(k==3){
            m.Cyl(c,1.72f,.43f,Gold,20,Front);
            m.Cyl(c+Vector3.back*.22f,1.52f,.09f,Ink,20,Front);
            for(int j=0;j<16;j++){
                var d=Dial(j*PI/8);
                m.Rod(c+1.426f*d+V(0,0,-.31f),c+1.196f*d+V(0,0,-.31f),.047f,Milk,5);
            }
            var p=c+V(0,0,-.36f);
            foreach(int s in Sides)m.Tri(p+V(.288f,-.089f),p+V(-.288f,.089f),p+V(.51f*s,1.28f*s),s==1?Red:White);
            Ball(m,p,Vector3.one*.42f,Gold);
        }else{
            for(int j=0;j<3;j++){
                var d=Rad(j*2*PI/3);
                m.Rod(d*1.3f+V(0,.07f),V(0,2.07f),.111f,Oak);
            }
            var delta=V(.91f,.47f,-.27f);
            for(int j=0;j<4;j++){
                Vector3 a=c+delta*(j*.82f-1.64f),b=a+.84f*delta;
                m.Rod(a,b,.267f+.105f*j,j%2==0?Gold:Oak);
                m.Rod(b,b+.115f*delta,.308f+.105f*j,Gold);
            }
            m.Rod(c+delta*1.744f,c+delta*1.763f,.475f,Ink);
        }
    }

    static void Deep(HallMesh m,int k){
        if(k==0){Fish(m,2);return;}
        if(k==2){Jelly(m,Sky);return;}
        if(k==1){
            Pin(m,2);
            Ball(m,V(0,2.44f),V(1.91f,2.85f,1.73f),Pink);
            foreach(int s in Sides){
                m.Tri(V(0,3.94f),V(1.58f*s,2.47f),V(0,2.53f),Coral);
                Eye(m,V(.43f*s,1.93f,-.73f),.186f);
            }
            for(int j=0;j<8;j++)
                Taper(m,V(0,1.64f)+.42f*Rad(.785f*j),V(0,.38f)+1.36f*Rad(.785f*j),.208f,.068f,Coral);
        }else if(k==4){
            Pin(m,1.76f);
            Ball(m,V(0,1.7f),Vector3.one*3.12f,Gold,0,12);
            m.Cyl(V(0,3.205f),.66f,.32f,Ink,12);
            m.Cyl(V(0,1.71f,-1.392f),.91f,.31f,Oak,12,Front);
            m.Cyl(V(0,1.71f,-1.575f),.708f,.19f,Blue,12,Front);
            m.Ring(V(0,3.456f),.4f,.21f,.266f,Gold,10,Front);
            foreach(int s in Sides)Ball(m,V(1.12f*s,2.33f,-.83f),Vector3.one*.62f,Ice);
        }else Tubes(m,k==3?Rock:Milk);
    }
    static void Tubes(HallMesh m,int color){
        Rocks(m);
        for(int j=0;j<8;j++){
            var d=Rad(j*2.4f);
            var tip=d*(j<3?.51f:1.14f)+V(0,3.21f-.23f*j);
            Taper(m,.43f*d+V(0,.41f),tip,.37f,.27f,color,7);
            m.Cyl(tip,.215f,.11f,color==Milk?Red:Ink,7);
            if(color==Milk)Ball(m,tip+V(0,.25f),V(.45f,.85f,.48f),Red);
            if(color==Rock&&j<4)Ball(m,tip+V(0,.637f),V(.52f,.81f,.5f),0x8a959c,0,6);
        }
    }

    static void Spiral(HallMesh m,int color){
        Pin(m,2);
        var p=V(0,1.88f);
        for(int i=1;i<=36;i++){
            float a=.345f*i;
            var q=V(0,1.88f)+Dial(a)*(.041f*i);
            Taper(m,p,q,.02f+.012f*(i-1),.02f+.012f*i,i%4==0?Milk:color,7);
            p=q;
        }
    }
    static void Shells(HallMesh m,int k){
        if(k<2){
            Pin(m);
            for(int j=-5;j<=5;j++){
                var d=Dial(j*.243f);
                var p=V(0,.542f)+d*1.69f;
                Ball(m,p,V(.657f,3.286f,.768f),j%2==0?Coral:Pink,-j*13.91f);
            }
            if(k==0){
                Ball(m,V(0,.86f,-.55f),V(3.219f,1.19f,2.47f),Pink);
                Ball(m,V(0,1.64f,-.94f),Vector3.one*1.455f,White,0,12);
            }
        }else if(k==2){
            Rocks(m);Branch(m,V(0,.29f),1.13f,0,Coral,3);
        }else if(k==3){
            m.Frustum(V(0,.85f),1.06f,1.3f,1.7f,Red,12);
            for(int j=0;j<14;j++){
                var d=Rad(j*2.4f);
                var p=V(0,2.68f+.389f*Sin(j))+d*1.57f;
                m.Rod(V(0,1.51f)+d*.95f,p,.16f,Pink,6);
                Ball(m,p,Vector3.one*.437f,Gold,0,6);
            }
        }else if(k==4)Tubes(m,0xb953ac);
        else Spiral(m,Coral);
    }
    static void Forest(HallMesh m,int k){
        if(k==0){
            Pin(m);
            for(int j=0;j<5;j++)for(int i=0;i<5;i++){
                float a=i*1.2566f+j*.634f;
                var q=Quaternion.Euler(0,-a*Rad2Deg,0)*Z(-25);
                m.Ball(V(0,.72f+.63f*j)+Rad(a)*(.92f-.125f*Abs(j-2)),V(.86f,1.29f,1.21f),j%2==0?Oak:Brown,q,6);
            }
        }else if(k==1){
            Ball(m,V(0,1.49f),V(2.23f,2.98f,2.23f),Sand,0,12);
            Ball(m,V(0,2.58f),V(2.69f,1.44f,2.69f),Oak,0,12);
            m.Rod(V(0,2.93f),V(.418f,3.883f),.173f,Brown);
            Ball(m,V(.95f,3.54f),V(1.38f,.567f,.756f),Green,18);
        }else if(k==2){
            m.Rod(V(0,.07f),V(0,3.9f),.092f,Pine);
            foreach(int s in Sides)for(int j=0;j<6;j++){
                float d=1.976f-j*.233f;
                Ball(m,V(.43f*s*d,.975f+.52f*j),V(d,.534f,.3f),j%2==0?Green:Jade,s*29,7);
            }
        }else if(k==3){
            m.Frustum(V(0,1.135f),.678f,.43f,2.27f,Milk,9);
            m.Frustum(V(0,2.422f),.511f,1.73f,1.2f,Gold,11);
            m.Cyl(V(0,3.04f),1.78f,.21f,Coral,11);
            m.Cyl(V(0,3.15f),1.23f,.073f,Gold,11);
        }else if(k==4){
            m.Cyl(V(0,.55f),.376f,1.1f,Oak);
            for(int i=0;i<4;i++)m.Frustum(V(0,1.52f+.668f*i),1.63f-.236f*i,0,1.93f,i%2==0?Pine:Jade,9);
        }else{
            m.Cyl(V(0,.37f),1.13f,.74f,Brown);
            Ball(m,V(0,1.824f),V(2.42f,2.55f,1.983f),Oak);
            Ball(m,V(0,2.95f),V(2.552f,1.81f,1.823f),Sand);
            foreach(int s in Sides){
                Taper(m,V(.839f*s,3.337f),V(1.193f*s,4.26f),.391f,0,Brown);
                Ball(m,V(.526f*s,2.993f,-.736f),Vector3.one,Milk);
                Eye(m,V(.526f*s,3.018f,-1.174f),.247f);
                Ball(m,V(s*1.147f,1.859f),V(.78f,1.544f,1.11f),Brown,17*s);
            }
            Taper(m,V(0,2.795f,-.939f),V(0,2.405f,-1.543f),.254f,0,Gold);
        }
    }
    static void Garden(HallMesh m,int k){
        if(k<3){
            m.Rod(V(0,.072f),V(0,2.783f),.143f,Pine);
            foreach(int s in Sides)Ball(m,V(s*.653f,.92f),V(.67f,1.966f,.465f),Green,-s*42);
            if(k==0){
                for(int i=-1;i<=1;i++)Ball(m,V(i*.619f,2.98f,i==0?-.36f:0),V(1.027f,2.17f,1.373f),i==0?Red:Coral,-i*21);
            }else{
                for(int i=0;i<12;i++)Ball(m,V(0,2.679f)+Dial(i*PI/6)*.957f,V(.642f,1.362f,.425f),k==1?White:Gold,-i*30);
                Ball(m,V(0,2.679f,-.196f),V(1.459f,1.459f,.781f),k==1?Gold:Brown);
            }
        }else{
            Pin(m,2);
            var c=V(0,1.978f);
            if(k==5){
                Ball(m,c,V(2.738f,2.77f,1.67f),Red,0,12);
                m.Rod(c+V(0,1,-.778f),c+V(0,-1,-.778f),.089f,Ink);
            }else for(int j=0;j<5;j++){
                float d=k==3?1.47f:.65f;
                Ball(m,c+V(0,.43f*(j-2)),V(d,.762f,d),j%2==0?k==3?Gold:Sea:Ink);
            }
            Ball(m,V(0,3.236f),V(1.526f,1.365f,1.414f),Ink);
            foreach(int s in Sides){
                Ball(m,V(s*.319f,3.31f,-.589f),Vector3.one*.345f,White);
                m.Rod(V(s*.272f,3.64f),V(s*.721f,4.177f),.049f,Ink);
                Ball(m,V(s*.721f,4.177f),Vector3.one*.256f,Ink);
                if(k==5){
                    for(int i=-1;i<=1;i++)Ball(m,c+V(s*(i==0?.8f:.519f),i*.672f,-.671f),Vector3.one*.48f,Ink);
                }else for(int i=0;i<2;i++)Ball(m,V(s*1.03f,1.581f+i*.932f,.13f),V(2.07f,.91f,.395f),i==0?Sky:Ice,s*(i==0?-23:25));
            }
        }
    }
    static void Fossil(HallMesh m,int k){
        if(k==4){Spiral(m,Oak);return;}
        if(k==1){
            Rocks(m);
            for(int i=-1;i<=1;i++)Ball(m,V(i*.991f,i==0?1.991f:1.562f,i==0?.47f:-.468f),V(1.282f,2.275f,1.318f),i==0?Milk:Sand,-i*17,10);
            return;
        }
        Pin(m,2);
        if(k==3){
            m.Rod(V(0,.61f),V(0,3.468f),.492f,Milk);
            foreach(int s in Sides)for(int i=0;i<2;i++)Ball(m,V(s*.464f,.581f+2.866f*i),V(1.282f,1.18f,1.225f),Milk);
        }else if(k==5){
            Ball(m,V(0,2),V(2.686f,3.77f,1.21f),Rock);
            for(int i=-4;i<=4;i++){
                Ball(m,V(0,2+i*.356f,-.372f),V(2.778f-i*i*.077f,.428f,.596f),i%2==0?Sand:Oak);
                Ball(m,V(0,2+i*.356f,-.553f),V(.822f,.533f,.741f),Sand);
            }
        }else{
            float s=k==0?1:-1;
            var a=V(-.541f*s,3.422f);var b=V(-.458f*s,2.127f);var c=V(.166f*s,1.031f);
            Taper(m,a,b,.768f,.606f,k==0?Sand:Rock);
            Taper(m,b,c,.61f,.315f,Milk);
            Taper(m,c,V(1.455f*s,.57f),.322f,0,Milk);
            Ball(m,a,V(1.565f,1.187f,1.597f),Oak);
        }
    }
    static void Arctic(HallMesh m,int k){
        if(k==2){Penguin(m,true);return;}
        if(k==5){Fish(m,3);return;}
        if(k==4){Star(m,6,Ice);return;}
        Rocks(m,Sky);
        if(k==3){
            for(int i=-2;i<=2;i++){
                float h=3.51f-.821f*Abs(i);
                Taper(m,V(i*.638f,.462f,.25f*Sin(i)),V(i*.622f,.46f+h,.463f*Cos(i)),.767f,.069f,i%2==0?Sky:Ice,5);
            }
            return;
        }
        int col=k==0?0x8297ac:White;
        Ball(m,V(0,1.421f),V(2.38f,2.074f,2.09f),col);
        Ball(m,V(0,2.518f,-.238f),V(2.163f,1.71f,1.735f),col);
        foreach(int s in Sides){
            Eye(m,V(.446f*s,2.573f,-1.04f),.171f);
            Ball(m,V(.255f*s,2.17f,-1),V(.636f,.514f,.453f),Milk);
            if(k==0){
                Ball(m,V(1.275f*s,1.04f),V(1.31f,.54f,.775f),col,-27*s);
                for(int j=-1;j<=1;j++)m.Rod(V(.33f*s,2.2f,-1.19f),V(1.07f*s,2.21f+.136f*j,-1.31f),.023f,Ink,5);
            }else{
                Ball(m,V(.543f*s,3.533f),V(.715f,1.864f,.528f),White,-15*s);
                Ball(m,V(.625f*s,3.719f,-.195f),V(.353f,1.159f,.259f),Pink,-15*s);
            }
        }
        Ball(m,V(0,2.333f,-1.178f),V(.413f,.294f,.228f),k==0?Ink:Pink);
    }
}

