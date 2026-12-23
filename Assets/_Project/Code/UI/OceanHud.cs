using UnityEngine;

public sealed partial class MuseumGame
{
    static readonly Color DeepSea=new Color32(14,51,78,255), Lagoon=new Color32(72,234,221,255);
    void Medal(float cx,float cy,float size){
        GUI.DrawTexture(new Rect(cx-size/2,cy-size/2,size,size),whaleMedal,ScaleMode.ScaleToFit);
    }
    void OceanMeter(float x,float y,float p){
        // Sit below the visible dirt, not on the line the cloth is wiping.
        float top=y+100;
        Panel(x-101,top,202,30,DeepSea,15);
        Panel(x-91,top+10,128,10,new Color(.18f,.39f,.51f),6);
        if(p>0){
            float w=128*p;
            Panel(x-91,top+10,w,10,Lagoon,5);
            Panel(x-89,top+11,Mathf.Max(0,w-3),3,FieldPage,2);
            Icon("sparkle",x-102+w,top+3,22);
        }
        FieldText(x+39,top,59,29,Mathf.FloorToInt(p*100)+"%",17,FieldPage,true);
    }
    void DrawOceanFeedback(){
        float cx=W*.5f,cy=H*.5f;
        float age=Time.time-washHit;
        if(age>=0&&age<1.05f){
            float k=Mathf.Clamp01(age*6),fade=Mathf.SmoothStep(0,1,(age-.8f)*4);
            float y=cy+114-24*k-20*fade;
            var save=TiltAt(cx,y,-4,k*(1-fade)+.15f*Mathf.Sin(k*Mathf.PI));
            Panel(cx-94,y-21,188,46,DeepSea,22);
            Panel(cx-90,y-18,180,38,Lagoon,19);
            Icon("check",cx-84,y-16,33);
            FieldText(cx-54,y-20,132,41,washed,23,DeepSea,true);
            GUI.matrix=save;
        }
        float t=(Time.time-tideHit)/.76f;
        if(t>=0 && t<1){
            Vector3 p=eyes.WorldToViewportPoint(tidePoint);
            if(p.z>0)TideBurst(W*p.x,H*(1-p.y),t,tideComplete?1.5f:1);
        }
        if(OceanPaying && Time.time>tidePayAt)TidePrize(Time.time-tidePayAt);
    }
    void TideBurst(float x,float y,float t,float power){
        float fade=Mathf.Sin(t*Mathf.PI);
        int n=power>1?22:13;
        for(int i=0;i<n;i++){
            float a=i*(2*Mathf.PI/n)+.12f;
            float r=power*(15+(65+42*(i%4))*(1-(1-t)*(1-t)));
            float u=x+Mathf.Cos(a)*r,v=y+Mathf.Sin(a)*r*.76f-25*t*t;
            if(i%3==0){
                float s=(i%2==0?28:18)*fade*power;
                Icon("sparkle",u-s*.5f,v-s*.5f,s);
            }else{
                float length=fade*(i%2==0?24:11);
                StampLine(u-Mathf.Cos(a)*length,v-Mathf.Sin(a)*length,length,a*Mathf.Rad2Deg,
                    i%2==0?Lagoon:FieldGold,4*fade);
            }
        }
    }
    void TidePrize(float elapsed){
        float cx=W*.5f;
        float arrive=Mathf.Clamp01(elapsed/.25f);
        float top=31-172*(1-arrive)*(1-arrive)-160*Mathf.SmoothStep(1,0,(tideEnd-Time.time)/.37f);
        float scale=(.94f+.06f*arrive+.1f*Mathf.Sin(arrive*Mathf.PI))*Mathf.Min(1,(W-606)/484);
        float left=cx-201;
        var save=TiltAt(cx,top+46,-1.5f,scale);
        Panel(left+2,top+6,421,92,FieldInk,18);
        Panel(left,top,421,93,FieldPage,18);
        Panel(left+4,top+4,413,85,DeepSea,15);
        Panel(left+302,top+10,107,73,FieldGold,12);
        if(bigCatch){
            float a=Mathf.Clamp01((elapsed-.09f)*5);
            var tilt=TiltAt(left+20,top+47,-9+25*(1-a),.8f+.2f*a+.3f*Mathf.Sin(a*Mathf.PI));
            Medal(left+21,top+47,128);
            GUI.matrix=tilt;
        }else{
            Prize(0,left-22,top,93);
            Icon("sparkle",left-15,top+2,30);
        }
        float labelX=left+79;
        FieldText(labelX,top+8,219,42,tideCaption+(bigCatch?"  100%":" 복원!"),27,FieldPage,true);
        string msg=doubleCatch?$"유물 +{ExhibitReward}    전시실 +{RoomReward}":bigCatch?"전시실 완성 보너스":"전시물 복원 보상";
        FieldText(labelX,top+47,219,32,msg,19,Lagoon,true);
        int pay=bigCatch?RoomReward+(doubleCatch?ExhibitReward:0):ExhibitReward;
        FieldText(left+304,top+13,103,66,"+"+pay,35,FieldInk,true);
        GUI.matrix=save;
        if(bigCatch && elapsed<1.24f){
            for(int i=0;i<34;i++){
                float t=(elapsed-.026f*(i%6));
                if(t<=0 || t>1)continue;
                float x=cx+(i%2==0?1:-1)*(245+t*(100+i%8*56));
                float y=64+260*t*t-Mathf.Sin(t*Mathf.PI)*((i*43)%105);
                if((x<319&&y<210)||(x>W-303&&y<84))continue;
                StampLine(x,y,12,360*t+i*27,i%3==0?Lagoon:i%3==1?FieldGold:FieldPage,6*(1-t));
            }
        }
        // The ledger already includes the award. These coins never alter its balance.
        int count=bigCatch?7:4;
        for(int i=0;i<count;i++){
            float t=(elapsed-.12f-i*(bigCatch?.064f:.125f))/.70f;
            if(t<=0||t>=1.27f)continue;
            float q=Mathf.Min(1,t);
            float x=Mathf.Lerp(cx+44,W-268,q)+Mathf.Sin(Mathf.PI*q)*(95+(i%3)*30);
            float y=Mathf.Lerp(H*.51f,44,q)-Mathf.Sin(Mathf.PI*q)*(75-22*(i%3));
            float size=42*Mathf.Min(1,t*12);
            var turn=TiltAt(x,y,q*315);
            Prize(0,x-size/2,y-size/2,size);
            GUI.matrix=turn;
            if(t>1)Icon("sparkle",x-23,y-26,46);
        }
    }
}
