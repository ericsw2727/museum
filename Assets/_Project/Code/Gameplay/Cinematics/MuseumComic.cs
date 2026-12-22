using UnityEngine;

// Ink, paper, crop marks and speech are composited over the live Unity scene.
public sealed partial class MuseumGame
{
    void InkText(float x,float y,float w,float h,string value,int size,Color face,int thickness=4){
        for(int j=0;j<8;j++){
            float a=Mathf.PI*j/4;
            Label(x+Mathf.Cos(a)*thickness,y+Mathf.Sin(a)*thickness,w,h,value,size,InkLine,true);
        }
        Label(x,y,w,h,value,size,face,true);
    }
    void Dotted(float x,float y,float w,float h){
        GUI.DrawTextureWithTexCoords(new(x,y,w,h),dots,new(0,0,w/12,h/12));
    }
    void Talk(int face,string message,float age){
        float s=Mathf.Clamp01(age*5.3f);
        float enter=(1-s)*(1-s)*285;
        float bob=Mathf.Sin(age*5)*4;
        float x=W*.5f-313-enter,y=H-172+bob;
        var prev=GUI.matrix;
        GUIUtility.RotateAroundPivot(-1.8f,new Vector2(x+315,y+60));
        Panel(x+7,y+10,665,125,InkLine,27);
        Panel(x,y,665,125,InkLine,27);
        Panel(x+6,y+6,653,113,Stock,22);
        Panel(x+53,y-19,158,39,InkLine,8);
        Label(x+53,y-19,158,38,"박스 반장",20,SunGold,true);
        Label(x+39,y+19,602,97,message,26,InkLine,true);
        GUI.matrix=prev;
        float side=272+13*Mathf.Sin(s*Mathf.PI);
        float fx=x-203,fy=H-276+bob;
        GUIUtility.RotateAroundPivot(face==1?Mathf.Sin(age*38)*6f:-5+Mathf.Sin(age*4)*2,new(fx+side*.5f,fy+side*.5f));
        GUI.DrawTexture(new(fx,fy,side,side),faces[face],ScaleMode.ScaleToFit,true);
        GUI.matrix=prev;
    }
    void Crash(string txt,float x,float y,float size,float angle,float t){
        var prev=GUI.matrix;
        float scale=(1+.24f*Mathf.Exp(-6*t)*Mathf.Sin(t*19))*size;
        GUIUtility.RotateAroundPivot(angle,new Vector2(x,y));
        InkText(x-231,y+11-scale*.74f,473,scale*1.52f,txt,(int)scale,Coral,7);
        InkText(x-240,y-scale*.74f,473,scale*1.52f,txt,(int)scale,SunGold,6);
        GUI.matrix=prev;
    }
    void DrawOpening(){
        float t=frameTime;
        var saved=GUI.matrix;
        float edge=H*.052f;
        Panel(0,0,W,edge,InkLine,0);Panel(0,H-edge,W,edge,InkLine,0);
        Panel(0,0,13,H,InkLine,0);Panel(W-13,0,13,H,InkLine,0);
        Panel(13,edge,W-26,3,Stock,0);Panel(13,H-edge-3,W-26,3,Stock,0);
        Label(27,1,423,edge-2,Accident?"개관 전날    /    프롤로그   신입의 첫날":"개관 전날    /    제1화   마지막 한 컷",16,Stock);
        Label(W-226,1,224,edge-2,"SPACE    건너뛰기",15,SunGold,true);
        Panel(18,H-edge*.55f,W-36,4,new Color(1,.86f,.58f,.22f),2);
        Panel(18,H-edge*.55f,(W-36)*t/CutLength,4,SunGold,2);
        if(Accident){
            Dotted(14,edge+4,107,72);Dotted(W-147,H-edge-93,132,88);
            if(t<1.34f){
                Crash("쓱싹",W*.74f,H*.30f,46,8,t);
                Panel(41,edge+26,331,56,InkLine,13);
                Panel(45,edge+30,323,48,Stock,10);
                Label(45,edge+30,323,48,"신입!  거기만 쓸면 끝이야.",22,InkLine,true);
            }else if(t<1.80f){
                Crash("휙!",W*.30f,H*.26f,57,-12,t-1.34f);
            }else if(t<2.94f){
                Crash(t<2.38f?"톡!":"어어…",W*.812f,H*.25f,56,11,t-1.8f);
            }else{
                if(t<3.93f)Crash("쨍그랑!",W*.69f,H*.24f,73,-9,t-2.94f);
                if(t<3.09f)Panel(0,edge,W,H-2*edge,new Color(1,.88f,.57f,.52f*(1-(t-2.94f)/.15f)),0);
                if(t>3.47f)Talk(1,"아니, 먼지만 치우랬지… 백자까지?!",t-3.47f);
            }
            GUI.matrix=saved;return;
        }
        if(t<3.60f){
            for(int j=0;j<4;j++){
                float left=j%2==0?W*.135f:W*.865f;
                float h=j<2?H*.18f:H*.706f;
                int sign=j%2==0?1:-1;
                Panel(left+(sign<0?-51:0),h,55,4,Stock,0);
                Panel(left,h-(j<2?0:28),4,32,Stock,0);
            }
            Panel(W-264,edge+30,187,42,InkLine,7);
            Panel(W-246,edge+45,13,13,Coral,7);
            Label(W-213,edge+30,145,42,"개관 기념사진",18,Stock);
            Talk(0,"감쪽같네!  자, 이제 본관도 맡아 봐.",t);
            if(t>2.6f)Crash("찰칵!",W*.77f,H*.30f,50,9,t-2.6f);
            if(t>2.87f)Panel(0,0,W,H,new Color(1,1,.91f,Mathf.Max(0,1-(t-2.87f)*3)),0);
        }else if(t<5.70f){
            Crash("달그락…",W*.69f,H*.32f,44,8,t-3.60f);
            Talk(0,"신입…  또 빗자루 휘둘렀어?",t-3.6f);
        }else if(t<10.65f){
            int cut=t<7.69f?0:t<8.99f?1:2;
            float u=t-(cut==0?5.7f:cut==1?7.69f:8.99f);
            float strength=1-Mathf.SmoothStep(0,1,Mathf.Clamp01(t-9.65f));
            // Ink speed lines stay at the border so the impact remains legible.
            for(int i=0;i<54;i++){
                float a=i*Mathf.PI/27;
                Vector2 delta=new(Mathf.Cos(a)*W*.493f,Mathf.Sin(a)*H*.431f);
                delta/=Mathf.Max(Mathf.Abs(Mathf.Cos(a)),Mathf.Abs(Mathf.Sin(a)));
                Vector2 at=new Vector2(W*.5f,H*.5f)+delta;
                GUIUtility.RotateAroundPivot(Mathf.Atan2(delta.y,delta.x)*Mathf.Rad2Deg,at);
                float len=(32+Mathf.Repeat(i*33.14f,109)+12*Mathf.Sin(i+t*31))*strength;
                Panel(at.x-len,at.y,len,i%4==0?6:2,i%3==0?Stock:InkLine,0);
                GUI.matrix=saved;
            }
            Crash(cut==0?"쿠구구궁!":cut==1?"와장창!":"우당탕!",W*.72f,H*.24f,cut==0?69:84,-10,u);
            if(cut==0)Talk(1,"어, 이건 진짜 지진이다!",u);
            else{
                Panel(33,edge+21,204,48,InkLine,6);
                Label(33,edge+21,204,48,cut==1?"1F    고래와 바다":"2F    달 탐사",20,Stock,true);
                if(u<.14f)Panel(0,edge,W,H-2*edge,new Color(1,.86f,.49f,.22f*(1-u/.14f)),0);
            }
        }else{
            float u=t-10.65f;
            if(snapshot&&flashed&&u>1.26f){
                float e=Mathf.Clamp01((u-1.26f)*3);
                float pw=W*.26f,ph=pw*9/16,x=W-pw-58+(1-e)*400,y=edge+47;
                GUIUtility.RotateAroundPivot(6,new(x+pw/2,y+ph/2));
                Panel(x-15,y-15,pw+30,ph+63,InkLine,5);
                Panel(x-10,y-10,pw+20,ph+52,Stock,2);
                GUI.DrawTexture(new(x,y,pw,ph),snapshot);
                Label(x,y+ph,pw,42,"지진 3초 전",18,InkLine,true);
                GUI.matrix=saved;
            }
            if(t<13.1f)Talk(2,"관장님…   내일 오픈인데요.",u);
            else Talk(2,"백자만 멀쩡하네.  나머지도 부탁해!",t-13.1f);
            if(u<.55f)Panel(0,0,W,H,new Color(.96f,.84f,.65f,.82f*(1-u/.55f)),0);
        }
        if(t<3.6f||t>10.65f){
            Dotted(14,edge+4,107,72);
            Dotted(W-147,H-edge-93,132,88);
        }
        GUI.matrix=saved;
    }
}
