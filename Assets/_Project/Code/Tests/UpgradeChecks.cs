using UnityEngine;

public sealed partial class MuseumGame
{
    // Exercise purchases in separate books without affecting the actual run.
    void CheckUpgrades(){
        var book=new UpgradeBook();
        int wallet=11230;
        bool Matches(int move,int clean,int radius,int pickup,int carry,int fit){
            bool Same(float a,float b)=>Mathf.Abs(a-b)<.0001f;
            return book.Total==move+clean+radius+pickup+carry+fit &&
                Same(book.WalkSpeed(false),3.85f+.0385f*move) &&
                Same(book.WalkSpeed(true),3.85f+.0385f*(move+carry)) &&
                Same(book.CleanRate,1+.02f*clean) && Same(book.SweepRadius,1.95f+.06f*radius) &&
                Same(book.PickupRange,3.13f+.03f*pickup) && Same(book.ExtraFitRange,.03f*fit);
        }
        Check(Matches(0,0,0,0,0,0),"base effects before upgrades");
        int shortfall=29;
        Check(!book.TryBuy(Stat.Move,false,ref shortfall,out _) &&
              !book.TryBuy(Stat.Clean,true,ref shortfall,out _) &&
              shortfall==29 && book.Total==0,"insufficient coins block both choices");

        int[] expected=new int[6];
        foreach(Stat stat in System.Enum.GetValues(typeof(Stat))){
            for(int n=1;n<=60;n++){
                int preview=book.Units(stat,1),before=wallet;
                expected[(int)stat]=n;
                if(!book.TryBuy(stat,false,ref wallet,out int gain) || gain!=1 || wallet!=before-30 ||
                   book[stat]!=n || book.Units(stat)!=preview ||
                   !Matches(expected[0],expected[1],expected[2],expected[3],expected[4],expected[5]))
                    throw new System.InvalidOperationException($"independent upgrade {stat} level {n}");
            }
            int balance=wallet;
            Check(!book.TryBuy(stat,false,ref wallet,out _) && !book.TryBuy(stat,true,ref wallet,out _) &&
                  wallet==balance && book[stat]==60,"60 incremental steps and no overspend at cap: "+stat);
        }
        Check(book.Total==360 && wallet==430 && Matches(60,60,60,60,60,60),
              "360 guaranteed upgrades cost 10800 of 11230 coins");

        var saved=Random.state;
        try{
            Random.InitState(65027);
            book=new UpgradeBook();
            wallet=11230;
            book.TryBuy(Stat.Carry,false,ref wallet,out _);
            bool won=false,lost=false;
            for(int i=0;i<64 && !(won&&lost);i++){
                int before=wallet,level=book[Stat.Carry];
                if(!book.TryBuy(Stat.Carry,true,ref wallet,out int gain) || wallet!=before-30 ||
                   (gain!=0 && gain!=3) || !Matches(0,0,0,0,level+gain,0))
                    throw new System.InvalidOperationException("gamble must cost 30 and add 0 or 3 only to carry");
                won|=gain==3;
                lost|=gain==0;
            }
            Check(won&&lost,"gambling can win or miss without losing existing upgrades");
            foreach(int remaining in new[]{2,1}){
                book=new UpgradeBook();
                for(int n=0;n<60-remaining;n++)book.TryBuy(Stat.Fit,false,ref wallet,out _);
                Check(book.Gain(Stat.Fit,true)==remaining && book.Units(Stat.Fit,3)==180,
                      "lucky preview clips to remaining levels: "+remaining);
                int gain=0;
                for(int i=0;i<64 && gain==0;i++)book.TryBuy(Stat.Fit,true,ref wallet,out gain);
                Check(gain==remaining && Matches(0,0,0,0,0,60),"lucky purchase clips at 60: "+remaining);
            }
        }finally{
            Random.state=saved;
        }
    }
}
