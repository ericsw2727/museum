using UnityEngine;

public enum Stat { Move, Clean, Radius, Pickup, Carry, Fit }

// The units here are percentage points or centimetres. Gameplay and the
// shop both read these integers, including at a clipped final lucky roll.
public sealed class UpgradeBook
{
    public const int Count=6, Limit=60, Price=30, TotalLimit=Count*Limit;
    readonly int[] levels=new int[Count];
    static readonly int[] start={0,0,195,313,0,0};
    static readonly int[] step={1,2,6,3,1,3};
    public int this[Stat stat]=>levels[(int)stat];
    public int Total{get;private set;}
    public int Gain(Stat stat,bool gamble)=>Mathf.Min(Limit-this[stat],gamble?3:1);
    public int Units(Stat stat,int extra=0)=>start[(int)stat]+
        step[(int)stat]*Mathf.Min(Limit,this[stat]+extra);

    public float WalkSpeed(bool carrying)=>3.85f*(1+(Units(Stat.Move)+(carrying?Units(Stat.Carry):0))*.01f);
    public float CleanRate=>1+Units(Stat.Clean)*.01f;
    public float SweepRadius=>Units(Stat.Radius)*.01f;
    public float PickupRange=>Units(Stat.Pickup)*.01f;
    public float ExtraFitRange=>Units(Stat.Fit)*.01f;

    public bool TryBuy(Stat stat,bool gamble,ref int wallet,out int gained){
        gained=0;
        if((uint)stat>=Count || wallet<Price || this[stat]>=Limit)return false;
        wallet-=Price;
        if(!gamble || Random.Range(0,2)==1){
            gained=Gain(stat,gamble);
            levels[(int)stat]+=gained;
            Total+=gained;
        }
        return true;
    }
}
