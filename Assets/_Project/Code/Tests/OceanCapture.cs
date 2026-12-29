using System;
using System.Collections;
using System.IO;
using UnityEngine;

// Opt-in walk-through of room 10. Each cut changes viewpoint and skips travel.
// All targets, state transitions and payments come from the playable scene.
public sealed partial class MuseumGame
{
    bool fastForwardOcean;
    const int OceanFrames=528;
    static bool OceanMode(out bool capture,out bool stills){
        var args=Environment.GetCommandLineArgs();
        stills=Array.IndexOf(args,"-oceanStills")>=0;
        capture=stills||Array.IndexOf(args,"-oceanReel")>=0;
        return capture||Array.IndexOf(args,"-oceanPlay")>=0;
    }
    IEnumerator OceanPreview(bool capture,bool stills){
        IEnumerator replay=OceanWalk(capture,stills);
        while(true){
            try{if(!replay.MoveNext())yield break;}
            catch(Exception e){Debug.LogException(e);Application.Quit(1);yield break;}
            yield return replay.Current;
        }
    }

    IEnumerator OceanWalk(bool capture,bool stills){
        var end=new WaitForEndOfFrame();
        yield return null;
        // Take the tutorial through its normal gates, then use its skip actions.
        fastForwardOcean=true;
        tool=MuseumTool.Broom;
        Sweep(FirstSweep,2);
        EndCut();
        foreach(var p in Practice.Parts){
            Locate(p);Interact();Study(Practice,p.Order);Interact();
        }
        yield return new WaitForSeconds(.36f);
        Check(lesson==Lesson.Wipe,"tutorial restored");
        tool=MuseumTool.Cloth;
        Sweep(FirstWipe,2);
        Check(lesson==Lesson.Unlocked,"tutorial cleaned");
        BeginOpening();EnterMuseum();
        fastForwardOcean=false;
        rewardUntil=noticeUntil=0;
        var center=MuseumPlan.Center(OceanId);
        testing=capture;
        TakeControl(center+new Vector3(10.85f,.017f,0),-90,4);
        Check(coins==ExhibitReward&&CurrentRoom==OceanId&&RoomPercent(OceanId)==0,"start at ocean entrance");
        Check(fieldKit&&fieldPrizes&&fieldRookie&&fieldJournal&&fieldBlast,"2D artwork loaded");
        Check(whaleMedal && tideGlint.shader.isSupported,"whale sticker and glint loaded");
        if(!capture)yield break;

        var dir=Path.GetFullPath(Path.Combine(Application.dataPath,"..",".."));
        string stillPath=Path.Combine(dir,"Screenshots","Ocean"),sequence=Path.Combine(dir,"OceanFrames");
        Directory.CreateDirectory(stillPath);
        if(!stills)Directory.CreateDirectory(sequence);
        var spots=Array.FindAll(room.Spots,s=>s.RoomId==OceanId);
        PuzzleCase fish=null,whale=null;
        foreach(var c in room.Exhibits)if(c.RoomId==OceanId){
            if(c.Id==10)whale=c;
            if(c.Id==12)fish=c;
        }
        Check(whale!=null&&fish!=null&&spots.Length==6&&sizes[OceanId]==26,"ocean task set");
        var track=new ReelAudio(OceanFrames);
        sound.OnRecord=track.Mix;tide.OnRecord=track.Mix;
        Time.captureFramerate=DemoRate;
        yield return end;
        for(int f=0;f<OceanFrames;f++){
            track.frame=f;
            OceanFrame(f,center,spots,fish,whale);
            yield return end;
            string photo=f switch {
                21=>"01-Hall",69=>"02-Broom",90=>"03-Swept",135=>"04-Cloth",
                158=>"05-Polish",184=>"06-Pick",232=>"07-Guide",258=>"08-Fit",
                318=>"09-Fish",385=>"10-Whale",410=>"11-Snap",422=>"12-Reward",
                475=>"13-Restored",520=>"14-Open",_=>null
            };
            if(stills&&photo==null)continue;
            var pixels=ScreenCapture.CaptureScreenshotAsTexture();
            if(photo!=null)File.WriteAllBytes(Path.Combine(stillPath,photo+".png"),pixels.EncodeToPNG());
            if(!stills)File.WriteAllBytes(Path.Combine(sequence,$"Frame-{f:0000}.jpg"),pixels.EncodeToJPG(94));
            Destroy(pixels);
        }
        Check(RoomPercent(OceanId)==100 && roomPaid[OceanId] && coins==9*ExhibitReward+RoomReward,
            "eight exhibits and one bonus");
        foreach(var s in spots)Clean(s,s.RequiredTool,2);
        Check(!AwardCompletion(OceanId,null)&&coins==370,"no duplicate payments");
        previewLedger=true;
        yield return end;
        var ledger=ScreenCapture.CaptureScreenshotAsTexture();
        File.WriteAllBytes(Path.Combine(stillPath,"15-Ledger.png"),ledger.EncodeToPNG());
        Destroy(ledger);
        Time.captureFramerate=0;
        sound.OnRecord=null;tide.OnRecord=null;
        if(!stills)track.Save(Path.Combine(sequence,"Ocean.wav"));
        Debug.Log($"OCEAN_CAPTURE_OK  cleaned={swept[OceanId]}  fitted={placed[OceanId]}  coins={coins}");
        Application.Quit(0);
    }

    void OceanFrame(int f,Vector3 center,CleanupSpot[] spots,PuzzleCase fish,PuzzleCase whale){
        void Brush(CleanupSpot s,int age){
            if(age==0){
                tool=s.RequiredTool;
                var at=s.transform.position;
                var feet=at+(tool==MuseumTool.Broom?Vector3.right*1.28f:-s.transform.forward*1.17f);
                feet.y=.017f;
                Look(feet,at);
                Check(targetSpot==s,"aim at "+s.name);
            }
            if(age>=10&&!s.Finished)ScrubTarget(targetSpot,1f/DemoRate);
            else working=false;
            if(s.Finished)Aim();
        }
        void FinishPiece(RelicPiece p){
            Check(Full&&station==p.Case&&station.Fits(p),"socket "+p.name);
            Interact();
            Check(p.Fitted&&!Full,"installed "+p.name);
            Aim();
        }
        void Ready(RelicPiece p){
            Check(Grab(p)&&StudyExhibit(p.Case,p),"prepare "+p.name);
        }
        void Face(PuzzleCase c,float strength){
            var bounds=c.Parts[0].GetComponent<Renderer>().bounds;
            foreach(var p in c.Parts)bounds.Encapsulate(p.GetComponent<Renderer>().bounds);
            var aim=Vector3.Lerp(c.Parts[^1].StartPoint,bounds.center+Vector3.up*(c.Big?.18f:.05f),strength);
            eyes.transform.LookAt(aim);Aim();
        }
        if(f<46){
            moving=true;
            Look(center+new Vector3(11.06f-f*.061f,.017f,0),center+Vector3.up*1.1f);
        }else if(f<109){
            moving=false;Brush(spots[3],f-46);
        }else if(f<175){
            Brush(spots[4],f-109);
        }else if(f==175){
            Check(swept[OceanId]==2,"swept and wiped");
            Check(FindOnFloor(fish.Parts[0]),"find butterflyfish");
        }else if(f==195){
            Interact();Aim();Check(carried==fish.Parts[0],"pick butterflyfish");
        }else if(f==211){
            Check(StudyExhibit(fish,carried),"show first guide");
        }else if(f==244){
            FinishPiece(fish.Parts[0]);
        }else if(f==270){
            fastForwardOcean=true;
            Ready(fish.Parts[1]);FinishPiece(fish.Parts[1]);
            fastForwardOcean=false;
            Ready(fish.Parts[2]);
        }else if(f==295){
            FinishPiece(fish.Parts[^1]);
            Check(coins==60,"+30 fish");
        }else if(f>=303&&f<355){
            Face(fish,Mathf.SmoothStep(0,1,(f-303)/12f));
        }else if(f==355){
            fastForwardOcean=true;
            foreach(var s in spots)if(!s.Finished)Clean(s,s.RequiredTool,2);
            foreach(var c in room.Exhibits)if(c.RoomId==OceanId)
                foreach(var p in c.Parts)if(!p.Fitted&&p!=whale.Parts[^1]){
                    Ready(p);FinishPiece(p);
                }
            fastForwardOcean=false;
            Check(RoomPercent(OceanId)==97&&coins==240,"one remaining socket");
            Check(FindOnFloor(whale.Parts[^1]),"find whale piece");
        }else if(f==369){
            Interact();Aim();Check(carried==whale.Parts[^1],"pick whale piece");
        }else if(f==377){
            Check(StudyExhibit(whale,carried),"whale guide");
        }else if(f==398){
            FinishPiece(whale.Parts[^1]);
            Check(coins==370&&RoomPercent(OceanId)==100,"+30 whale and +100 room");
        }else if(f>=406&&f<452){
            Face(whale,Mathf.SmoothStep(0,1,(f-406)/12f));
        }else if(f>=452){
            float t=Mathf.SmoothStep(0,1,(f-452)/75f);
            moving=f<515;
            Look(center+new Vector3(10.82f-2.87f*t,.017f,0),center+Vector3.up*(2.33f-.8f*t));
        }
    }
}
