using UnityEngine;

public sealed partial class MuseumGame
{
    const int ExhibitReward=30, RoomReward=100;
    const int Districts=MuseumPlan.AdditionalRooms+2;
    readonly int[] chores=new int[Districts], swept=new int[Districts],
        sizes=new int[Districts], placed=new int[Districts];
    readonly bool[] roomPaid=new bool[Districts];
    string rewardTitle,rewardRoom;
    float rewardUntil;

    // Room zero groups the lobby and the main aisle. Count by the original
    // room of each task even when an item is carried through a doorway.
    void InitializeProgress(){
        coins=0;
        foreach(var s in room.Spots)chores[s.RoomId]++;
        foreach(var c in room.Exhibits)sizes[c.RoomId]+=c.Parts.Length;
    }
    bool FinishedRoom(int id)=>sizes[id]+chores[id]>0 &&
        placed[id]==sizes[id] && swept[id]==chores[id];
    int RoomPercent(int id){
        int all=sizes[id]+chores[id];
        if(all==0)return 0;
        int n=placed[id]+swept[id];
        return FinishedRoom(id)?100:Mathf.Min(99,(n*100+all/2)/all);
    }

    // Only a new final socket or a newly cleaned spot reaches this method.
    // Both awards can fire on the same interaction, in either completion order.
    bool AwardCompletion(int id,PuzzleCase exhibit){
        bool bonus=!roomPaid[id]&&FinishedRoom(id);
        if(!bonus && exhibit==null)return false;
        if(bonus)roomPaid[id]=true;
        coins+=(exhibit!=null?ExhibitReward:0)+(bonus?RoomReward:0);
        rewardTitle=exhibit!=null?exhibit.Name+" 100%":null;
        rewardRoom=bonus?MuseumPlan.Title(id)+" 100%":null;
        rewardUntil=Time.time+(bonus?2.65f:1.95f);
        if(id==OceanId)OceanReward(exhibit,bonus);
        else if(bonus)sound.Play("upgrade");
        return bonus;
    }
}
