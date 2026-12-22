using UnityEngine;

// Artwork is packed into a few authored sheets. Insets keep adjacent sprites
// out of the filter footprint when drawing small stickers on a scaled HUD.
public sealed partial class MuseumGame
{
    Texture2D fieldKit,fieldRookie,fieldJournal,fieldBlast,fieldPrizes;
    Font printType;
    GUIStyle inkType;
    void LoadFieldKit(){
        fieldKit=Resources.Load<Texture2D>("FieldKit/Kit");
        fieldRookie=Resources.Load<Texture2D>("FieldKit/Rookie");
        fieldJournal=Resources.Load<Texture2D>("FieldKit/Journal");
        fieldBlast=Resources.Load<Texture2D>("FieldKit/Blast");
        fieldPrizes=Resources.Load<Texture2D>("FieldKit/Prizes");
        printType=Resources.Load<Font>("Lettering/Jua-Regular");
    }
    static readonly Rect[] kitRegions={
        new(3,14,501,486),new(511,14,460,486),new(989,14,546,493),
        new(0,523,501,490),new(510,526,509,491),new(1033,528,501,483)
    };
    static void Sheet(Texture2D art,Rect cut,float sheetWidth,float sheetHeight,float x,float y,float w,float h){
        float scale=Mathf.Min(w/cut.width,h/cut.height);
        float nw=cut.width*scale,nh=cut.height*scale;
        Rect area=new(x+(w-nw)*.5f,y+(h-nh)*.5f,nw,nh);
        Rect uv=new(cut.x/sheetWidth,1-cut.yMax/sheetHeight,cut.width/sheetWidth,cut.height/sheetHeight);
        GUI.DrawTextureWithTexCoords(area,art,uv,true);
    }
    void CrewStamp(int pose,float x,float y,float w,float h){
        Rect cut=pose==0?new(0,116,718,606):pose==1?new(724,0,722,724):new(1456,0,715,724);
        Sheet(fieldRookie,cut,2172,724,x,y,w,h);
    }
    void KitArt(int index,float x,float y,float w,float h){
        Sheet(fieldKit,kitRegions[index],1536,1024,x,y,w,h);
    }
    void Prize(int index,float x,float y,float side){
        Sheet(fieldPrizes,new(724*index+2,2,720,720),2172,724,x,y,side,side);
    }
    static Matrix4x4 TiltAt(float x,float y,float angle,float scale=1){
        var m=GUI.matrix;
        var p=new Vector3(x,y,0);
        GUI.matrix=m*Matrix4x4.TRS(p,Quaternion.Euler(0,0,angle),new Vector3(scale,scale,1))*Matrix4x4.Translate(-p);
        return m;
    }
    void StampLine(float x,float y,float width,float angle,Color tint,float thick=3){
        var p=TiltAt(x,y,angle);
        Panel(x,y,width,thick,tint,thick*.25f);GUI.matrix=p;
    }
    void FieldText(float x,float y,float w,float h,string value,int size,Color color,bool center=false){
        inkType??=new GUIStyle(){font=printType?printType:InterfaceFont,fontStyle=FontStyle.Normal};
        inkType.alignment=center?TextAnchor.MiddleCenter:TextAnchor.MiddleLeft;
        inkType.fontSize=size;inkType.normal.textColor=color;
        GUI.Label(new Rect(x,y,w,h),value,inkType);
    }
}
