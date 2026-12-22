using UnityEngine;
using static UnityEngine.Mathf;

// Each case in this collection is local to the top of a plinth. The caller
// positions and uniformly scales both the large pieces and their study models.
public static class HeritageCollection
{
    public static readonly string[] Names = {
        "궁궐문","단청전","꽃살문","연꽃막새","궁중등","향로","오방부채","나전함",
        "오층석탑","범종각","석등","청동종","삼층석탑","연화좌","사리함","당간",
        "육각정","무지개다리","팔각등","합죽선","거북상","청자화병","돌다리","죽간",
        "기와집","초가집","장독","반닫이","맷돌","절구","호롱","물지게",
        "장구","대북","소고","모둠북","북채","북통","손방울","춤부채",
        "편종","징","풍경","꽹과리","요령","당목","탁종","종걸이",
        "가야금","대나무피리","대금","단소","아쟁","비파","생황","해금",
        "방패연","윷놀이","색동팽이","투호","공깃돌","제기","바람개비","장기말"
    };
    const int Red=0xb73229,Scarlet=0xf4513b,Green=0x168472,Mint=0x8fdfbc,Blue=0x2361a9,
        Navy=0x233b52,Wood=0x9c502a,Honey=0xe4a152,Brown=0x5b3328,Paper=0xffebc3,
        Stone=0xc6b7a5,Grey=0x827977,Gold=0xffbd31,Brass=0xc18239,Bronze=0x417467;
    static readonly int[] Colors={Red,Blue,Gold,Green,Paper};
    static readonly int[] Main={0,4,1,3,2,5,-1,-1,0,1,3,5,2,4,-1,-1};
    static readonly Quaternion Front=Quaternion.Euler(90,0,0);
    static readonly Vector3 Up=Vector3.up;
    public static void Build(HallMesh m,int theme,int slot){
        if(slot<2){
            if(theme==3)House(m,slot==1);
            else if(theme==7){if(slot==0)Kite(m);else Yut(m);}
            else HeritageHalls.Build(m,theme/4,Main[theme*2+slot]);
            return;
        }
        switch(theme*6+slot-2){
            case 0: Screen(m);break;
            case 1: Medallion(m);break;
            case 2: Lamp(m,Red);break;
            case 3: Urn(m,0);break;
            case 4: Fan(m,0);break;
            case 5: Chest(m,0);break;
            case 6: Tower(m,true);break;
            case 7: Bell(m,0);break;
            case 8: Tower(m,false);break;
            case 9: Lotus(m);break;
            case 10: Chest(m,1);break;
            case 11: Banner(m);break;
            case 12: Lamp(m,Green);break;
            case 13: Fan(m,1);break;
            case 14: Turtle(m);break;
            case 15: Urn(m,1);break;
            case 16: Bridge(m);break;
            case 17: Scroll(m);break;
            case 18: Urn(m,2);break;
            case 19: Chest(m,2);break;
            case 20: Mill(m);break;
            case 21: Urn(m,3);break;
            case 22: Lamp(m,Honey);break;
            case 23: Yoke(m);break;
            case 24: Disc(m,0);break;
            case 25: Drums(m);break;
            case 26: Mallets(m,0);break;
            case 27: Drum(m,0,0,1.43f,2.75f,Green);break;
            case 28: Rattle(m,true);break;
            case 29: Fan(m,2);break;
            case 30: Bell(m,1);break;
            case 31: Disc(m,1);break;
            case 32: Rattle(m,false);break;
            case 33: Mallets(m,1);break;
            case 34: Bell(m,2);break;
            case 35: Chimes(m);break;
            case 36: Pipes(m,0);break;
            case 37: Pipes(m,1);break;
            case 38: Strings(m,0);break;
            case 39: Strings(m,1);break;
            case 40: Pipes(m,2);break;
            case 41: Strings(m,2);break;
            case 42: Top(m);break;
            case 43: Urn(m,4);break;
            case 44: Stones(m);break;
            case 45: Tassel(m);break;
            case 46: Windmill(m);break;
            case 47: Chess(m);break;
        }
    }
    static void Dot(HallMesh m,float x,float y,float z,float r,int color)
        =>m.Cyl(new(x,y,z),r,.058f,color,12,Front);
    static void House(HallMesh m,bool straw){
        int wood=straw?Wood:Brown;
        m.Box(new(0,.155f,0),new(3.35f,.31f,2.31f),Stone);
        m.Box(new(0,1.13f,0),new(2.96f,1.75f,1.79f),straw?0xeebf88:Paper);
        for(int i=-3;i<=3;i++){
            m.Box(new(i*.486f,1.12f,-.929f),new(.095f,1.73f,.122f),wood);
            if(straw&&i!=0)m.Box(new(i*.41f,.996f,-.91f),new(.14f,1.372f,.042f),Honey);
        }
        for(int i=0;i<=2;i++)m.Box(new(0,.37f+.802f*i,-.97f),new(3.19f,.10f,.119f),wood);
        for(int s=-1;s<=1;s+=2){
            m.Box(new(0,1.133f,s*.11f),new(3.03f,1.73f,.09f),wood);
            for(int i=-1;i<=1;i++)m.Box(new(s*1.49f,1.17f,.80f*i),new(.115f,1.86f,.115f),wood);
            m.Box(new(s*1.02f,1.18f,-.99f),new(.72f,.72f,.062f),wood);
            m.Box(new(s*1.02f,1.18f,-1.03f),new(.62f,.62f,.049f),Paper);
            for(int k=-1;k<=1;k++){
                m.Box(new(s*1.02f+k*.154f,1.18f,-1.066f),new(.037f,.64f,.032f),wood);
                m.Box(new(s*1.02f,1.18f+k*.154f,-1.065f),new(.64f,.032f,.034f),wood);
            }
        }
        m.Box(new(0,1.085f,-1.01f),new(.85f,1.52f,.081f),wood);
        for(int j=-2;j<=2;j++)m.Box(new(.156f*j,1.12f,-1.062f),new(.126f,1.42f,.039f),straw?Honey:Wood);
        Dot(m,.145f,1.13f,-1.105f,.069f,Gold);
        m.Box(new(0,1.983f,0),new(3.22f,.172f,2.03f),wood);
        int tile=straw?0xd59b42:0x485a70,rib=straw?0xfad16b:Navy;
        for(int s=-1;s<=1;s+=2){
            Vector3 crest=new(s*1.26f,2.982f,0),f=new(s*1.71f,2.092f,-1.263f),b=new(s*1.71f,2.092f,1.263f);
            m.Tri(crest,f,b,tile);m.Rod(f,crest,.10f,rib);m.Rod(crest,b,.10f,rib);
            for(int k=-8;k<=8;k++){
                float u=k/8f;
                Vector3 Roof(float t){
                    float h=2.001f+.112f*u*u+(straw?(t*1.73f-t*t*.845f):t*t*.89f);
                    return new Vector3(u*(1.71f-.46f*t),h,s*1.263f*(1-t));
                }
                for(int i=0;i<4;i++){
                    var a=Roof(i*.25f);var z=Roof((i+1)*.25f);
                    m.Rod(a,z,straw?.067f:.043f,rib,6);
                    if(k>-8){
                        u-=.125f;
                        m.Quad(a,z,Roof((i+1)*.25f),Roof(i*.25f),straw&&k%2==0?Honey:tile);
                        u+=.125f;
                    }
                }
                if(k>-8)m.Rod(Roof(0),Roof(0)-new Vector3(.215f,.02f*u,0),.085f,tile,6);
            }
        }
        m.Rod(new(-1.36f,2.981f,0),new(1.36f,2.981f,0),.126f,rib);
        if(straw){
            m.Ball(new(1.293f,.674f,-1.33f),new(.52f,.73f,.52f),Wood);
            m.Cyl(new(1.293f,1.04f,-1.33f),.21f,.10f,Brown,10);
        }else{
            m.Box(new(-1.11f,2.77f,.426f),new(.331f,1.67f,.331f),Grey);
            for(int i=0;i<4;i++)m.Box(new(-1.11f,3.14f+i*.14f,.426f),new(.37f,.065f,.37f),Stone);
        }
    }
    static void Kite(HallMesh m){
        m.Rod(new(0,0,.162f),new(0,4.15f,.162f),.048f,Brown);

        for(int i=0;i<32;i++){
            float a=i*PI/16,b=(i+1)*PI/16;
            Vector3 Point(float q,bool edge){
                float x=Sin(q),y=Cos(q),scale=edge?1/Max(Abs(x),Abs(y)):.31f;
                return new(x*scale*1.4f,2.4f+y*scale*1.707f,x*x*scale*scale*.16f);
            }
            var v=Point(a,true);var w=Point(b,true);
            m.Quad(v,w,Point(b,false),Point(a,false),i<4||i>=28?Red:i<12?Paper:i<20?Blue:Gold);
            m.Rod(v,w,.031f,Wood,5);m.Rod(Point(a,false),Point(b,false),.035f,Green,5);
        }
        for(int s=-1;s<=1;s+=2){
            m.Rod(new(s*1.4f,.69f,.159f),new(-s*1.4f,4.11f,.159f),.031f,Honey);
            for(int k=0;k<4;k++)m.Box(new(s*(1.39f-k*.068f),.61f-k*.163f,.14f),new(.16f,.153f,.054f),Colors[k],Quaternion.Euler(0,0,-s*21));
        }
        m.Cyl(new(0,.19f,.162f),.44f,.38f,Wood);
        m.Cyl(new(0,.188f,.162f),.461f,.177f,Paper);
    }
    static void Yut(HallMesh m){
        m.Cyl(new(0,1.9f,.554f),1.9f,.32f,Wood,32,Front);
        m.Cyl(new(0,1.9f,.37f),1.829f,.059f,Paper,32,Front);
        m.Ring(new(0,1.9f,.33f),1.57f,.03f,.05f,Brown,20,Front);
        for(int s=-1;s<=1;s+=2)m.Rod(new(-1.11f,1.9f+s*1.11f,.32f),new(1.11f,1.9f-s*1.11f,.32f),.018f,Wood);
        for(int i=0;i<20;i++){
            float a=(i+.5f)*PI/10;
            Dot(m,1.57f*Sin(a),1.9f+1.57f*Cos(a),.287f,i%5==2?.167f:.088f,i%5==2?Red:Blue);
        }
        for(int i=-2;i<=2;i++)for(int s=-1;s<=1;s+=2)
            Dot(m,.372f*i,1.9f+.372f*i*s,.277f,.089f,Brown);
        for(int i=0;i<4;i++){
            float x=i-1.5f;
            var d=new Vector3(.51f*x,2.24f-.14f*x*x,0);
            var p=new Vector3(.447f*x,.068f,-.64f+.07f*x);
            m.Rod(p,p+d,.211f,i%2==0?Honey:Wood,10);
            if(i%2==0)m.Box(p+d*.5f+Vector3.back*.165f,new(.318f,d.magnitude,.062f),Paper,Quaternion.FromToRotation(Up,d));
            for(int k=1;k<=3;k++)for(int s=-1;s<=1;s+=2){
                var c=p+d*(k*.25f)+Vector3.back*.226f;
                m.Rod(c+new Vector3(.097f,.1f*s,0),c-new Vector3(.097f,.1f*s,0),.023f,i%2==0?Red:Paper,5);
            }
        }
    }
    static void Screen(HallMesh m){
        m.Box(Up*1.8f,new(2.69f,3.6f,.39f),Red);
        m.Box(new(0,1.89f,-.21f),new(2.34f,2.94f,.056f),Paper);
        for(int i=-3;i<=3;i++){
            m.Box(new(i*.33f,1.89f,-.26f),new(.063f,3,.078f),Green);
            m.Box(new(0,1.89f+i*.41f,-.257f),new(2.39f,.078f,.079f),Green);
        }
        for(int i=-1;i<=1;i++)for(int j=-1;j<=1;j++)Dot(m,.66f*i,1.89f+.82f*j,-.33f,.132f,Red);
    }
    static void Medallion(HallMesh m){
        m.Cyl(Up*1.57f,1.57f,.66f,Navy,20,Front);
        m.Ring(new(0,1.57f,-.36f),1.39f,.11f,.14f,Grey,20,Front);
        for(int i=0;i<10;i++){
            var q=Quaternion.Euler(0,0,36*i);
            m.Ball(new Vector3(0,1.57f,-.41f)+q*Up*.75f,new(.42f,1,.44f),Stone,q,8);
        }
        Dot(m,0,1.57f,-.56f,.39f,Gold);
    }
    static void Lamp(HallMesh m,int tint){
        m.Cyl(.34f*Up,.62f,.68f,Brown,8);
        m.Ball(1.78f*Up,new(2.16f,2.57f,2.16f),tint,default,10);
        for(int i=-2;i<=2;i++)m.Cyl((1.78f+i*.441f)*Up,1.09f-.065f*i*i,.07f,Gold,10);
        m.Cyl(3.089f*Up,.53f,.21f,Wood,8);
        m.Ring(Up*3.46f,.346f,.074f,.081f,Brown,10,Front);
    }
    static void Urn(HallMesh m,int t){
        int c=t==0?Brass:t==1?Mint:t==2?Brown:t==3?Honey:Red;
        m.Frustum(Up*.64f,.74f,1.22f,1.28f,c);
        m.Frustum(Up*1.751f,1.22f,t==3?1.32f:.72f,.942f,c);
        m.Cyl(Up*1.3f,1.236f,.11f,t==1?Green:Wood);
        if(t==0){
            m.Frustum(Up*2.458f,.86f,.246f,.49f,Bronze);
            m.Ball(Up*2.89f,Vector3.one*.47f,Gold);
            for(int s=-1;s<=1;s+=2)m.Ring(new(1.24f*s,1.72f,0),.488f,.127f,.104f,Brass,10,Front);
        }
        if(t==1||t==4){
            m.Cyl(Up*2.56f,.49f,.74f,c);
            m.Cyl(Up*2.927f,.584f,.125f,Gold);
            m.Cyl(Up*2.998f,.417f,.022f,Brown);
            if(t==4)for(int i=-1;i<=1;i++)m.Rod(new(.11f*i,2.94f,0),new(.77f*i,4.27f,0),.063f,Honey);
            else for(int i=0;i<12;i++){
                float a=i*PI/6;m.Ball(new(Sin(a),.78f,Cos(a)),new(.281f,.511f,.281f),Green,default,6);
            }
        }
        if(t==2){m.Cyl(Up*2.35f,.82f,.31f,Wood);m.Frustum(Up*2.59f,.973f,.68f,.248f,Brown);}
        if(t==3){m.Cyl(Up*2.231f,1.019f,.034f,Brown);m.Rod(new(0,2.25f,0),new(.881f,4.067f,0),.24f,Wood);}
    }
    static void Fan(HallMesh m,int t){
        m.Rod(default,Up*1.14f,.122f,Brown);
        Vector3 P(int i,float r)=>Up*1.01f+Quaternion.Euler(0,0,10*i-60)*Up*r;
        for(int i=0;i<=12;i++){
            m.Rod(Up*1.01f,P(i,2.1f),.041f,Wood,5);
            if(i==12)break;
            m.Quad(P(i,.71f),P(i,2.1f),P(i+1,2.1f),P(i+1,.71f),t==0?Colors[i%5]:t==1?Paper:i%2==0?Scarlet:Red);
            m.Rod(P(i,2.1f),P(i+1,2.1f),.091f,t==2?Gold:Green);
        }
    }
    static void Chest(HallMesh m,int t){
        int c=t==0?Navy:t==1?Red:Wood;
        m.Box(Up*1.17f,new(3.07f,2.34f,1.88f),c);
        for(int s=-1;s<=1;s+=2){
            m.Box(new(s*1.33f,1.17f,0),new(.133f,2.36f,1.97f),Brass);
            for(int j=0;j<3;j++)Dot(m,s*.87f,.58f+j*.58f,-.96f,.179f,t==0?Mint:Gold);
        }
        m.Box(Up*1.66f,new(3.1f,.143f,1.98f),Gold);
        m.Box(new(0,1.458f,-1.01f),new(.583f,.737f,.11f),Brass);
        Dot(m,0,1.5f,-1.1f,.086f,Brown);
        if(t==1)m.Frustum(Up*2.65f,1.6f,.65f,.63f,Gold,4,Quaternion.Euler(0,45,0));
    }
    static void Tower(HallMesh m,bool lamp){
        m.Cyl(Up*.26f,1.31f,.52f,Grey,8);
        if(lamp){
            m.Cyl(Up*1.117f,.38f,1.26f,Stone,6);
            m.Cyl(Up*1.83f,.94f,.26f,Grey,8);
            m.Cyl(Up*2.442f,.71f,1.04f,Gold,8);
            for(int i=0;i<6;i++)m.Cyl(Quaternion.Euler(0,i*60,0)*Vector3.forward*.682f+Up*2.46f,.09f,1.135f,Stone,6);
            m.Frustum(Up*3.25f,1.16f,.16f,.59f,Grey,6);
        }else for(int i=0;i<3;i++){
            m.Cyl(Up*(.802f+i*.96f),.99f-.182f*i,.644f,Stone,4,Quaternion.Euler(0,45,0));
            m.Frustum(Up*(1.262f+i*.96f),1.64f-.23f*i,.61f,.317f,Grey,4,Quaternion.Euler(0,45,0));
        }
        m.Ball(Up*3.64f,Vector3.one*.473f,Gold);
    }
    static void Lotus(HallMesh m){
        m.Frustum(Up*.529f,.93f,.46f,1.058f,Green);
        for(int i=0;i<12;i++){
            var q=Quaternion.Euler(0,i*30,0);
            m.Ball(Up*1.7f+q*Vector3.forward*.811f,new(.59f,2.08f,.68f),i%2==0?0xf2958b:Red,q*Quaternion.Euler(36,0,0),8);
        }
        m.Ball(Up*2.1f,Vector3.one*1.38f,Gold);
    }
    static void Banner(HallMesh m){
        m.Cyl(new(-.951f,1.91f,0),.105f,3.82f,Wood);
        m.Rod(new(-1.2f,3.36f,0),new(1.24f,3.36f,0),.091f,Gold);
        for(int i=0;i<5;i++)m.Box(new(-.599f+i*.39f,2.051f,0),new(.38f,2.57f,.102f),Colors[i]);
        m.Ball(new(-.951f,3.91f,0),Vector3.one*.392f,Gold);
    }
    static void Turtle(HallMesh m){
        m.Ball(Up*.971f,new(3.15f,1.98f,2.34f),Bronze);
        for(int i=-1;i<=1;i++)m.Ball(new(i*.691f,1.774f-.19f*i*i,0),new(.96f,.58f,1.41f),Green,default,8);
        m.Ball(new(.31f,1.82f,-1.2f),Vector3.one*1.2f,Mint);
        for(int s=-1;s<=1;s+=2){
            Dot(m,.31f+s*.228f,1.88f,-1.77f,.09f,Navy);
            for(int k=-1;k<=1;k+=2)m.Ball(new(s*1.17f,.317f,k*.759f),new(.855f,.63f,.69f),Mint,default,6);
        }
    }
    static void Bridge(HallMesh m){
        for(int i=-2;i<=2;i++){
            float h=1.62f-.19f*i*i;
            m.Box(new(i*.676f,h*.5f,0),new(.67f,h,1.34f),Stone);
            for(int s=-1;s<=1;s+=2)m.Cyl(new(i*.676f,h+.324f,s*.57f),.116f,.72f,Grey,8);
        }
    }
    static void Scroll(HallMesh m){
        for(int i=-4;i<=4;i++)m.Cyl(new(.35f*i,1.51f,.023f*i*i),.179f,3.02f,i%2==0?Honey:Brass,8);
        for(int i=0;i<3;i++)m.Box(new(0,.4f+1.1f*i,0),new(3.21f,.114f,.438f),Brown);
    }
    static void Mill(HallMesh m){
        for(int i=0;i<2;i++)m.Cyl(Up*(.45f+i*.912f),1.69f,.9f,i==0?Grey:Stone);
        m.Cyl(new(.98f,2.432f,0),.131f,1.27f,Wood);
        m.Cyl(1.82f*Up,.38f,.027f,Brown);
    }
    static void Yoke(HallMesh m){
        m.Rod(new(-1.93f,2.888f,0),new(1.93f,2.888f,0),.118f,Wood);
        for(int s=-1;s<=1;s+=2){
            var p=new Vector3(1.055f*s,0,0);
            m.Frustum(p+Up*.724f,.629f,.78f,1.448f,Honey,10);
            for(int k=-1;k<=1;k+=2){
                m.Cyl(p+Up*(.71f+k*.527f),.75f+k*.047f,.095f,Brown,10);
                m.Rod(p+new Vector3(0,1.32f,k*.71f),p+Up*2.88f,.047f,Brown);
            }
        }
    }
    static void Bell(HallMesh m,int t){
        int c=t==0?Bronze:t==1?Green:Brass;
        float y=t==1?1.12f:0;
        m.Frustum(Up*(.43f+y),1.27f,.916f,.86f,c);
        m.Frustum(Up*(1.457f+y),.917f,.769f,1.22f,c);
        m.Frustum(Up*(2.247f+y),.77f,.18f,.368f,c);
        m.Cyl(Up*(y+.125f),1.253f,.207f,Gold);
        m.Cyl(Up*(y+1.872f),.848f,.108f,Gold);
        m.Ring(Up*(y+2.641f),.272f,.135f,.136f,Gold,10,Front);
        if(t==0)for(int i=0;i<8;i++){
            var q=Quaternion.Euler(0,i*45,0);
            m.Ball(Up*1.252f+q*Vector3.forward*.88f,Vector3.one*.287f,Gold,default,6);
        }
        if(t==1){
            m.Cyl(Up*.84f,.04f,1.27f,Wood);
            m.Ball(Up*.428f,new(1.228f,.71f,.34f),Red,default,8);
            m.Tri(new(.44f,.4f,0),new(1.11f,.82f,0),new(1.11f,0,0),Gold);
        }
        if(t==2)m.Rod(new(-1.22f,.126f,-1.155f),new(1.22f,.126f,-1.155f),.124f,Brown);
    }
    static void Disc(HallMesh m,int t){
        m.Cyl(Up*.89f,.136f,1.78f,Brown);
        m.Cyl(Up*2.233f,1.364f,.623f,t==0?Red:Gold,18,Front);
        Dot(m,0,2.233f,-.323f,1.176f,t==0?Paper:Brass);
        Dot(m,0,2.233f,-.36f,.493f,t==0?Blue:Gold);
        if(t==0)Dot(m,0,2.392f,-.42f,.309f,Red);
        m.Rod(new(-1.36f,.251f,-.579f),new(.49f,2.011f,-.579f),.093f,Honey);
        m.Ball(new(.49f,2.011f,-.579f),Vector3.one*.429f,t==0?Brown:Red);
    }
    static void Drum(HallMesh m,float x,float z,float r,float height,int c){
        Vector3 p=new(x,0,z);
        m.Cyl(p+Up*height*.5f,r,height,c,12);
        for(int i=0;i<2;i++)m.Cyl(p+Up*(i*(height-.18f)+.09f),r*1.06f,.18f,Paper,12);
        for(int i=0;i<12;i++){
            var q=Quaternion.Euler(0,i*30,0);
            m.Ball(p+Up*(height-.297f)+q*Vector3.forward*r,Vector3.one*.106f,Gold,default,6);
        }
    }
    static void Drums(HallMesh m){
        Drum(m,-1,0,.801f,2.43f,Blue);Drum(m,.824f,.434f,.958f,3.31f,Red);
        Drum(m,.162f,-1.123f,.646f,1.811f,Green);
    }
    static void Mallets(HallMesh m,int t){
        if(t==1){
            for(int i=0;i<=1;i++){
                var p=new Vector3(i==0?-.882f:.882f,0,0);
                m.Box(p+Up*1.272f,new(.18f,2.544f,.227f),Brown);
                m.Rod(p+Up*2.41f,p+Up*1.15f+Vector3.back*.53f,.075f,Honey);
            }
            m.Rod(new(-1.53f,2.61f,0),new(1.53f,2.61f,0),.121f,Wood);
            m.Rod(new(-1.815f,1.11f,-.52f),new(1.815f,1.11f,-.52f),.335f,Red,12);
        }else for(int s=-1;s<=1;s+=2){
            var p=new Vector3(-s*.972f,.054f,s*.124f);var q=new Vector3(s*.972f,3.239f,s*.124f);
            m.Rod(p,q,.132f,Honey);m.Rod(p,Vector3.Lerp(p,q,.26f),.177f,Brown);
            m.Ball(q,Vector3.one*.61f,s==1?Red:Blue);
        }
    }
    static void Rattle(HallMesh m,bool trio){
        m.Cyl(Up*.816f,.176f,1.632f,Wood);
        if(!trio){
            m.Frustum(Up*2.33f,.571f,1.24f,1.63f,Gold);
            m.Cyl(Up*3.17f,1.275f,.216f,Brass);
            m.Cyl(Up*3.293f,1.105f,.044f,Brown);return;
        }
        for(int i=-1;i<=1;i++){
            Vector3 p=new(i*1.071f,2.78f-i*i*.687f,0);
            m.Rod(Up*1.516f,p,.121f,Red);
            m.Ball(p,Vector3.one*1.158f,Gold,default,10);
            m.Box(p+Vector3.back*.512f,new(.63f,.098f,.136f),Brown);
        }
    }
    static void Chimes(HallMesh m){
        for(int i=-1;i<=1;i++){
            if(i!=0)m.Cyl(new(1.69f*i,1.609f,0),.112f,3.218f,Red,8);
            m.Rod(new(i,3,0),new(i,2.29f,0),.046f,Brown);
            m.Frustum(new(i,1.776f,0),.486f,.254f,1.273f-i*.417f,Gold,10);
        }
        m.Box(Up*3.11f,new(3.98f,.307f,.32f),Green);
    }
    static void Pipes(HallMesh m,int t){
        if(t==2){
            m.Ball(Up*.855f,new(1.911f,1.705f,1.686f),Brown);
            for(int i=-3;i<=3;i++)m.Cyl(new(i*.21f,2.146f,0),.094f,3.631f-i*i*.209f,Honey,8);
            return;
        }
        float r=t==0?.426f:.312f;
        m.Cyl(Up*1.88f,r,3.76f,t==0?Honey:Brown);
        for(int i=0;i<6;i++)Dot(m,0,.528f+i*.443f,-r,r*.358f,Navy);
        for(int i=0;i<3;i++)m.Cyl(Up*(.171f+i*1.685f),r*1.049f,.117f,t==0?Red:Gold);
        if(t==0)m.Box(new(.21f,.84f,0),new(1.53f,.084f,.137f),Wood);
    }
    static void Strings(HallMesh m,int t){
        int n=t==0?7:t==1?4:2;
        m.Box(Up*1.93f,new(t==0?1.71f:.328f,3.86f,.28f),t==0?Honey:Brown);
        if(t==1)m.Ball(Up*1.168f,new(2.033f,2.33f,.836f),Honey);
        if(t==2)m.Cyl(Up*.555f,.56f,.865f,Wood,12,Front);
        for(int i=0;i<n;i++){
            float x=(i-(n-1)*.5f)*.204f;
            m.Rod(new(x,.497f,-.45f),new(t==0?x:x*.36f,3.614f,-.199f),.027f,Paper,5);
            if(t==0)m.Box(new(x,1.083f+i*.271f,-.251f),new(.157f,.191f,.271f),Brown);
        }
        m.Box(new(0,.503f,-.283f),new(n*.22f,.103f,.399f),Brass);
        if(t>0)for(int j=0;j<n;j++)m.Rod(new(-.5f,3.68f-.198f*j,0),new(.5f,3.68f-.198f*j,0),.072f,Honey);
    }
    static void Top(HallMesh m){
        m.Frustum(Up*.82f,.082f,1.36f,1.64f,Wood);
        for(int i=0;i<5;i++)m.Cyl(Up*(1.746f+i*.206f),1.37f,.205f,Colors[i]);
        m.Cyl(Up*3.028f,.172f,.89f,Honey);
    }
    static void Stones(HallMesh m){
        for(int j=0;j<5;j++){
            float a=j*PI/2;
            var p=j==4?Up*1.822f:new Vector3(Cos(a)*1.006f,.73f,Sin(a)*1.006f);
            m.Ball(p,Vector3.one*1.512f,Colors[j],default,8);
            Dot(m,p.x,p.y,p.z-.725f,.196f,Navy);
        }
    }
    static void Tassel(HallMesh m){
        m.Cyl(Up*.272f,.683f,.544f,Gold);
        m.Cyl(Up*.608f,.517f,.382f,Red);
        for(int j=0;j<21;j++){
            var q=Quaternion.Euler(0,j*137,0);float d=1.76f*j/21;
            Vector3 p=q*Vector3.forward*d+Up*(3.635f-j*.062f);
            m.Tri(Up*.614f,p+q*Vector3.right*.25f,p-q*Vector3.right*.25f,Colors[j%5]);
        }
    }
    static void Windmill(HallMesh m){
        m.Cyl(Up*1.178f,.109f,2.356f,Wood);
        Vector3 c=Up*2.327f;
        for(int i=0;i<4;i++){
            var q=Quaternion.Euler(0,0,90*i);
            Vector3 a=c+q*new Vector3(.063f,1.666f,0),b=c+q*new Vector3(.932f,1.031f,.459f);
            m.Tri(c,a,b,Colors[i]);m.Tri(c,a,c+q*new Vector3(-.583f,.656f,-.393f),Colors[(i+1)%4]);
        }
        Dot(m,0,2.327f,-.08f,.233f,Gold);
    }
    static void Chess(HallMesh m){
        m.Cyl(Up*1.57f,1.687f,.732f,Honey,8,Front*Quaternion.Euler(0,22.5f,0));
        m.Cyl(Up*1.57f,1.491f,.787f,Paper,8,Front*Quaternion.Euler(0,22.5f,0));
        for(int i=-1;i<=1;i++)m.Box(new(0,1.57f+i*.802f,-.41f),new(i==0?1.278f:1.791f,.165f,.101f),Red);
        m.Box(new(0,1.57f,-.411f),new(.17f,1.602f,.091f),Red);
    }
}
