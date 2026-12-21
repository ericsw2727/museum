using UnityEngine;

// Three die-cut portraits for the opening. Drawing coordinates are in pixels
// from the upper left. Everything is rasterised once at 2x, then downsampled.
public static class ComicForeman
{
    public static Texture2D Make(int face) => new Print().Draw(Mathf.Clamp(face,0,2));

    sealed class Print
    {
        const int W=512, K=2, S=W*K;
        const int Ink=0x352029, Edge=0x713626, Dark=0x914729, Shadow=0xb56533,
            Kraft=0xdf8c45, Tan=0xf5ad60, Cream=0xffdd91, Light=0xfff4c4,
            Tape=0xffb31b, Amber=0xef6517, White=0xfffdf4, Blush=0xf27652,
            Coral=0xf74240, Sea=0x2ac7be, Cool=0x98fafa, Petrol=0x12626c, Sky=0x55d5f1;
        readonly int[] pixels = new int[S*S];
        readonly float[] xs = new float[128];
        float xx,xy,ox,oy;
        bool edge;

        public Texture2D Draw(int mood)
        {
            for(int pass=0;pass<2;pass++){
                edge=pass==0;
                if(mood==0) Pose(0,0,0,0);
                if(mood==1) Pose(-10,.837f,8,17);
                if(mood==2) Pose(8,.89f,-11,15);
                Boots(mood);
                if(mood==0) Elbow();
                Body(mood);
                if(!edge) Expression(mood);
                Pose(0,0,0,0);
                if(mood==0){Hip();Thumb();Shine();}
                if(mood==1){Alarm();Panic();}
                if(mood==2){Tired();Broom();}
            }
            var output=new Color32[W*W];
            for(int y=0;y<W;y++)for(int x=0;x<W;x++){
                int a=0,r=0,g=0,b=0,at=(2*y)*S+2*x;
                for(int j=0;j<2;j++)for(int i=0;i<2;i++){
                    int c=pixels[at+j*S+i];
                    if(c==0)continue;
                    a++;r+=(c>>16)&255;g+=(c>>8)&255;b+=c&255;
                }
                output[(W-1-y)*W+x]=a==0?new Color32(255,255,255,0):
                    new Color32((byte)(r/a),(byte)(g/a),(byte)(b/a),(byte)((a*255+2)/4));
            }
            var image=new Texture2D(W,W,TextureFormat.RGBA32,true,false){
                name="반장 · "+mood,wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Trilinear};
            image.SetPixels32(output);
            image.Apply(true,true);
            return image;
        }

        // Rotate the box and the lid as one unit, independently from the arms.
        void Pose(float angle,float scale,float dx,float dy)
        {
            if(scale==0)scale=1;
            float a=angle*Mathf.Deg2Rad;
            xx=Mathf.Cos(a)*scale*K;xy=Mathf.Sin(a)*scale*K;
            ox=(220+dx)*K-220*xx+260*xy;
            oy=(260+dy)*K-260*xx-220*xy;
        }
        void Transform(float[] p){
            for(int i=0;i<p.Length;i+=2){
                float x=p[i],y=p[i+1];
                p[i]=x*xx-y*xy+ox;p[i+1]=x*xy+y*xx+oy;
            }
        }
        void Span(int y,float a,float b,int c){
            int from=Mathf.Max(0,Mathf.CeilToInt(a-.5f)),to=Mathf.Min(S,Mathf.CeilToInt(b-.5f));
            int start=y*S;
            for(int x=from;x<to;++x)pixels[start+x]=c;
        }
        void Fill(int c,float[] p){
            float lo=S,hi=0;
            for(int j=1;j<p.Length;j+=2){lo=Mathf.Min(lo,p[j]);hi=Mathf.Max(hi,p[j]);}
            int end=Mathf.Min(S,Mathf.CeilToInt(hi-.5f));
            for(int y=Mathf.Max(0,Mathf.CeilToInt(lo-.5f));y<end;y++){
                float line=y+.5f;int count=0;
                for(int i=0,j=p.Length-2;i<p.Length;j=i,i+=2){
                    if((p[i+1]>line)==(p[j+1]>line))continue;
                    float hit=p[i]+(line-p[i+1])*(p[j]-p[i])/(p[j+1]-p[i+1]);
                    int n=count++;
                    while(n>0&&xs[n-1]>hit){xs[n]=xs[n-1];n--;}
                    xs[n]=hit;
                }
                for(int n=0;n+1<count;n+=2)Span(y,xs[n],xs[n+1],c);
            }
        }
        void Cap(float x,float y,float r,int c){
            int stop=Mathf.Min(S,Mathf.CeilToInt(y+r));
            for(int i=Mathf.Max(0,Mathf.FloorToInt(y-r));i<stop;i++){
                float h=i+.5f-y,rr=r*r-h*h;
                if(rr>0){float w=Mathf.Sqrt(rr);Span(i,x-w,x+w,c);}
            }
        }
        void Stroke(int c,float thickness,float[] p,bool close){
            float r=thickness*.5f*K;
            for(int i=0,j=p.Length-2;i<p.Length;j=i,i+=2){
                float x=p[i],y=p[i+1],a=p[j],b=p[j+1];
                Cap(x,y,r,c);
                if(!close&&i==0)continue;
                float dx=x-a,dy=y-b,len=Mathf.Sqrt(dx*dx+dy*dy);
                if(len<.01f)continue;
                float u=r*dy/len,v=-r*dx/len;
                Fill(c,new[]{a+u,b+v,x+u,y+v,x-u,y-v,a-u,b-v});
            }
        }
        // P and L include a white sticker rim. D and F are internal print details.
        void P(int c,params float[] p){
            Transform(p);
            if(!edge)Fill(c,p);
            Stroke(edge?White:Ink,edge?24:8,p,true);
        }
        void L(int c,float w,params float[] p){
            Transform(p);Stroke(edge?White:c,edge?w+16:w,p,false);
        }
        void D(int c,float w,params float[] p){
            if(edge)return;Transform(p);Stroke(c,w,p,false);
        }
        void F(int c,params float[] p){
            if(edge)return;Transform(p);Fill(c,p);
        }
        void Dot(int c,float x,float y,float radius){
            if(!edge)Cap(x*xx-y*xy+ox,x*xy+y*xx+oy,radius*K,c);
        }
        void Eye(int c,float x,float y,float w,float h,float slant=0){
            float[] path=new float[56];
            for(int i=0;i<28;i++){
                float t=i*Mathf.PI/14,s=Mathf.Sin(t);
                path[i*2]=x+Mathf.Cos(t)*w+slant*s;
                path[i*2+1]=y+s*h;
            }
            F(c,path);
        }
        void Boots(int mood){
            P(Shadow,127,384,180,382,180,430,211,442,210,471,127,478,115,461,116,439,129,431);
            F(Tan,124,441,176,437,204,446,199,452,127,458);
            F(Kraft,123,461,205,454,205,467,130,473);
            D(Ink,5,123,461,206,453);
            D(Cream,4,135,445,167,442);
            if(mood==1) {
                P(Kraft,266,383,302,374,317,406,349,394,368,422,302,466,278,443);
                F(Cream,302,421,344,399,352,414,307,438);
                D(Ink,5,300,449,359,411);
            }else {
                P(Shadow,255,384,316,374,321,412,354,428,356,455,273,461,257,445);
                F(Tan,266,426,313,417,345,430,340,436,276,441);
                F(Kraft,276,446,348,440,351,450,275,456);
                D(Ink,5,269,444,351,438);
                D(Cream,4,277,429,303,425);
            }
        }
        void Elbow(){
            P(Shadow,90,282,59,283,19,352,47,393,85,364,64,347,104,313);
            F(Kraft,64,289,82,290,49,345,27,351);
            D(Ink,4,25,353,53,351,66,345);
        }
        void Body(int mood){
            // Folded ears and their corrugated undersides.
            if(mood!=2){
                P(Tan,110,146,49,116,20,46,91,75,139,126);
                F(Cream,28,54,87,79,112,115,91,101);
                F(Shadow,53,110,32,63,51,92,121,124,110,138);
                D(Edge,4,34,61,93,87,120,124);
                for(int i=0;i<5;i++)D(Edge,3,37+i*11,57+i*4.5f,39+i*11,63+i*4.5f);
            }else{
                P(Shadow,47,116,13,149,94,172,127,141,127,118);
                F(Tan,51,119,29,145,87,161,114,133);
            }
            P(Kraft,301,96,373,37,458,63,458,74,381,139);
            F(Cream,311,94,375,42,449,65,381,119);
            F(Tan,318,92,395,49,443,65,381,117);
            D(Edge,4,450,66,383,122);
            for(int i=0;i<6;i++)D(Edge,3,446-i*10,73+i*8,447-i*10,78+i*8);
            P(Shadow,48,111,303,92,387,120,392,388,126,415,68,381);
            F(Cream,54,112,304,96,380,119,105,144);
            F(Tan,61,112,292,101,369,119,105,139);
            F(Edge,53,119,68,127,90,357,119,383,122,407,72,379);
            F(Kraft,60,135,81,147,97,343,82,327);
            F(Cream,68,207,92,219,99,302,76,290);
            for(int i=0;i<8;i++)D(Edge,i%3==0?3:2,74+i*2.5f,231+i,76+i*2.5f,263+i);
            D(Edge,3,75,218,86,223);
            D(Edge,4,79,276,93,284);
            D(Edge,3,83,369,109,386);
            F(Kraft,105,142,383,122,387,384,128,411);
            F(Tan,109,146,371,126,376,312,343,361,129,387);
            F(0xffc87b,109,146,367,127,323,156,115,323);
            F(Cream,110,145,379,123,376,132,115,156);
            D(Ink,7,49,111,106,142,386,120);
            D(Ink,7,106,142,126,414);
            // Golden sealing tape, folded across the lid and torn off under the box.
            F(Amber,139,109,198,104,268,129,275,395,218,402,200,137);
            F(Tape,145,109,193,106,255,131,267,393,221,399,206,136);
            F(Cream,149,108,189,106,253,130,206,134);
            F(Light,207,139,254,135,255,143,208,148);
            F(0xffdd53,211,153,224,152,226,178,213,198);
            F(0xfee554,215,209,226,192,227,203,216,220);
            F(0xd95822,220,382,272,374,271,393,222,397);
            D(Edge,3,139,108,201,136,218,399);
            D(Edge,3,199,105,267,130,274,394);
            D(Edge,3,204,136,265,132);
            // Adhesive paper repairs and dot-screen shadows on the cardboard.
            for(int j=0;j<4;j++)for(int k=0;k<6-j;k++){
                Dot(0xc87841,137+k*9+(j%2)*4,349-j*9,2.35f-j*.29f);
                Dot(0xcf8042,370-k*8,158+j*8,1.55f);
            }
            F(Cream,126,362,190,355,193,390,128,397);
            F(0xf0c078,324,352,386,346,387,376,326,383);
            D(Shadow,3,147,373,153,380,162,365);
            D(Shadow,3,174,365,186,374);
            D(Shadow,3,181,364,173,379);
            D(Shadow,3,334,364,352,361);
            D(Shadow,3,336,372,367,369);
            D(Edge,3,124,177,128,204);
            D(Shadow,3,328,171,348,167);
            if(mood==2){
                F(Shadow,106,141,124,146,142,181,136,193,157,219,139,211,130,189,133,179);
                F(Amber,203,142,236,165,228,186,250,168,262,177,260,144);
                D(Edge,3,202,144,236,165,228,186,250,168,262,177);
            }
        }
        void Expression(int mood){
            // Print blush behind the linework.
            Eye(Blush,164,292,27,11,-1);
            Eye(Blush,342,283,24,10,-1);
            for(int k=0;k<3;k++){
                D(Coral,3,152+k*9,298,156+k*9,287);
                D(Coral,3,331+k*9,288,335+k*9,278);
            }
            if(mood==0){
                // Asymmetric eyebrows and a wink.
                D(Shadow,16,141,206,183,193,201,201);
                D(Ink,13,140,200,181,187,200,195);
                D(Ink,13,285,193,312,180,347,188);
                Eye(Ink,182,251,23,31,1.5f);
                Eye(Edge,185,265,14,10);
                Dot(White,193,240,7.5f);
                Dot(Cream,175,260,3.8f);
                D(Ink,13,290,248,318,230,342,244);
                D(Ink,7,337,241,351,234);
                D(Ink,5,299,261,327,256);
                P(Ink,202,297,231,300,260,297,288,286,282,310,269,324,251,332,233,332,216,318);
                F(White,209,302,234,305,259,302,281,294,278,304,251,314,219,314);
                F(Blush,232,327,237,322,255,319,266,321,251,328);
                D(Ink,6,196,301,205,291);
                D(Ink,6,280,282,294,289);
            }else if(mood==1){
                D(Ink,13,140,197,155,171,183,166);
                D(Ink,13,282,168,317,158,342,172);
                for(int i=0;i<2;i++){
                    float x=180+127*i,y=244-11*i;
                    Eye(Ink,x,y,48,57,3);
                    Eye(White,x,y,40,49,3);
                    Eye(0xffdeae,x-1,y+34,27,11,2);
                    Eye(White,x-1,y+26,33,15,2);
                    Eye(Ink,x+12,y-8,12,20,1);
                    Dot(White,x+16,y-15,3);
                    D(Ink,5,x-33,y+45,x-17,y+56);
                }
                P(Ink,193,359,196,315,206,295,218,282,239,277,256,279,273,293,285,313,289,350,283,366,269,361,249,355,227,356,210,364,200,366);
                F(White,207,306,222,286,245,282,264,292,270,302,240,299);
                F(Coral,201,350,216,329,237,326,248,331,263,328,280,338,282,358,253,350,221,352,202,360);
                D(0xffad99,5,213,342,227,336,236,336);
                D(Ink,5,300,295,306,310,306,327);
                D(Ink,5,179,319,177,338);
                D(Ink,4,140,182,148,163,166,157);
            }else{
                // Sloping eyelids, sleepless eyes and a crooked plaster.
                D(Ink,12,143,222,180,212,200,197);
                D(Ink,12,283,195,302,207,343,208);
                Eye(Ink,184,263,28,22);
                Eye(Ink,315,252,28,22);
                F(Tan,151,237,205,226,220,243,150,266);
                F(Tan,279,221,345,215,348,251,273,238);
                D(Ink,9,147,266,213,245);
                D(Ink,9,281,240,348,252);
                D(Edge,4,173,293,195,289);
                D(Edge,4,303,279,331,281);
                Dot(White,196,260,5);Dot(White,326,255,5);
                D(Ink,8,214,311,225,320,245,319,260,313,274,315,287,300);
                D(Edge,4,239,333,257,329);
                P(Cream,296,323,355,292,369,315,310,345);
                F(0xffb281,314,315,334,305,346,324,325,334);
                Dot(Shadow,312,329,2.3f);Dot(Shadow,352,308,2.3f);
                D(Edge,4,159,242,161,231);
                D(Edge,4,169,238,171,226);
                D(Edge,4,179,234,181,221);
                Drop(142,272,1.08f);
            }
        }
        void Drop(float x,float y,float s){
            P(Sky,x,y,x+15*s,y+29*s,x+14*s,y+42*s,x+5*s,y+50*s,x-7*s,y+48*s,x-15*s,y+40*s,x-15*s,y+30*s);
            D(White,5,x-5*s,y+25*s,x-9*s,y+34*s);
        }
        void Hip(){
            P(Kraft,55,386,78,362,116,344,134,348,139,357,133,367,152,365,161,377,153,389,156,405,148,410,144,423,101,434,78,418);
            F(Tan,77,373,114,351,130,353,130,359,94,379,142,369,153,375,124,394,88,398);
            D(Ink,5,102,380,137,365);
            D(Ink,5,116,396,153,387);
            D(Ink,5,121,411,151,406);
            P(Tape,43,381,63,373,94,418,71,431,58,423);
            F(Cream,53,383,61,381,71,396,62,401);
        }
        void Thumb(){
            // A big foreshortened gloved hand.
            P(Shadow,310,395,349,359,425,371,434,389,396,437,348,454,315,445);
            P(Ink,299,396,326,350,380,376,357,423);
            P(Tape,286,388,314,343,361,380,335,422);
            F(Cream,300,375,315,355,325,362,308,383);
            F(Amber,297,392,303,384,337,408,333,416);
            P(Tan,316,339,338,315,366,297,381,276,381,242,388,231,403,229,417,240,421,258,416,289,
                460,286,475,296,476,315,467,322,475,332,470,348,462,354,466,366,458,380,449,383,
                447,398,436,406,398,413,380,406,349,388,327,373);
            F(Cream,324,339,351,314,376,300,387,277,386,247,394,235,401,234,408,243,401,268,395,295,343,348);
            F(Kraft,345,360,362,374,385,379,393,396,430,395,442,387,441,396,429,403,400,406,377,398,353,383,330,365);
            F(Shadow,392,295,389,314,399,324,388,334,391,348,401,354,395,362,397,377,408,381,406,398,391,395,377,376,378,355,375,332);
            F(0xffc57b,406,294,459,290,470,300,468,311,456,316,402,317,397,307);
            D(Ink,6,417,289,398,292,391,303,394,315,405,322,466,320);
            D(Ink,6,403,323,394,332,396,346,406,353,464,352);
            D(Ink,6,407,354,400,365,404,376,414,383,449,381);
            D(Ink,6,415,383,411,396,417,408);
            D(Cream,5,405,300,460,297);
            D(Cream,5,406,333,458,332);
            D(Cream,4,415,364,448,362);
            D(Edge,5,353,347,371,325,391,315);
            D(Edge,4,371,324,376,338,377,351);
            D(Light,4,391,241,393,255);
        }
        void Spark(float x,float y,float w){
            P(0xffd020,x,y-w,x+.29f*w,y-.25f*w,x+.85f*w,y,x+.24f*w,y+.23f*w,
                x,y+w,x-.24f*w,y+.25f*w,x-.85f*w,y,x-.27f*w,y-.24f*w);
            F(White,x,y-.54f*w,x+.09f*w,y,x,y+.31f*w,x-.17f*w,y);
        }
        void Shine(){
            Spark(433,165,40);Spark(473,122,18);
            Spark(55,230,28);
            L(Ink,8,446,244,460,221);
            L(Ink,8,456,257,484,250);
        }
        void Alarm(){
            // Recurring zigzag accents take the place of speech marks.
            P(Tape,348,78,371,23,393,42,429,15,425,51,468,38,424,99,410,71,382,92,378,60);
            L(Ink,8,29,164,36,186,21,197,30,212);
            L(Ink,8,446,126,457,114,465,130,482,120);
            Drop(89,132,.92f);Drop(57,115,.55f);Drop(411,145,.88f);
        }
        void Panic(){
            // Open paws with the folded fingers spread in two directions.
            P(Tape,100,332,143,310,162,342,151,363,123,373);
            F(Amber,130,360,154,339,155,352,136,366);
            P(Tan,88,341,59,333,28,308,26,294,37,285,60,295,23,254,23,240,35,233,51,240,79,269,
                60,220,67,206,83,205,93,215,110,259,125,237,140,239,146,252,137,277,147,300,134,327,109,343);
            F(Kraft,33,296,54,299,77,308,96,298,108,275,116,291,131,283,141,301,125,326,104,339,88,335,65,327,31,305);
            F(Cream,29,245,34,238,43,242,68,273,61,278);
            F(Cream,67,220,73,211,80,213,97,262,90,265);
            D(Ink,6,60,295,72,300);
            D(Ink,6,77,269,87,278);
            D(Ink,6,110,257,111,273);
            D(Ink,6,132,283,114,287,101,302);
            D(Edge,4,91,315,88,325);
            P(Amber,317,281,351,313,405,290,398,265,366,243);
            F(Tape,326,281,363,250,387,265,347,302);
            P(Kraft,337,253,323,233,320,213,330,206,342,208,355,224,365,169,375,160,390,162,397,176,392,213,
                425,180,442,175,453,185,451,199,422,230,461,216,475,224,477,239,466,249,430,265,401,282,371,280);
            F(Tan,328,218,333,211,350,226,358,236,369,181,383,168,390,174,384,223,408,208,436,181,445,186,
                443,196,414,233,430,235,468,225,447,245,408,255,394,263,369,263,344,249);
            F(Cream,377,173,389,170,382,206,373,211);
            F(Cream,421,197,439,182,444,190,414,218,409,213);
            D(Ink,6,356,224,360,235);
            D(Ink,6,391,213,384,226);
            D(Ink,6,422,230,406,237);
            D(Ink,5,345,240,367,242,379,256);
            D(Edge,4,399,248,409,255);
            L(Ink,7,159,392,177,410,202,403);
            L(Ink,7,165,411,176,426);
            L(Ink,7,396,310,418,307,437,283);
            L(Ink,7,420,321,437,310);
        }
        void Tired(){
            P(Shadow,63,294,29,338,25,407,47,416,68,396,64,352,84,334);
            F(Tan,65,300,38,340,32,384,45,380,52,349,72,322);
            D(Edge,4,37,347,57,353);
            P(Tape,24,385,64,379,71,402,24,410);
            P(Tan,26,405,61,398,77,406,83,429,76,438,65,437,61,451,37,455,24,440);
            D(Ink,5,65,437,60,419);
            D(Ink,5,47,450,45,432);
            // Long comic sigh.
            L(Ink,11,121,114,106,91,122,73,108,50);
            L(Ink,10,157,112,142,81,157,66,146,24);
            L(Ink,9,191,100,179,80,192,56);
            Drop(52,199,.96f);
        }
        void Broom(){
            P(Shadow,279,370,320,352,354,375,341,422,308,439,266,405);
            F(Tan,286,376,316,361,343,376,308,391);
            P(Tape,290,381,317,348,344,362,320,405);
            L(Ink,26,326,474,420,209);
            D(Petrol,17,326,474,420,209);
            D(Sea,10,323,473,416,209);
            D(Cool,4,328,450,403,243);
            P(Tape,349,174,356,89,375,90,380,106,387,95,421,101,417,125,434,104,458,114,470,137,479,128,494,139,445,210);
            F(Amber,353,153,376,164,402,171,457,182,445,204,352,177);
            F(Cream,361,99,372,97,366,141,358,147);
            F(Cream,388,102,405,104,388,145,379,143);
            F(Cream,440,113,453,118,438,147,425,139);
            D(Edge,4,382,110,376,131);
            D(Edge,4,416,125,402,158);
            D(Edge,4,437,130,422,159);
            D(Edge,4,473,137,451,163);
            D(Edge,4,447,139,435,151);
            P(Petrol,345,151,468,195,456,231,440,238,348,206,335,194);
            F(Sea,344,171,452,210,446,226,349,192);
            P(Coral,347,146,474,190,467,207,340,163);
            D(0xffae72,4,357,155,420,177);
            D(Cool,4,356,182,385,192);
            P(Kraft,327,347,346,331,382,334,402,349,397,367,403,376,396,388,395,399,383,409,366,411,347,406,330,393,319,369);
            F(Tan,330,349,347,336,378,339,395,351,390,361,396,376,387,396,367,398,334,385,324,361);
            D(Ink,6,397,366,363,356,350,361);
            D(Ink,6,393,386,366,379,353,380);
            D(Cream,5,358,342,385,349);
            D(Cream,4,360,365,375,369);
            D(Ink,5,345,337,335,358,343,370,354,365);
            L(Ink,6,421,353,427,342,419,329);
            L(Ink,6,427,380,439,366);
        }
    }
}

