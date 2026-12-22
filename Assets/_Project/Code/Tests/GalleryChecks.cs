using System;
using System.Collections;
using System.IO;
using UnityEngine;

// Opt-in Windows player walkthrough. Uses the same targeting, pickup, snap and cleanup code as play.
public sealed partial class MuseumGame
{
    IEnumerator RunChecks(){
        var walk=Walkthrough();
        while(true){
            bool more;
            try { more=walk.MoveNext(); }
            catch(Exception e){Debug.LogException(e);Application.Quit(1);yield break;}
            if(!more)break;
            yield return walk.Current;
        }
        Debug.Log("MUSEUM_SMOKE_OK");Application.Quit(0);
    }

    void Look(Vector3 feet, Vector3 point){
        controller.enabled=false;
        controller.transform.SetPositionAndRotation(feet,Quaternion.identity);
        controller.enabled=true;
        eyes.transform.LookAt(point);
        Physics.SyncTransforms();Aim();
    }
    void Check(bool result,string label){
        if(!result)throw new InvalidOperationException(label+"; ray hit "+(focus?focus.name:"nothing"));
        Debug.Log("PASS "+label);
    }
    void Photo(string title){
        string folder=Path.Combine(Application.dataPath,"..","..","Screenshots","Opening");
        Directory.CreateDirectory(folder);
        var pixels=ScreenCapture.CaptureScreenshotAsTexture();
        File.WriteAllBytes(Path.Combine(folder,title+".png"),pixels.EncodeToPNG());
        Destroy(pixels);
    }
    // Choose a point on the front of the assembly by testing ordinary camera rays.
    // This also catches a fragment hidden behind another, or an unpickable thin tine.
    void Study(PuzzleCase c,int index){
        var feet=new Vector3(c.Pin.position.x,.01f,1.65f);
        var eye=feet+Vector3.up*1.56f;
        var wished=c.Parts[index].Socket;
        int visible=0;float best=float.PositiveInfinity;Vector3 target=default;
        for(int y=1;y<=58;y++){
            for(int x=-28;x<=28;x++){
                var local=new Vector3(x*.023f,y*.023f,-.31f);
                var world=c.Pin.TransformPoint(local);
                if(c.Trace(new Ray(eye,world-eye))!=index)continue;
                visible++;
                float d=(local-wished).sqrMagnitude;
                if(d<best){best=d;target=world;}
            }
        }
        Check(visible>=9,c.Name+" "+index+" visible on front ("+visible+")");
        Look(feet,target);
        Check(station==c && c.Near && c.Hover==index,"3D guide selects "+index);
    }

    void Locate(RelicPiece p){
        var v=p.transform.position;
        for(int j=0;j<8;j++){
            float a=Mathf.PI*.25f*j;
            var feet=new Vector3(v.x+Mathf.Sin(a)*1.32f,.01f,v.z-Mathf.Cos(a)*1.32f);
            if(Mathf.Abs(feet.z)>5.94f||Mathf.Abs(feet.x)>6.2f)continue;
            if(Physics.CheckSphere(feet+Vector3.up*.68f,.28f,WorldMask,QueryTriggerInteraction.Ignore)){
                // Exclude the previous player position before trying the next approach.
                if((controller.transform.position-feet).sqrMagnitude>.45f)continue;
            }
            Look(feet,v);
            if(focus==p.transform)break;
        }
        Check(focus==p.transform,p.Label+" reachable on floor "+p.Order);
    }

    IEnumerator Walkthrough(){
        var end=new WaitForEndOfFrame();
        yield return new WaitForSeconds(.62f);
        Check(lesson==Lesson.Sweep && CurrentRoom==1 && !opening,"interactive start in workshop");
        bool Blocked()=>Physics.Raycast(new Vector3(0,1.5f,-5),Vector3.back,2.5f,WorldMask,QueryTriggerInteraction.Ignore);
        Check(Blocked(),"closed workshop doors block the exit");
        foreach(var p in room.Shards)if(p.GetComponent<Collider>().enabled||p.Fitted)
            throw new InvalidOperationException("loose before spill "+p.name);
        Check(room.Spots.Length==211 && !FirstWipe.gameObject.activeSelf && !room.Spots[7].gameObject.activeSelf,
            "damage hidden before tutorial");
        Upgrade(true);Check(coins==0 && boost==0,"upgrade requires funds");noticeUntil=0;
        yield return end;Photo("First-Start");
        Look(new(0,.02f,-1.84f),new(0,2.05f,-6.46f));
        yield return end;Photo("First-Closed");
        Look(new(0,.02f,-5.1f),new(0,1.7f,-9));
        for(int i=0;i<24;i++)controller.Move(Vector3.back*.15f);
        Check(CurrentRoom==1 && controller.transform.position.z>-6.4f,"capsule stopped at locked doors");
        Look(new(-2.93f,.012f,.14f),FirstSweep.transform.position);
        Check(targetSpot==FirstSweep,"tutorial first target");
        working=true;Sweep(FirstSweep,.62f);
        yield return new WaitForSeconds(.24f);yield return end;Photo("First-Sweep");
        Sweep(FirstSweep,1f);working=false;
        Check(Accident && opening && !gloveCamera.enabled,"sweeping triggers rookie mishap");
        mishap.Play();
        foreach(float cue in new[]{.59f,1.79f,1.91f,2.67f,3.27f,4.55f}){
            SpillFrame(cue);yield return end;Photo("Spill-"+Mathf.RoundToInt(cue*100));
        }
        EndCut();yield return end;Photo("First-Spill");
        Check(lesson==Lesson.Repair && !opening && Blocked(),"exit stays closed after spill");
        foreach(var piece in Practice.Parts){
            Locate(piece);
            if(piece.Order==0){
                Check(pointed==piece,"workshop hover name");yield return end;Photo("Name-01");
            }
            Interact();Check(carried==piece,"practice lift "+piece.Order);
            Study(Practice,piece.Order);
            if(piece.Order==2){
                yield return new WaitForSeconds(.32f);yield return end;Photo("First-Guide");
            }
            Interact();Check(!Full&&piece.Fitted,"practice installed "+piece.Order);
        }
        yield return new WaitForSeconds(.41f);
        Check(Practice.Complete&&lesson==Lesson.Wipe&&Blocked(),"repair unlocks last wipe only");
        Look(new(-4.28f,.015f,1.44f),FirstWipe.transform.position);
        Check(targetSpot==FirstWipe,"tutorial last target");
        Sweep(FirstWipe,2f);Check(!FirstWipe.Finished,"broom cannot wipe");
        tool=MuseumTool.Cloth;working=true;noticeUntil=0;
        Sweep(FirstWipe,.61f);yield return new WaitForSeconds(.25f);yield return end;Photo("First-Wipe");
        Sweep(FirstWipe,1);working=false;
        Check(lesson==Lesson.Unlocked&&Blocked()&&coins==110&&joined==5&&cleaned==2,"lesson reward and unlock");
        BeginOpening();
        Check(opening&&room.Exhibits.Count==261 && room.Shards.Count==853,"all 261 present before earthquake");
        music.Play();
        foreach(float cue in new[]{.18f,1.12f,1.71f,2.66f,3.26f,4.53f,6.17f,6.97f,7.98f,9.29f,11.62f,14.39f}){
            ShowFrame(cue);Physics.SyncTransforms();
            if(cue>2.5f)Check(!Blocked(),"passage open at "+cue);
            yield return end;Photo("Film-"+Mathf.RoundToInt(cue*100));
        }
        EnterMuseum();
        Check(!opening&&gloveCamera.enabled&&controller.enabled,"intro handed control to player");
        int countOnFloor=0;
        foreach(var shard in room.Shards)
            if(shard.Body.isKinematic&&!shard.Fitted && shard.GetComponent<Collider>().enabled &&
                (shard.transform.position-shard.Home).sqrMagnitude<.0001f && MuseumPlan.At(shard.Home)==shard.Case.RoomId)
                countOnFloor++;
        Check(countOnFloor==848,"848 fragments on both floors in home rooms");
        Check(Practice.Complete && !FirstWipe.gameObject.activeSelf && !FirstSweep.gameObject.activeSelf && coins==110,
            "first repair and cleaning survive quake");
        Check(CurrentRoom==0 && !Blocked(),"player handed off in lobby facing main hall");
        tool=MuseumTool.Broom;
        Aim();
        yield return new WaitForSeconds(.25f);yield return end;Photo("Start");

        Look(new(0,.01f,-12.25f),new(0,3.45f,-32));yield return end;Photo("00-Lobby");
        previewMap=true;yield return end;Photo("00-Map");previewMap=false;
        Look(new(0,.01f,-20.49f),new(0,4.24f,-36.7f));
        yield return end;Photo("00-Atrium");
        Look(new(0,.01f,-12.35f),new(9,2.58f,-12.1f));
        yield return end;Photo("00-Stairs");
        Look(new(0,MuseumPlan.Upper+.01f,-19.45f),new(2,7.8f,-36.7f));
        yield return end;Photo("00-Upper");
        Look(new(0,.01f,-16.6f),new(0,2.91f,-6.5f));
        yield return end;Photo("00-North");
        for(int id=2;id<=MuseumPlan.AdditionalRooms+1;id++){
            var c=MuseumPlan.Center(id);
            float s=Mathf.Sign(c.x);
            var feet=c+new Vector3(-s*10.85f,.01f,0);
            Look(feet,c+Vector3.up*1.90f);
            Check(CurrentRoom==id,"doorway view "+MuseumPlan.Sign(id));
            if(id==10||id==18||id==33||id==2){yield return end;Photo("Room-"+id);}
            if(id==10||id==18){
                Look(c+new Vector3(-s*3.78f,.01f,.18f),MuseumPlan.Display(id,3)+Vector3.up*1.29f);
                yield return end;Photo("Small-"+id);
            }
        }
        Look(new(0,.01f,-10.52f),new(0,1,-32));
        VerifyBuilding();
        Look(new(0,.01f,-5.56f),new(0,.409f,.47f));
        yield return end;Photo("01-Gallery");
        Check(room.Pieces.Length==15 && room.Cases.Length==3 && !Reopened,"three five-part displays");
        foreach(var c in room.Cases) Check(!c.Near && c.Complete==(c==Practice),"distant guide off "+c.Name);
        Look(new(0,.01f,-5.4f),new(0,.18f,-2.1f));
        yield return end;Photo("02-Scatter");
        var prank=room.Cases[2].Parts[3];
        Look(new(-.61f,.02f,-4.40f),room.HelperPosition+Vector3.up*.88f);
        Check(Grab(prank),"prank pickup");
        yield return new WaitForSeconds(.28f);Release(true);
        yield return new WaitForSeconds(.46f);
        yield return end;Photo("03-Prank");
        Check(notice!=null && notice.Contains("취급 주의"),"throw triggers foreman");
        prank.ReturnHome();noticeUntil=0;
        yield return new WaitForSeconds(.1f);
        Check(Vector3.Distance(prank.transform.position,prank.Home)<.01f,"recovery to same mixed position");
        // No fixed order. Jump across the three cases even with a partially assembled vase.
        int[] order={7,13,5,11,9,10,6,8,12,14};
        foreach(int n in order){
            var piece=room.Pieces[n];
            var c=piece.Case;
            Locate(piece);
            Interact();
            Check(carried==piece,"pickup "+n);
            if(n==7){
                Look(new(0,0,-1.03f),c.Pin.position+Vector3.up*.57f);
                Check(!c.Near && !Fit(),"distant fitting blocked");
                Study(room.Cases[2],2);
                Interact();Check(carried==piece&&joined==5&&coins==110,"wrong display rejected");
                Study(c,0);Interact();
                Check(carried==piece&&joined==5&&coins==110,"wrong socket rejected");
                noticeUntil=0;
                yield return new WaitForSeconds(.3f);yield return end;Photo("04-WrongSlot");
            }
            Study(c,piece.Order);
            if(n==7||n==13||n==2||n==8){
                noticeUntil=0;
                yield return new WaitForSeconds(.36f);
                yield return end;Photo("Guide-"+n);
            }
            int before=joined;
            Interact();
            Check(!carried&&piece.Fitted&&joined==before+1,"attach without workbench "+n);
            Check(!Grab(piece)&&!Fit(),"no double pickup or payout");
            if(n==7||n==6||c.Complete){
                yield return new WaitForSeconds(.54f);
                noticeUntil=0;Aim();yield return end;Photo("Fitted-"+n);
            }
        }
        yield return new WaitForSeconds(.35f);
        foreach(var p in room.Pieces){
            Check(Vector3.Distance(p.Case.Pin.TransformPoint(p.Socket),p.transform.position)<.001f &&
                  Quaternion.Angle(p.transform.rotation,Quaternion.identity)<.01f,"seam aligned "+p.name);
        }
        Check(!Reopened&&coins==270&&completed==3&&joined==15,"rewards correct, cleaning still required");
        var spot=room.Spots[0];
        Clean(spot,MuseumTool.Cloth,3f);
        Check(!spot.Finished&&spot.Progress==0,"wrong tool blocked");
        tool=MuseumTool.Broom;
        Look(new(-2.89f,.02f,-4.58f),spot.transform.position);
        Check(spot==targetSpot,"target debris");
        working=true;Sweep(spot,.61f);
        Check(spot.Progress>0&&spot.Progress<1,"gradual sweep");
        yield return new WaitForSeconds(.25f);yield return end;Photo("05-Broom");
        Sweep(spot,2f);working=false;
        int count=cleaned;
        Clean(spot,tool,1);
        Check(count==cleaned,"single clean payout");
        Upgrade(false);
        Check(boost==1&&coins==255,"fixed upgrade price and power");
        foreach(var s in room.Spots){
            if(s.Finished||s.RoomId!=1)continue;
            tool=s.RequiredTool;
            var p=s.transform.position;
            var feet=s==room.Spots[2]?new Vector3(p.x+1.52f,.02f,p.z+.22f):
                new Vector3(p.x,.02f,p.z-1.53f);
            Check(!Physics.CheckSphere(feet+Vector3.up*.8f,.26f,WorldMask,QueryTriggerInteraction.Ignore),"standing area clear");
            Look(feet,p+Vector3.up*.05f);
            Check(targetSpot==s,"reachable "+s.name);
            if(tool==MuseumTool.Cloth){
                if(s==room.Spots[6]){
                    int before=coins;
                    Upgrade(true);
                    Check(coins==before-30 && (boost==1||boost==4),"random upgrade range and price");
                }
                noticeUntil=0;
                yield return new WaitForSeconds(.33f);yield return end;Photo("06-Glass");
            }
            Sweep(s,2f);
            if(s==room.Spots[3])Check(room.Spots[4].Finished,"multi-target sweep");
        }
        Check(cleaned==7&&!Reopened,"workshop cleanup does not open broken museum");
        yield return end;
        int done=0;
        foreach(var c in room.Exhibits){
            if(!c.Cut)continue;
            foreach(var piece in c.Parts){
                bool demo=c.RoomId==10&&c.Id==10&&piece.Order==2||c.RoomId==18&&c.Id==10&&piece.Order==1;
                if(!FindOnFloor(piece))throw new InvalidOperationException("pointer "+c.RoomId+" "+piece.name+" "+piece.Home);
                if(demo){noticeUntil=0;yield return end;Photo("Name-"+c.RoomId);}
                Interact();
                if(carried!=piece||!StudyExhibit(c,piece))
                    throw new InvalidOperationException("guide "+c.RoomId+" "+piece.name+" "+piece.Order);
                if(demo){noticeUntil=0;yield return new WaitForSeconds(.34f);yield return end;Photo("Match-"+c.RoomId);}
                Interact();
                if(!piece.Fitted||carried)throw new InvalidOperationException("fit "+piece.name);
                if(++done%32==0)yield return null;
            }
            Check(c.Complete,"restored "+c.RoomId+" "+c.Name);
        }
        yield return new WaitForSeconds(.45f);
        Check(cleaned==7&&joined==853&&completed==261&&!Reopened,"full collection still requires gallery cleaning");
        foreach(var s in room.Spots){
            if(s.RoomId==1)continue;
            tool=s.RequiredTool;
            var at=s.transform.position;
            var feet=at-s.transform.forward*(tool==MuseumTool.Broom?.62f:1.49f);
            feet.y=(s.RoomId>1?MuseumPlan.Center(s.RoomId).y:0)+.015f;
            Look(feet,at);
            if(CurrentRoom!=s.RoomId||targetSpot!=s||Physics.CheckSphere(feet+Vector3.up*.8f,.26f,WorldMask,QueryTriggerInteraction.Ignore))
                throw new InvalidOperationException("spot "+s.RoomId+" at "+at+" feet "+feet+" target "+(focus?focus.name:"none"));
            if(s.RoomId==2||s.RoomId==18){
                noticeUntil=0;yield return end;Photo("Work-"+s.RoomId+"-"+tool);
            }
            Clean(s,tool,2);
            if(cleaned%20==0)yield return null;
        }
        Check(cleaned==211&&joined==853&&completed==261&&Reopened,"all 261 exhibits repaired and 211 messes cleaned, reopened");
        Look(new(0,.02f,-.14f),new(0,1.74f,4.25f));
        yield return new WaitForSeconds(1.35f);yield return end;Photo("07-Open");
    }
}
