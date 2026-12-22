using UnityEngine;

// +Z is north. The original playable gallery stays centred at (0,0,0).
// 01 is the workshop. Each of the eight collections contains four themed rooms.
public static class MuseumPlan
{
    public const int Themes=8, Rows=8, PerFloor=16, AdditionalRooms=32, Items=8;
    public const float Entry=-6.5f, First=Entry-16, Cell=16, HalfNave=9, Width=24, HalfWidth=HalfNave+Width, Upper=7.8f, End=First-Cell*Rows;
    public static readonly string[] Wings={"전통 건축","우리 음악","바다와 항해","자연사","우주 과학","기계와 발명","광물과 보석","현대 미술"};
    public static readonly int[] Accent={0xba4932,0x098581,0x0876a4,0x569438,0x5f5cc7,0xd46b26,0x0d9889,0xe04f76};
    public static readonly int[] Dark={0x692c26,0x114e51,0x0c4267,0x235346,0x242653,0x5e3430,0x204457,0x732447};
    public static readonly int[] Pale={0xffdfa3,0x9de6cb,0x99e5fa,0xe4ed93,0xbfc4ff,0xffc984,0x92f5df,0xffc5c4};
    public static readonly string[] Rooms={
        "궁궐과 전각","탑과 종각","정자와 다리","한옥과 민가",
        "북과 장단","종과 징","현과 관악","전통 놀이",
        "고래와 바다","항해와 등대","심해 탐사","산호와 조개",
        "거목과 숲","꽃과 나비","공룡과 화석","극지 생태",
        "달 탐사","우주 비행","별과 행성","한국의 천문학",
        "철도와 자동차","하늘의 꿈","시간과 소리","로봇과 기계",
        "수정과 동굴","보석의 색","금과 은","물과 얼음",
        "색과 구성","궤도와 균형","바람과 물결","꽃과 정원"
    };
    public static int Wing(int side,int row,int level=0)=>4*level+row/4*2+(side>0?1:0);
    public static int Id(int side,int row,int level)=>2+Wing(side,row,level)*4+row%4;
    public static int Theme(int id)=>(id-2)/4;
    public static int Index(int id)=>(id-2)%4;
    public static int Level(Vector3 p)=>p.y>=Upper*.5f?1:0;
    public static string Title(int id)=>id<2?(id==1?"유물 복원실":"중앙 대회랑"):Rooms[id-2];
    public static string Sign(int id)=>id==0?Title(0):id.ToString("00")+"   "+Title(id);
    public static Vector3 Center(int id){
        int t=Theme(id),row=(t%4)/2*4+Index(id);
        return new((t%2==0?-1:1)*(HalfNave+Width*.5f),t>=4?Upper:0,First-Cell*(.5f+row));
    }
    public static int At(Vector3 p){
        if(p.z>Entry)return p.y<Upper*.5f?1:0;
        if(p.z>First||Mathf.Abs(p.x)<HalfNave)return 0;
        int row=Mathf.Clamp((int)((First-p.z)/Cell),0,Rows-1);
        return Id(p.x<0?-1:1,row,Level(p));
    }
    public static bool InBounds(Vector3 p){
        if(p.y<-.48f||p.y>Upper+4||p.z>6.12f||p.z<End)return false;
        float half=p.z>=Entry?6.85f:p.z>First?20:HalfWidth;
        return Mathf.Abs(p.x)<half;
    }

    // Both tall pieces face the entrance. Three smaller objects sit on each side.
    public static Vector3 Display(int id,int slot=0){
        var c=Center(id);float sign=Mathf.Sign(c.x);
        int flank=slot<2?slot:slot<5?0:1;
        float z=flank==0?1:-1;
        return c+(slot<2?new Vector3(sign*4.60f,0,3.62f*z):
            new Vector3(sign*(-6.02f+2.20f*((slot-2)%3)),0,z*4.60f));
    }
    public static string Item(int id,int slot){
        int n=(id-2)*Items+slot;
        return n<64?HeritageCollection.Names[n]:n<128?NatureCollection.Names[n-64]:
            n<192?ScienceCollection.Names[n-128]:ArtCollection.Names[n-192];
    }
    public static void Model(HallMesh m,int id,int slot){
        int t=id-2;
        if(t<8)HeritageCollection.Build(m,t,slot);
        else if(t<16)NatureCollection.Build(m,t,slot);
        else if(t<24)ScienceCollection.Build(m,t,slot);
        else ArtCollection.Build(m,t,slot);
    }
}
