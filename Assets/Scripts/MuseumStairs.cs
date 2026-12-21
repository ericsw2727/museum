using UnityEngine;
using static MuseumPlan;

// The faceted steps and the smooth walk surface have identical rise and run.
// A landing rests on a real slab. There are no level-change triggers.
public sealed partial class MuseumCampus
{
    void Flight(Vector3 a,Vector3 b,float width,int steps){
        Vector3 d=b-a;
        Vector3 flat=new(d.x,0,d.z);
        var q=Quaternion.LookRotation(d);
        var facing=Quaternion.LookRotation(flat);
        var mid=(a+b)*.5f;
        const float thickness=.18f;
        Vector3 deck=mid-q*Vector3.up*(thickness*.5f);
        var block=new GameObject("계단 경사면").transform;block.SetParent(chunk,false);
        block.SetPositionAndRotation(deck,q);
        block.gameObject.AddComponent<BoxCollider>().size=new(width,thickness,d.magnitude);
        m.Box(deck,new(width,thickness,d.magnitude),Walnut,q);
        float rise=d.y/steps,run=flat.magnitude/steps;
        for(int i=0;i<steps;i++){
            var step=a+d*((i+.5f)/steps);
            m.Box(step-Vector3.up*.054f,new(width,.11f+rise,run+.011f),i%2==0?Stone:Ivory,facing);
            m.Box(step+Vector3.up*(rise*.51f)-flat.normalized*(run*.39f),new(width,.009f,.047f),Gold,facing);
        }
        for(int s=-1;s<=1;s+=2){
            var shift=facing*Vector3.right*(s*(width*.5f-.06f));
            var rail=new GameObject("계단 난간").transform;rail.SetParent(chunk,false);
            rail.SetPositionAndRotation(mid+shift+Vector3.up*.53f,q);
            rail.gameObject.AddComponent<BoxCollider>().size=new(.148f,1.33f,d.magnitude+.45f);
            for(int i=0;i<=steps;i+=2){
                var pt=a+shift+d*(i/(float)steps);
                B(pt+Vector3.up*.52f,new(.077f,1.07f,.077f),Ink);
            }
            m.Box(mid+shift+Vector3.up*1.044f,new(.153f,.127f,d.magnitude+.13f),Gold,q);
            m.Box(mid+shift+Vector3.up*.125f,new(.15f,.264f,d.magnitude),Ink,q);
        }
    }
    void Guard(Vector3 a,Vector3 b){
        float len=Vector3.Distance(a,b);
        if(len<.04f)return;
        Vector3 mid=(a+b)*.5f;
        var size=new Vector3(Mathf.Abs(a.x-b.x)+.11f,1.16f,Mathf.Abs(a.z-b.z)+.11f);
        Solid(mid+Vector3.up*.58f,size);
        B(mid+Vector3.up*1.09f,new(size.x,.13f,size.z),Gold);
        B(mid+Vector3.up*.146f,new(size.x,.22f,size.z),Ink);
        int n=Mathf.CeilToInt(len/.48f);
        for(int i=0;i<=n;i++)
            B(Vector3.Lerp(a,b,i/(float)n)+Vector3.up*.62f,new(.068f,.98f,.068f),Walnut);
    }
    void StairsAndBridges(){
        Start("2층 · 회랑 연결 다리");
        const float half=5.65f;
        float[] spans={-15.78f,-20.03f,-84.5f,-88.5f,-144.5f,-148.61f};
        for(int i=0;i<spans.Length;i+=2){
            float z=spans[i],end=spans[i+1];
            Slab(new(0,Upper-.19f,(z+end)*.5f),new(2*half,.38f,z-end),Stone);
            B(new(0,Upper-.19f,z),new(2*half,.37f,.076f),Ink);
            Lit(new(0,Upper-.36f,z+.023f),new(2*half,.08f,.095f));
            Guard(new(-half,Upper,end),new(half,Upper,end));
            if(i==4){
                Guard(new(-half,Upper,z),new(-2.26f,Upper,z));
                Guard(new(2.26f,Upper,z),new(half,Upper,z));
            }else Guard(new(-half,Upper,z),new(half,Upper,z));
        }
        for(int s=-1;s<=1;s+=2){
            float z=Entry;
            for(int j=0;j<spans.Length;j+=2){
                Guard(new(half*s,Upper,z),new(half*s,Upper,spans[j]));
                z=spans[j+1];
            }
            Guard(new(half*s,Upper,z),new(half*s,Upper,End));
        }
        Bake(new(0,Upper,-80));
        for(int s=-1;s<=1;s+=2)NorthStairs(s);
        Start("남쪽 중앙 계단");
        Flight(new(0,0,-130.5f),new(0,Upper,-144.5f),4.52f,44);
        // Close the wedge below the flight. No one can get trapped under a step.
        Slab(new(0,1.11f,-140.4f),new(4.44f,2.22f,7.99f),Ink);
        for(int s=-1;s<=1;s+=2){
            Slab(new(s*2.18f,1.59f,-141.07f),new(.17f,3.18f,6.85f),Walnut);
            m.Tri(new(s*2.21f,0,-130.54f),new(s*2.21f,0,-144.5f),new(s*2.21f,7.69f,-144.5f),Ink);
        }
        for(int s=-1;s<=1;s+=2)Solid(new(s*2.18f,.97f,-135.8f),new(.16f,1.94f,4.16f));
        // A flush back below the top landing.
        Slab(new(0,3.77f,-144.47f),new(4.48f,7.54f,.08f),Ink);
        for(int s=-1;s<=1;s+=2){
            B(new(s*2.22f,1.917f,-130.5f),new(.14f,3.87f,.14f),Gold);
        }
        B(new(0,3.48f,-130.5f),new(4.61f,.81f,.125f),Ink);
        Word("2F    남쪽 계단",new(0,3.48f,-130.38f),.357f,Glow,180);
        Bake(new(0,0,-138));
    }
    void NorthStairs(int s){
        Start(s<0?"서쪽 계단":"동쪽 계단");
        float x=9*s;
        const float center=-14.5f;
        for(int level=0;level<2;level++){
            float y=Upper*level;
            float z=level==0?-12.1f:-17.9f;
            float lo=z-1.91f,hi=z+1.91f;
            Slab(new(x,y+3.9f,(lo+First)*.5f),new(.15f,7.8f,lo-First),Ivory);
            Slab(new(x,y+3.9f,(hi+Entry)*.5f),new(.15f,7.8f,Entry-hi),Ivory);
            Slab(new(x,y+6.34f,z),new(.15f,2.92f,3.82f),Ivory);
            m.Frame(new(x,y,z),90*s);
            for(int j=-1;j<=1;j+=2){
                B(new(2.063f*j,2.41f,-.156f),new(.31f,4.82f,.46f),Ink);
                B(new(2.063f*j,2.41f,-.399f),new(.063f,4.82f,.05f),Gold);
            }
            B(new(0,4.124f,-.257f),new(4.61f,1.166f,.424f),Ink);
            Lit(new(0,3.534f,-.45f),new(4.59f,.057f,.108f));
            Word(level==0?"2F   올라가는 길":"1F   내려가는 길",new(0,4.151f,-.507f),.346f,Glow);
            B(new((level==0?5.4f:-5.4f)*s,2.79f,-.178f),new(4.97f,4.25f,.225f),Walnut);
            var board=(level==0?5.4f:-5.4f)*s;
            B(new(board,2.79f,-.325f),new(4.81f,4.11f,.091f),Ink);
            Word(level==0?"1F   역사와 자연":"2F   과학과 예술",new(board,4.129f,-.386f),.38f,Glow);
            for(int k=0;k<4;k++){
                int t=level*4+k;
                Word((t*4+2).ToString("00")+" – "+(t*4+5).ToString("00")+"     "+Wings[t],new(board,3.34f-k*.647f,-.401f),.275f,Ivory);
            }
            m.Frame(default);
        }
        Slab(new(s*19.74f,7.73f,center),new(.42f,15.46f,16),Ink);
        Slab(new(s*14.4f,15.33f,center),new(10.74f,.18f,16),Ivory);
        for(int j=-1;j<=1;j+=2){
            Slab(new(s*14.38f,7.73f,center+j*7.88f),new(10.76f,15.46f,.235f),Stone);
            for(int k=0;k<12;k++)Wood(new(s*(9.68f+k*.85f),7.12f,center+j*7.67f),new(.148f,14.24f,.21f));
        }
        Flight(new(s*9,0,-12.1f),new(s*16.2f,Upper/2,-12.1f),3.8f,22);
        Flight(new(s*16.2f,Upper/2,-17.9f),new(s*9,Upper,-17.9f),3.8f,22);
        Slab(new(s*17.92f,Upper/2-.1375f,center),new(3.44f,.275f,15.7f),Stone);
        for(int i=0;i<3;i++){
            float high=i==0?Entry:i==1?-14f:-19.8f;
            float low=i==0?-10.2f:i==1?-16f:First;
            Guard(new(s*16.2f,3.9f,high),new(s*16.2f,3.9f,low));
        }
        for(int j=0;j<6;j++)Lit(new(s*14.4f,11.71f,-7.77f-j*2.65f),new(10.48f,.091f,.249f));
        Word("2F   과학과 예술",new(s*19.48f,6.21f,-12.1f),.486f,Glow,s*90);
        Word("1F   역사와 자연",new(s*19.48f,6.21f,-17.9f),.486f,Glow,s*90);
        Bake(new(0,0,center));
    }
}
