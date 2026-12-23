using System.Collections;
using UnityEngine;
using System.IO;
using System.Text;

// Optional 40-second walkthrough export. Capture both real-time comics in full,
// with jump cuts between inputs in the playable sections. No extra scene.
public sealed partial class MuseumGame
{
    const int DemoFrames=960, DemoRate=24, SoundRate=24000;
    sealed class ReelAudio{
        readonly float[] mix;
        public ReelAudio(int frameCount){mix=new float[frameCount*(SoundRate/DemoRate)];}
        public int frame;
        public void Mix(AudioClip clip,float volume){
            int first=frame*(SoundRate/DemoRate);
            var data=new float[clip.samples*clip.channels];
            if(!clip.GetData(data,0))return;
            int rate=clip.frequency,channels=clip.channels,samples=clip.samples;
            for(int i=0;first+i<mix.Length;i++){
                int n=(int)((long)i*rate/SoundRate);
                if(n>=samples)break;
                mix[first+i]+=data[n*channels]*volume;
            }
        }
        public void Save(string path){
            using(var writer=new BinaryWriter(File.Create(path))){
                void Tag(string tag)=>writer.Write(Encoding.ASCII.GetBytes(tag));
                Tag("RIFF");writer.Write(36+2*mix.Length);Tag("WAVE");
                Tag("fmt ");writer.Write(16);writer.Write((short)1);writer.Write((short)1);
                writer.Write(SoundRate);writer.Write(SoundRate*2);
                writer.Write((short)2);writer.Write((short)16);
                Tag("data");writer.Write(2*mix.Length);
                foreach(var s in mix)writer.Write((short)(Mathf.Clamp(s,-1,1)*32767));
            }
        }
    }

    IEnumerator RecordOpening(){
        string target=Path.Combine(Application.dataPath,"..","..","FirstShiftFrames");
        Directory.CreateDirectory(target);
        var end=new WaitForEndOfFrame();
        yield return end;
        var mix=new ReelAudio(DemoFrames);
        sound.OnRecord=mix.Mix;
        Time.captureFramerate=DemoRate;
        for(int frame=0;frame<DemoFrames;frame++){
            mix.frame=frame;
            try{
                DemoFrame(frame);
                if(frame==60)mishap.MixInto(mix.Mix);
                if(frame==478)music.MixInto(mix.Mix);
            }catch(System.Exception e){Debug.LogException(e);Application.Quit(1);yield break;}
            yield return end;
            var pixels=ScreenCapture.CaptureScreenshotAsTexture();
            File.WriteAllBytes(Path.Combine(target,$"Frame-{frame:0000}.jpg"),pixels.EncodeToJPG(94));
            Destroy(pixels);
        }
        Time.captureFramerate=0;sound.OnRecord=null;
        mix.Save(Path.Combine(target,"Opening.wav"));
        Debug.Log("MUSEUM_OPENING_RENDERED");Application.Quit(0);
    }
    void DemoFrame(int f){
        void Scrub(CleanupSpot spot,int age){
            if(spot.Finished){working=false;return;}
            working=true;
            if(age%6==0)sound.Play(tool==MuseumTool.Broom?"sweep":"wipe");
            Sweep(spot,1f/DemoRate);
            if(spot.Finished)working=false;
        }
        if(f<60){
            if(f==17)Look(new(-2.93f,.012f,.14f),FirstSweep.transform.position);
            if(f>=30)Scrub(FirstSweep,f-30);
        }else if(f<190){
            if(f==60 && !Accident)Scrub(FirstSweep,30);
            SpillFrame((f-60)/24f);
        }else if(f<406){
            if(f==190)EndCut();
            if(f<207)return;
            int n=f<262?0:f<292?1:f<322?2:f<352?3:4;
            int i=f-(n==0?207:232+30*n);
            bool longShot=n==0||n==4;
            if(i==0)Locate(Practice.Parts[n]);
            if(i==(longShot?15:6))Interact();
            if(i==(longShot?22:10))Study(Practice,n);
            if(i==(longShot?39:19))Interact();
        }else if(f<478){
            if(f==406)Look(new(-4.28f,.015f,1.44f),FirstWipe.transform.position);
            if(f==411)tool=MuseumTool.Cloth;
            if(f>=420)Scrub(FirstWipe,f-420);
            if(f==477)Check(lesson==Lesson.Unlocked,"recorded lesson");
        }else if(f<850){
            if(f==478)BeginOpening();
            ShowFrame((f-478)/24f);
        }else{
            if(f==850)EnterMuseum();
            if(f>=861&&f<875){
                float u=Mathf.SmoothStep(0,1,(f-861)/13f);
                eyes.transform.localRotation=Quaternion.Euler(16+17*u,0,0);Aim();
            }
            if(f>=875&&f<909)Scrub(room.Spots[199],f-875);
            if(f>=909){
                var c=MuseumPlan.Center(2);
                Look(c+new Vector3(10.87f-(f-909)*.062f,.013f,0),c+Vector3.up*.79f);
            }
        }
    }
}
