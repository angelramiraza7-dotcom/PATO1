using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class DuckScapeSceneBuilder
{
    const int W=1600, H=900;
    const string Root="Assets/DuckScape";
    static Painter p;

    [MenuItem("DuckScape/Rebuild detailed scenes (no characters)")]
    public static void Build()
    {
        Directory.CreateDirectory(Path.Combine(Application.dataPath,"DuckScape/Art/Backgrounds"));
        Directory.CreateDirectory(Path.Combine(Application.dataPath,"DuckScape/Scenes"));
        MakeBasement(); MakeKitchen(); MakeLivingRoom(); MakePond();
        AssetDatabase.Refresh();
        foreach(string n in new[]{"Sotano_Detallado","Cocina_Detallada","Sala_Detallada","Estanque_Detallado"}) ImportSprite(n);
        AssetDatabase.DeleteAsset(Root+"/Prefabs");
        AssetDatabase.DeleteAsset(Root+"/Art/Square.png");
        AssetDatabase.DeleteAsset(Root+"/Art/Circle.png");
        AssetDatabase.DeleteAsset(Root+"/Art/Triangle.png");
        CreateScene("01_Sotano","Sotano_Detallado","SÓTANO  •  NIVEL 1");
        CreateScene("02_Cocina","Cocina_Detallada","COCINA  •  NIVEL 2");
        CreateScene("03_Sala","Sala_Detallada","SALA PRINCIPAL  •  NIVEL 3");
        CreateScene("04_Estanque","Estanque_Detallado","DE VUELTA AL ESTANQUE");
        AssetDatabase.SaveAssets(); AssetDatabase.Refresh();
        Debug.Log("Duck'Scape: rebuilt four detailed, character-free scenes.");
    }

    static Color32 C(string hex){Color c;ColorUtility.TryParseHtmlString(hex,out c);return c;}
    static Color32 Mix(Color32 a,Color32 b,float t){t=Mathf.Clamp01(t);return new Color32((byte)Mathf.Lerp(a.r,b.r,t),(byte)Mathf.Lerp(a.g,b.g,t),(byte)Mathf.Lerp(a.b,b.b,t),255);}
    static void Begin(string file,string top,string bottom,int seed){p=new Painter(file,top,bottom,seed);}
    static void End(){p.Save();}

    sealed class Painter
    {
        readonly string file; readonly Color32[] px; readonly System.Random rng;
        public Painter(string f,string top,string bottom,int seed)
        {
            file=f; rng=new System.Random(seed); px=new Color32[W*H];
            Color32 a=C(top),b=C(bottom);
            for(int y=0;y<H;y++){float t=(float)y/(H-1);Color32 baseC=Mix(a,b,t);for(int x=0;x<W;x++){int n=rng.Next(-5,6);px[(H-1-y)*W+x]=new Color32((byte)Mathf.Clamp(baseC.r+n,0,255),(byte)Mathf.Clamp(baseC.g+n,0,255),(byte)Mathf.Clamp(baseC.b+n,0,255),255);}}
        }
        public void Save(){var tex=new Texture2D(W,H,TextureFormat.RGBA32,false);tex.SetPixels32(px);tex.Apply(false,false);File.WriteAllBytes(Path.Combine(Application.dataPath,"DuckScape/Art/Backgrounds/"+file+".png"),tex.EncodeToPNG());UnityEngine.Object.DestroyImmediate(tex);}
        void Put(int x,int y,Color32 c){if(x<0||x>=W||y<0||y>=H)return;int i=(H-1-y)*W+x;px[i]=c;}
        public void Rect(int x,int y,int w,int h,string color){Rect(x,y,w,h,C(color));}
        public void Rect(int x,int y,int w,int h,Color32 color){int x1=Mathf.Clamp(x,0,W),y1=Mathf.Clamp(y,0,H),x2=Mathf.Clamp(x+w,0,W),y2=Mathf.Clamp(y+h,0,H);for(int yy=y1;yy<y2;yy++){int idx=(H-1-yy)*W+x1;for(int xx=x1;xx<x2;xx++)px[idx++]=color;}}
        public void Line(int x1,int y1,int x2,int y2,string col,int width=2){Line(x1,y1,x2,y2,C(col),width);}
        public void Line(int x1,int y1,int x2,int y2,Color32 col,int width=2){int dx=Math.Abs(x2-x1),sx=x1<x2?1:-1,dy=-Math.Abs(y2-y1),sy=y1<y2?1:-1,err=dx+dy;while(true){Disc(x1,y1,Mathf.Max(1,width)/2,col);if(x1==x2&&y1==y2)break;int e2=2*err;if(e2>=dy){err+=dy;x1+=sx;}if(e2<=dx){err+=dx;y1+=sy;}}}
        public void Disc(int cx,int cy,int r,string col){Disc(cx,cy,r,C(col));}
        public void Disc(int cx,int cy,int r,Color32 col){r=Mathf.Max(1,r);for(int y=-r;y<=r;y++)for(int x=-r;x<=r;x++)if(x*x+y*y<=r*r)Put(cx+x,cy+y,col);}
        public void Ellipse(int cx,int cy,int rx,int ry,string col){Ellipse(cx,cy,rx,ry,C(col));}
        public void Ellipse(int cx,int cy,int rx,int ry,Color32 col){rx=Mathf.Max(1,rx);ry=Mathf.Max(1,ry);for(int y=-ry;y<=ry;y++){float xx=rx*Mathf.Sqrt(Mathf.Max(0,1f-(float)(y*y)/(ry*ry)));int e=(int)xx;for(int x=-e;x<=e;x++)Put(cx+x,cy+y,col);}}
        public void Ring(int cx,int cy,int rx,int ry,string col,int thick=4){for(int i=0;i<thick;i++){int ax=rx-i,ay=ry-i;if(ax>0&&ay>0)EllipseOutline(cx,cy,ax,ay,C(col));}}
        void EllipseOutline(int cx,int cy,int rx,int ry,Color32 col){int steps=Mathf.Max(40,rx*6);for(int i=0;i<steps;i++){float a=i*Mathf.PI*2/steps;Put(cx+(int)(Mathf.Cos(a)*rx),cy+(int)(Mathf.Sin(a)*ry),col);}}
        public void Poly(Vector2[] pts,string col){if(pts==null||pts.Length<3)return;int minX=W,maxX=0,minY=H,maxY=0;foreach(var v in pts){minX=Math.Min(minX,(int)v.x);maxX=Math.Max(maxX,(int)v.x);minY=Math.Min(minY,(int)v.y);maxY=Math.Max(maxY,(int)v.y);}minX=Mathf.Clamp(minX,0,W-1);maxX=Mathf.Clamp(maxX,0,W-1);minY=Mathf.Clamp(minY,0,H-1);maxY=Mathf.Clamp(maxY,0,H-1);for(int y=minY;y<=maxY;y++)for(int x=minX;x<=maxX;x++){bool inside=false;for(int i=0,j=pts.Length-1;i<pts.Length;j=i++){Vector2 a=pts[i],b=pts[j];if(((a.y>y)!=(b.y>y))&&(x<(b.x-a.x)*(y-a.y)/(b.y-a.y)+a.x))inside=!inside;}if(inside)Put(x,y,C(col));}}
        public void Glow(int cx,int cy,int radius,string color){Color32 c=C(color);for(int y=-radius;y<=radius;y++){int w=(int)(radius*Mathf.Sqrt(Mathf.Max(0,1f-(float)(y*y)/(radius*radius))));for(int x=-w;x<=w;x++){float d=Mathf.Sqrt(x*x+y*y)/radius;int xx=cx+x,yy=cy+y;if(xx<0||xx>=W||yy<0||yy>=H)continue;int i=(H-1-yy)*W+xx;float k=(1-d)*.18f;if(k<=0)continue;Color32 old=px[i];px[i]=new Color32((byte)Mathf.Clamp(old.r+c.r*k,0,255),(byte)Mathf.Clamp(old.g+c.g*k,0,255),(byte)Mathf.Clamp(old.b+c.b*k,0,255),255);}}}
        public void Wood(int x,int y,int w,int h,string baseColor,int seed)
        {
            Color32 b=C(baseColor);Rect(x,y,w,h,b);Rect(x,y,w,5,Mix(b,C("#E0B77C"),.25f));Rect(x,y+h-5,w,5,Mix(b,C("#171311"),.32f));
            var r=new System.Random(seed);
            for(int i=0;i<Mathf.Max(8,w/18);i++){int yy=y+r.Next(10,Mathf.Max(11,h-8));int x0=x+r.Next(2,Mathf.Max(3,w/8));int len=r.Next(Mathf.Max(8,w/3),Mathf.Max(9,w-4));Line(x0,yy,Mathf.Min(x+w-3,x0+len),yy,i%3==0?"#201913":"#D2A66E",r.Next(1,4));}
            for(int i=0;i<Mathf.Max(2,w/180);i++){int kx=x+r.Next(12,Mathf.Max(13,w-12)),ky=y+r.Next(10,Mathf.Max(11,h-10));Ellipse(kx,ky,9,4,"#573A27");Ellipse(kx,ky,5,2,"#9A7048");}
            for(int i=0;i<4;i++){Disc(x+16+i*11,y+14,3,"#35271E");}
        }
        public void Stone(int x,int y,int w,int h,string baseColor,int seed)
        {
            var r=new System.Random(seed);Rect(x,y,w,h,"#303137");Rect(x+3,y+3,w-6,h-6,baseColor);
            for(int yy=y+12;yy<y+h-8;yy+=55){int offset=((yy/55)%2)*34;for(int xx=x+12+offset;xx<x+w-15;xx+=94){int rw=r.Next(58,85),rh=r.Next(28,42),ny=yy+r.Next(-5,7);Rect(xx,ny,rw,rh,r.Next(2)==0?"#777675":"#6A6B6D");Line(xx+3,ny+2,xx+rw-4,ny+2,"#A39D91",2);Line(xx+5,ny+rh-3,xx+rw-3,ny+rh-3,"#444448",3);Disc(xx+rw/3,ny+rh/2,2,"#55565A");}}
        }
        public void Grain(int x,int y,int w,int h,int count,string light,string dark,int seed){var r=new System.Random(seed);for(int i=0;i<count;i++){int xx=x+r.Next(w),yy=y+r.Next(h),len=r.Next(12,95);Line(xx,yy,Mathf.Min(x+w-1,xx+len),yy+r.Next(-3,4),i%2==0?light:dark,r.Next(1,3));}}
        public void SaveLabel(int x,int y,int w,string text,string baseColor){Rect(x,y,w,34,"#292521");Rect(x+4,y+4,w-8,26,baseColor);for(int i=0;i<text.Length;i++){int xx=x+16+i*11;Line(xx,y+10,xx,y+24,"#E2D2AA",2);}}
    }

    static void MakeBasement()
    {
        Begin("Sotano_Detallado","#343B4B","#171B25",31);
        p.Stone(0,0,W,770,"#414754",31); p.Rect(0,770,W,130,"#302820");
        for(int y=780;y<900;y+=42){p.Line(0,y,W,y,"#181713",4);for(int x=((y/42)%2)*110;x<W;x+=220){p.Line(x,y,x,y+42,"#211C18",3);p.Grain(x+4,y+7,210,28,7,"#70533A","#2B211A",x+y);}}
        p.Wood(36,0,70,774,"#473628",71);p.Wood(1494,0,70,774,"#473628",72);p.Wood(0,92,W,32,"#473628",73);
        for(int i=0;i<12;i++){int x=70+i*128;p.Line(x,130,x+18,700,"#505052",2);p.Disc(x+18,700,4,"#68716A");}
        p.Glow(274,352,230,"#F3AF59");p.Glow(1390,226,180,"#F6C879");
        // Lantern and chains
        for(int i=0;i<10;i++)p.Line(235+i*11,0,235+i*11,105,"#17191D",3);
        p.Ellipse(286,116,44,55,"#28292B");p.Ellipse(286,116,30,40,"#E6A94E");p.Glow(286,116,100,"#F5C26C");p.Rect(267,68,38,10,"#40362A");p.Ring(286,63,14,13,"#A79A7B",4);
        // Shelf and stored jars
        p.Wood(92,317,468,32,"#805C3E",111);p.Wood(92,504,468,29,"#805C3E",112);
        for(int x=105;x<555;x+=150)p.Wood(x,350,22,154,"#583E2E",x);
        for(int i=0;i<7;i++){int x=116+i*60;p.Rect(x,382,38,104,i%2==0?"#775339":"#634838");p.Rect(x+5,389,28,88,"#382F2B");p.Rect(x+8,400,22,58,i%3==0?"#91A09A":"#9D7651");p.Rect(x+8,462,22,10,"#D1BD91");p.Rect(x+8,387,22,8,"#B49A6E");p.Disc(x+19,395,3,"#D5C59D");}
        // Crates with slats and iron corners
        p.Wood(110,650,215,118,"#765137",401);for(int i=0;i<4;i++)p.Line(119+i*52,660,119+i*52,759,"#35271D",6);p.Line(117,702,316,702,"#CAA16A",4);p.Line(118,748,317,748,"#4B3525",5);
        p.Wood(340,682,145,86,"#684832",402);p.Line(348,724,477,724,"#CAA16A",5);p.Line(382,691,382,760,"#3D2B21",4);
        // Cage bank with dimensional bars
        p.Rect(616,377,475,302,"#202229");p.Rect(628,391,451,275,"#4B4440");p.Rect(619,374,472,18,"#B3A387");p.Rect(619,674,472,19,"#4B4641");
        for(int x=641;x<1084;x+=27){p.Rect(x,398,9,270,"#AAA18E");p.Line(x+2,400,x+2,665,"#D2C8AE",2);p.Line(x+7,401,x+7,665,"#6D685F",2);}
        for(int y=445;y<660;y+=66)p.Rect(633,y,442,8,"#948B7B");
        p.Rect(807,501,88,122,"#302923");p.Ring(851,561,18,18,"#C4A96F",4);p.Rect(847,558,49,7,"#C4A96F");
        p.Rect(1140,330,205,438,"#252831");p.Rect(1152,341,181,415,"#58402F");p.Rect(1165,354,155,390,"#6A4A34");p.Wood(1152,341,181,415,"#644630",504);
        // Exposed pipework and valve
        p.Rect(1285,0,35,348,"#4D555A");p.Rect(1287,0,9,348,"#9CA09A");p.Rect(1318,277,282,31,"#4D555A");p.Rect(1324,279,268,8,"#A0A39C");
        p.Ring(1460,292,23,23,"#B8A779",5);p.Line(1437,292,1483,292,"#C8BC9A",4);p.Line(1460,269,1460,315,"#C8BC9A",4);
        // Bear traps on floor
        foreach(int cx in new[]{712,1040,1315}){int cy=815;p.Ellipse(cx,cy+12,82,25,"#111316");p.Ellipse(cx,cy,77,19,"#737B7E");p.Ring(cx,cy,69,13,"#C0C2B8",4);p.Ellipse(cx,cy,37,8,"#3E4548");for(int i=-5;i<=5;i++){int tx=cx+i*13;p.Poly(new[]{new Vector2(tx-8,cy-9),new Vector2(tx+8,cy-9),new Vector2(tx,cy-36)},"#B2B4AC");p.Line(tx,cy-32,tx,cy-14,"#E2DFD2",2);}p.Ring(cx-70,cy,9,10,"#A7A9A5",3);p.Ring(cx+70,cy,9,10,"#A7A9A5",3);}
        // Chains and cobwebs
        for(int i=0;i<6;i++){int x=790+i*15;p.Ring(x,130+i*15,7,10,"#77736A",3);p.Line(x,140+i*15,x+8,152+i*15,"#77736A",3);}
        for(int i=0;i<6;i++){p.Line(0,0,160+i*22,90,"#8C9292",2);p.Line(0,0,190+i*17,120,"#8C9292",1);}
        p.Save();
    }

    static void MakeKitchen()
    {
        Begin("Cocina_Detallada","#D4BFA3","#6E5542",57);
        // plaster and worn tile backsplash
        p.Rect(0,0,W,770,"#897563");p.Rect(0,170,W,420,"#B9A58D");
        for(int y=180;y<590;y+=67){p.Line(0,y,W,y,"#817567",3);for(int x=((y/67)%2)*60;x<W;x+=120){p.Line(x,y,x,y+67,"#817567",3);p.Rect(x+5,y+5,110,56,(x+y)%4==0?"#C7B59C":"#B8A58C");p.Line(x+9,y+10,x+108,y+10,"#D7C5A9",2);p.Rect(x+18,y+22,4,4,"#9D8C77");}}
        p.Glow(1437,227,250,"#F4D497");
        // window
        p.Rect(1250,93,257,242,"#4B3A30");p.Rect(1264,107,229,214,"#83A2AA");p.Rect(1270,114,217,200,"#B2C7BD");p.Poly(new[]{new Vector2(1270,280),new Vector2(1342,211),new Vector2(1413,276),new Vector2(1486,198),new Vector2(1486,314),new Vector2(1270,314)},"#718D81");
        for(int i=0;i<7;i++){int x=1282+i*29;p.Rect(x,119,8,189,"#E8D8B8");}
        p.Rect(1368,108,12,215,"#654E3D");p.Rect(1265,204,228,12,"#654E3D");
        // upper cupboards, detailed panels
        for(int i=0;i<7;i++){int x=65+i*204;p.Wood(x,45,183,173,i%2==0?"#745037":"#835A3A",100+i);p.Rect(x+14,59,155,143,"#5C432F");p.Rect(x+22,67,139,128,i%2==0?"#99704B":"#8B6648");p.Rect(x+34,79,115,103,i%2==0?"#806044":"#75543D");p.Line(x+40,85,x+40,177,"#B38B5D",3);p.Line(x+147,85,x+147,177,"#513A2C",4);p.Disc(x+147,132,5,"#D0B27D");}
        // rail and hanging cookware
        p.Line(170,258,1110,258,"#393634",10);p.Line(170,254,1110,254,"#B59A70",3);
        for(int i=0;i<6;i++){int x=260+i*150;p.Line(x,260,x,294,"#34302D",4);p.Ring(x,304,10,12,"#A6987E",3);}
        // pot, ladle, pan silhouettes
        p.Ellipse(260,358,57,29,"#38393A");p.Ellipse(260,347,52,23,"#8A9291");p.Ellipse(260,348,42,14,"#353839");p.Rect(210,335,100,9,"#424649");p.Ring(260,326,14,10,"#9B9B8D",4);
        p.Ellipse(565,333,54,14,"#353536");p.Line(615,330,703,305,"#423F3A",12);p.Line(620,328,700,305,"#A2A09A",3);
        p.Ellipse(790,351,47,16,"#4B4843");p.Line(827,347,889,329,"#584B40",10);p.Ring(790,342,10,8,"#A49B87",3);
        // counter and front cabinets
        p.Rect(0,594,W,34,"#D3B890");p.Rect(0,586,W,12,"#F0D8A9");p.Grain(0,590,W,26,400,"#E7D1AA","#8B6C4B",301);
        p.Rect(0,628,W,142,"#624735");
        for(int i=0;i<7;i++){int x=18+i*226;p.Wood(x,635,214,128,i%2==0?"#77543B":"#694A36",200+i);p.Rect(x+12,647,190,100,"#543D2F");p.Rect(x+20,655,174,83,i%2==0?"#8A6444":"#78563D");p.Rect(x+28,663,158,68,"#735238");p.Line(x+32,668,x+32,725,"#B18A5C",3);p.Line(x+181,668,x+181,725,"#4B3527",3);p.Disc(x+181,697,5,"#CCAD74");}
        // sink + tap
        p.Rect(964,564,288,20,"#494948");p.Ellipse(1108,577,105,20,"#575A59");p.Ellipse(1108,574,89,13,"#262A2A");p.Line(1099,564,1099,526,"#BCB8A8",8);p.Line(1099,526,1156,526,"#BCB8A8",8);p.Line(1156,526,1156,551,"#BCB8A8",7);p.Disc(1156,551,7,"#82908B");
        // stove/oven
        p.Rect(535,486,335,108,"#777977");p.Rect(548,498,309,83,"#4C4E4D");p.Rect(574,512,246,58,"#202527");p.Rect(585,520,224,40,"#546368");p.Rect(583,574,225,5,"#B5B0A2");
        for(int i=0;i<4;i++){int x=582+(i%2)*170,y=478+(i/2)*20;p.Ellipse(x,y,68,11,"#242726");p.Ellipse(x,y-2,43,5,"#8C8B80");}
        for(int i=0;i<5;i++)p.Disc(564+i*69,493,5,"#D8C191");
        // refrigerator
        p.Rect(20,270,166,317,"#9DA39D");p.Rect(29,280,148,299,"#CDD0C5");p.Rect(31,282,145,194,"#B8BEB8");p.Rect(40,290,126,178,"#C7CBC3");p.Line(34,482,172,482,"#767B78",5);p.Line(153,312,153,427,"#676A65",10);p.Disc(150,301,7,"#B1A481");p.Line(53,307,125,307,"#E1E1D5",3);
        // butcher block + knife, herbs, bottles
        p.Wood(207,545,232,40,"#9B6D43",344);p.Rect(222,523,194,20,"#D7C6A4");
        p.Poly(new[]{new Vector2(293,515),new Vector2(316,420),new Vector2(331,419),new Vector2(326,520)},"#B4C0BE");p.Rect(323,500,11,44,"#6B4931");p.Line(298,502,320,433,"#E8EFEB",4);
        for(int i=0;i<4;i++){int x=390+i*42;p.Rect(x,522,23,62,i%2==0?"#9B714D":"#738275");p.Rect(x+4,500,15,24,"#A48761");p.Rect(x+3,549,17,9,"#DDC89C");p.Ring(x+11,495,7,6,"#B59D73",3);}
        // floorboards
        p.Rect(0,770,W,130,"#5A4434");for(int y=780;y<900;y+=31){p.Line(0,y,W,y,"#33271F",4);for(int x=(y/31%2)*95;x<W;x+=190){p.Line(x,y,x,y+31,"#352920",3);p.Grain(x+6,y+5,180,20,7,"#876343","#34261E",x+y);}}
        p.Save();
    }

    static void MakeLivingRoom()
    {
        Begin("Sala_Detallada","#302D2D","#17191C",83);
        p.Rect(0,0,W,742,"#373330");
        // cabin wood panels, rails and grain
        for(int x=0;x<W;x+=153){p.Wood(x,0,145,742,x%2==0?"#594332":"#503B2D",x+77);p.Line(x+145,0,x+145,742,"#291F1B",8);p.Line(x+151,0,x+151,742,"#8C6848",3);}
        p.Rect(0,114,W,27,"#241F1C");p.Rect(0,514,W,20,"#251F1C");p.Rect(0,720,W,28,"#251F1C");
        p.Glow(1315,483,320,"#F08A3D");p.Glow(305,255,155,"#E0BB77");
        // window + drapes
        p.Rect(100,166,405,268,"#302C2A");p.Rect(114,180,377,240,"#768E92");p.Rect(122,188,361,224,"#A5B2A0");
        p.Poly(new[]{new Vector2(122,374),new Vector2(210,302),new Vector2(286,360),new Vector2(387,277),new Vector2(483,352),new Vector2(483,412),new Vector2(122,412)},"#64776E");
        p.Rect(292,183,13,235,"#514034");p.Rect(119,293,366,13,"#514034");
        for(int i=0;i<6;i++){int x=90+i*10;p.Line(x,157,x-18,440,"#684A38",7);}
        p.Poly(new[]{new Vector2(69,145),new Vector2(200,149),new Vector2(178,435),new Vector2(87,448)},"#6D4936");p.Poly(new[]{new Vector2(398,146),new Vector2(532,144),new Vector2(510,445),new Vector2(423,437)},"#6D4936");p.Line(90,164,177,424,"#A07250",4);p.Line(421,168,501,421,"#A07250",4);
        // fireplace stone surround and hearth
        p.Stone(1040,175,487,540,"#6D6963",520);p.Rect(1100,368,365,285,"#17191B");p.Rect(1118,385,330,254,"#292422");
        for(int i=0;i<16;i++){int x=1125+(i%4)*78,y=575+(i/4)*20;p.Poly(new[]{new Vector2(x,y),new Vector2(x+32,y-138),new Vector2(x+64,y)},"#E9702F");p.Poly(new[]{new Vector2(x+15,y),new Vector2(x+42,y-100),new Vector2(x+56,y)},"#F4B849");}
        p.Wood(1018,151,527,41,"#704B35",592);p.Line(1024,153,1539,153,"#B28051",6);
        // logs and embers
        p.Line(1160,625,1392,625,"#67462D",30);p.Line(1187,599,1371,643,"#855C38",18);for(int i=0;i<18;i++)p.Disc(1150+i*17,610+(i%3)*8,3,"#F5A146");
        // antlers on plaque
        p.Rect(728,95,178,130,"#473225");p.Rect(740,108,154,105,"#82583A");p.Ellipse(818,170,42,34,"#B19A75");p.Ring(818,170,44,36,"#E0CC9F",6);
        for(int side=-1;side<=1;side+=2){int sx=818+side*22,sy=152; p.Line(sx,sy,sx+side*65,83,"#DED0AF",10);p.Line(sx+side*40,112,sx+side*45,70,"#DED0AF",7);p.Line(sx+side*55,95,sx+side*82,60,"#DED0AF",7);p.Line(sx+side*25,128,sx+side*20,92,"#DED0AF",7);}
        // sofa and cushions, layered fabric texture
        p.Rect(514,496,521,181,"#3F4446");p.Rect(541,431,464,150,"#5A6466");p.Rect(561,445,428,117,"#707A78");p.Rect(519,551,514,123,"#586261");
        p.Rect(503,575,60,122,"#383D3D");p.Rect(988,575,60,122,"#383D3D");p.Poly(new[]{new Vector2(505,684),new Vector2(1043,684),new Vector2(1020,732),new Vector2(526,732)},"#332A24");
        for(int i=0;i<3;i++){int x=584+i*128;p.Rect(x,462,105,105,i==1?"#8C6250":"#806052");p.Rect(x+9,470,87,87,i==1?"#A2775C":"#9B7157");p.Line(x+16,478,x+16,548,"#C1956C",3);p.Line(x+91,478,x+91,548,"#62473B",3);p.Poly(new[]{new Vector2(x+15,496),new Vector2(x+87,496),new Vector2(x+77,519),new Vector2(x+23,519)},"#B28462");}
        for(int i=0;i<150;i++){int x=538+(i*37)%466,y=448+(i*53)%207;p.Disc(x,y,1,i%2==0?"#A6A397":"#353A3A");}
        // patterned rug
        p.Rect(275,706,876,117,"#633F38");p.Rect(293,717,840,95,"#9A6650");p.Rect(307,726,812,77,"#7A4D3E");
        for(int x=322;x<1100;x+=34){p.Poly(new[]{new Vector2(x,762),new Vector2(x+17,734),new Vector2(x+34,762),new Vector2(x+17,790)},"#D3AA79");p.Disc(x+17,762,4,"#563933");}
        p.Line(300,722,1128,722,"#D4AD7E",4);p.Line(300,807,1128,807,"#4C332E",4);
        // side table with lamp, books, bottles
        p.Wood(85,608,257,30,"#765138",744);p.Rect(106,637,22,91,"#4A3327");p.Rect(300,637,22,91,"#4A3327");
        p.Rect(133,548,118,57,"#423531");p.Rect(145,556,94,40,"#916746");p.Rect(155,562,70,27,"#D5C19A");
        p.Poly(new[]{new Vector2(178,543),new Vector2(210,465),new Vector2(245,543)},"#D2BC91");p.Line(210,542,210,584,"#534435",5);p.Glow(211,513,90,"#E6CB8B");
        p.Rect(263,565,27,40,"#806043");p.Rect(267,555,18,14,"#927553");p.Rect(267,582,18,7,"#D7C49A");
        // flooring
        p.Rect(0,747,W,153,"#4A372C");for(int y=758;y<900;y+=35){p.Line(0,y,W,y,"#241D18",4);for(int x=(y/35%2)*130;x<W;x+=260){p.Line(x,y,x,y+35,"#30251D",3);p.Grain(x+6,y+4,247,27,8,"#805D41","#2B211A",x+y);}}
        p.Save();
    }

    static void MakePond()
    {
        Begin("Estanque_Detallado","#B6D4D3","#47765E",109);
        // dawn sky, warm horizon and distant ridges
        p.Glow(1230,182,455,"#F7D391");p.Poly(new[]{new Vector2(0,490),new Vector2(215,337),new Vector2(410,449),new Vector2(672,289),new Vector2(942,467),new Vector2(1215,313),new Vector2(1600,474),new Vector2(1600,614),new Vector2(0,614)},"#728F83");
        p.Poly(new[]{new Vector2(0,525),new Vector2(250,446),new Vector2(442,500),new Vector2(683,405),new Vector2(965,520),new Vector2(1240,424),new Vector2(1600,506),new Vector2(1600,655),new Vector2(0,655)},"#557A66");
        // distant tree silhouettes
        var r=new System.Random(204);
        for(int i=0;i<45;i++){int x=r.Next(-30,W+20),baseY=r.Next(445,620),hh=r.Next(70,205),ww=r.Next(30,82);p.Rect(x-5,baseY-hh/3,10,hh/2,"#524E3D");for(int j=0;j<5;j++)p.Poly(new[]{new Vector2(x-ww/2+j*2,baseY-hh/3-j*12),new Vector2(x,baseY-hh+j*11),new Vector2(x+ww/2-j*2,baseY-hh/3-j*12)},"#3E6654");}
        // pond body and shore
        p.Poly(new[]{new Vector2(0,550),new Vector2(161,528),new Vector2(330,553),new Vector2(520,537),new Vector2(703,560),new Vector2(891,541),new Vector2(1084,559),new Vector2(1260,535),new Vector2(1440,554),new Vector2(1600,529),new Vector2(1600,803),new Vector2(0,811)},"#47755F");
        p.Poly(new[]{new Vector2(72,579),new Vector2(278,567),new Vector2(457,584),new Vector2(642,570),new Vector2(842,590),new Vector2(1045,570),new Vector2(1289,586),new Vector2(1515,567),new Vector2(1600,579),new Vector2(1600,796),new Vector2(0,801)},"#4D9B9D");
        p.Poly(new[]{new Vector2(163,618),new Vector2(380,599),new Vector2(578,617),new Vector2(773,602),new Vector2(972,621),new Vector2(1190,600),new Vector2(1435,621),new Vector2(1507,744),new Vector2(1360,822),new Vector2(247,823),new Vector2(117,733)},"#55A9AA");
        // water bands and shimmer
        for(int i=0;i<34;i++){int x=r.Next(160,1500),y=r.Next(624,799),len=r.Next(28,170);p.Line(x,y,x+len,y-r.Next(0,3),i%3==0?"#A4D0BE":(i%3==1?"#77BFC0":"#3E8F98"),r.Next(2,5));}
        for(int i=0;i<15;i++){int x=200+i*95,y=646+(i%4)*31;p.Line(x,y,x+45,y,"#D4DBB5",2);}
        // stones and bank grass
        for(int i=0;i<39;i++){int x=r.Next(-10,1610),y=r.Next(550,650),rx=r.Next(10,37),ry=r.Next(7,22);p.Ellipse(x,y,rx,ry,i%3==0?"#817D68":(i%3==1?"#9A9278":"#6B705F"));p.Ellipse(x-3,y-4,rx-4,Mathf.Max(3,ry-5),i%2==0?"#B2A98C":"#92917C");p.Line(x-rx/2,y-ry/3,x+rx/2,y-ry/3,"#D0C4A2",2);}
        // reeds, cattails, sedges
        for(int i=0;i<52;i++){int x=r.Next(-20,1620),baseY=r.Next(555,755),height=r.Next(50,220),lean=r.Next(-50,51);p.Line(x,baseY,x+lean,baseY-height,i%2==0?"#456B4B":"#64834F",r.Next(4,8));if(i%3==0){p.Line(x+lean,baseY-height+15,x+lean+25,baseY-height-18,"#A6A061",3);p.Ellipse(x+lean+1,baseY-height-22,7,19,"#73533E");}for(int j=0;j<2;j++)p.Poly(new[]{new Vector2(x,baseY-20-j*12),new Vector2(x+lean/2+(j==0?35:-30),baseY-height/2-j*10),new Vector2(x+3,baseY-25-j*12)},"#76955B");}
        // lilies and small pale flowers
        for(int i=0;i<11;i++){int x=210+i*117,y=706+(i%3)*27;p.Ellipse(x,y,38,12,"#6F9C62");p.Line(x,y,x+20,y-2,"#B1BF78",2);for(int j=0;j<5;j++){float a=j*Mathf.PI*2/5;p.Ellipse(x-18+(int)(Mathf.Cos(a)*7),y-11+(int)(Mathf.Sin(a)*4),7,4,"#F2E9C8");}p.Disc(x-18,y-11,3,"#D9B762");}
        // grassy foreground and flowers
        p.Rect(0,812,W,88,"#477252");for(int i=0;i<600;i++){int x=r.Next(W),y=r.Next(810,900),h=r.Next(8,36);p.Line(x,y,x+r.Next(-8,9),y-h,i%2==0?"#8BA866":"#526F4C",r.Next(1,4));}
        for(int i=0;i<28;i++){int x=r.Next(W),y=r.Next(816,886);p.Line(x,y,x+2,y-15,"#718B4F",2);p.Disc(x+2,y-17,4,i%2==0?"#E5D8A8":"#D99078");}
        p.Save();
    }

    static void ImportSprite(string name)
    {
        string path=Root+"/Art/Backgrounds/"+name+".png";
        AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceUpdate);
        var ti=(TextureImporter)AssetImporter.GetAtPath(path);
        ti.textureType=TextureImporterType.Sprite;ti.spritePixelsPerUnit=90;ti.alphaIsTransparency=false;ti.filterMode=FilterMode.Bilinear;ti.textureCompression=TextureImporterCompression.Uncompressed;ti.maxTextureSize=2048;ti.SaveAndReimport();
    }

    static void CreateScene(string sceneName,string imageName,string title)
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        var camGo=new GameObject("Cámara fija — escenario completo");var cam=camGo.AddComponent<Camera>();cam.orthographic=true;cam.orthographicSize=5;cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=C("#1A1A1A");camGo.tag="MainCamera";camGo.transform.position=new Vector3(0,0,-10);
        var env=new GameObject("Fondo detallado — "+sceneName);var sr=env.AddComponent<SpriteRenderer>();sr.sprite=AssetDatabase.LoadAssetAtPath<Sprite>(Root+"/Art/Backgrounds/"+imageName+".png");sr.sortingOrder=-1;
        var titleGo=new GameObject("Título de escenario");var tm=titleGo.AddComponent<TextMesh>();tm.text=title;tm.fontSize=42;tm.characterSize=.12f;tm.anchor=TextAnchor.MiddleCenter;tm.color=C("#F7EBD1");titleGo.transform.position=new Vector3(0,4.48f,-.1f);titleGo.GetComponent<MeshRenderer>().sortingOrder=2;
        string path=Root+"/Scenes/"+sceneName+".unity";EditorSceneManager.SaveScene(SceneManager.GetActiveScene(),path);
        var list=new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);if(!list.Exists(x=>x.path==path))list.Add(new EditorBuildSettingsScene(path,true));EditorBuildSettings.scenes=list.ToArray();
    }
}

