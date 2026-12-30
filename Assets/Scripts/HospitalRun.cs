using UnityEngine;
using System.Collections.Generic;

public class HospitalRun : MonoBehaviour
{
    const float W = 450, H = 800, Goal = 2400;
    struct Traffic { public float x, y, speed; public Color color; }
    readonly List<Traffic> cars = new List<Traffic>();
    enum Phase { Intro, Driving, Paused, Won, Lost }
    Phase phase;
    float playerX = 225, distance, remaining = 100, health = 100, speed, spawn, road, invincible, elapsed;
    int hits;
    GUIStyle text, bold;
    readonly Color gold = new Color(.92f,.72f,.39f), ink = new Color(.035f,.055f,.08f);
    // Legacy 2D scene only; no auto-bootstrap in the 3D game.
    static void Boot() { if (FindFirstObjectByType<HospitalRun>() == null) new GameObject("Hospital Run").AddComponent<HospitalRun>(); }
    void Awake() { Application.targetFrameRate = 60; Screen.orientation = ScreenOrientation.Portrait; }
    void StartRun() { cars.Clear(); playerX=225; distance=0; remaining=100; health=100; speed=0; spawn=1; road=0; invincible=0; elapsed=0; hits=0; phase=Phase.Driving; }
    Vector2 Pointer() { return new Vector2(Input.mousePosition.x / Screen.width * W, (1-Input.mousePosition.y/Screen.height)*H); }
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Return) && phase!=Phase.Driving) { if(phase==Phase.Paused) phase=Phase.Driving; else StartRun(); }
        if(Input.GetKeyDown(KeyCode.Escape)) { if(phase==Phase.Driving) phase=Phase.Paused; else if(phase==Phase.Paused) phase=Phase.Driving; }
        if(phase!=Phase.Driving) return;
        float dt=Mathf.Min(Time.deltaTime,.05f);
        elapsed+=dt; remaining-=dt; invincible-=dt;
        bool brake=Input.GetKey(KeyCode.Space);
        float steering=(Input.GetKey(KeyCode.RightArrow)||Input.GetKey(KeyCode.D)?1:0)-(Input.GetKey(KeyCode.LeftArrow)||Input.GetKey(KeyCode.A)?1:0);
        if(Input.GetMouseButton(0)) {
            Vector2 p=Pointer();
            if(p.y>690 && p.x>168 && p.x<282) brake=true;
            else if(p.y>175) steering=p.x<playerX-10?-1:p.x>playerX+10?1:0;
        }
        speed=Mathf.MoveTowards(speed,brake?13:32,dt*22);
        playerX=Mathf.Clamp(playerX+steering*220*dt,108,342);
        distance+=speed*dt; road+=speed*dt*9;
        spawn-=dt;
        if(spawn<=0) {
            spawn=Random.Range(.9f,1.35f);
            cars.Add(new Traffic{x=135+Random.Range(0,3)*90,y=-130,speed=Random.Range(6f,12f),color=Color.Lerp(new Color(.2f,.34f,.4f),new Color(.6f,.25f,.2f),Random.value)});
        }
        for(int i=cars.Count-1;i>=0;i--) {
            Traffic c=cars[i]; c.y+=(speed-c.speed)*dt*9; cars[i]=c;
            if(invincible<=0 && Mathf.Abs(c.x-playerX)<43 && Mathf.Abs(c.y-596)<77) { health-=22; hits++; invincible=1.6f; speed=10; cars.RemoveAt(i); continue; }
            if(c.y>940) cars.RemoveAt(i);
        }
        if(health<=0 || remaining<=0) phase=Phase.Lost;
        else if(distance>=Goal) phase=Phase.Won;
    }
    void OnApplicationPause(bool paused) { if(paused && phase==Phase.Driving) phase=Phase.Paused; }
    void Box(float x,float y,float w,float h,Color c) { GUI.color=c; GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture); GUI.color=Color.white; }
    void Label(string value,float x,float y,float w,float h,int size,Color color,bool strong=false,TextAnchor align=TextAnchor.UpperLeft) {
        GUIStyle style=strong?bold:text; style.fontSize=size; style.normal.textColor=color; style.alignment=align; GUI.Label(new Rect(x,y,w,h),value,style);
    }
    bool Button(string value,float x,float y,float w,float h) {
        Box(x,y,w,h,gold); Label(value,x,y,w,h,18,ink,true,TextAnchor.MiddleCenter);
        return GUI.Button(new Rect(x,y,w,h),GUIContent.none,GUIStyle.none);
    }
    void Car(float x,float y,Color color,bool player=false) {
        Box(x-25,y-44,54,94,new Color(0,0,0,.4f));
        Box(x-23,y-45,46,90,color); Box(x-18,y-20,36,29,new Color(.07f,.13f,.18f));
        Box(x-17,y+20,34,13,new Color(.09f,.14f,.18f));
        Box(x-26,y-28,4,19,Color.black); Box(x+22,y-28,4,19,Color.black);
        Box(x-26,y+23,4,19,Color.black); Box(x+22,y+23,4,19,Color.black);
        Box(x-19,y-46,11,5,new Color(1,.95f,.7f)); Box(x+8,y-46,11,5,new Color(1,.95f,.7f));
        Box(x-19,y+42,10,5,Color.red); Box(x+9,y+42,10,5,Color.red);
        if(player) { Box(x-19,y-132,11,86,new Color(.9f,.85f,.55f,.07f)); Box(x+8,y-132,11,86,new Color(.9f,.85f,.55f,.07f)); }
    }
    void OnGUI()
    {
        if(text==null) { text=new GUIStyle(GUI.skin.label){wordWrap=true}; bold=new GUIStyle(text){fontStyle=FontStyle.Bold}; }
        GUI.matrix=Matrix4x4.TRS(Vector3.zero,Quaternion.identity,new Vector3(Screen.width/W,Screen.height/H,1));
        Box(0,0,W,H,ink);
        for(int side=0;side<2;side++) for(int b=0;b<8;b++) {
            float y=(b*132+road*.65f)%1056-132; float x=side==0?0:380;
            Box(x,y,70,119,new Color(.065f,.095f,.13f));
            for(int j=0;j<3;j++) for(int k=0;k<4;k++) if((j+k+b)%3!=0) Box(x+10+j*19,y+12+k*24,7,10,new Color(.45f,.39f,.22f,.6f));
        }
        Box(82,0,286,H,new Color(.13f,.17f,.20f)); Box(90,0,270,H,new Color(.10f,.13f,.16f));
        Box(86,0,3,H,gold); Box(361,0,3,H,gold);
        for(int i=0;i<14;i++) { float y=(i*80+road)%1120-160; Box(179,y,2,35,new Color(.55f,.6f,.62f,.35f)); Box(269,y,2,35,new Color(.55f,.6f,.62f,.35f)); }
        foreach(var c in cars) Car(c.x,c.y,c.color);
        if(invincible<=0 || Mathf.FloorToInt(elapsed*12)%2==0) Car(playerX,596,new Color(.78f,.79f,.75f),true);
        for(int i=0;i<40;i++) Box((i*137)%450,(i*83+Time.unscaledTime*380)%800,1,13,new Color(.65f,.8f,.9f,.13f));
        Box(0,0,W,170,new Color(.025f,.04f,.065f,.97f));
        Label("SON YOLCULUK",24,17,300,30,22,gold,true);
        Label("POLAT  /  ELİF     •     02:17",24,49,330,25,12,new Color(.6f,.68f,.73f));
        Label(Mathf.CeilToInt(Mathf.Max(0,Goal-distance))+" m",24,87,180,40,30,Color.white,true);
        Label("HASTANEYE",25,126,150,20,10,gold);
        Label(Mathf.CeilToInt(Mathf.Max(0,remaining))+" sn",255,87,115,40,30,Color.white,true);
        Label("KALAN SÜRE",257,126,120,20,10,gold);
        Box(24,156,402,3,new Color(.2f,.25f,.3f)); Box(24,156,402*Mathf.Clamp01(distance/Goal),3,gold);
        if(phase==Phase.Driving) {
            if(Button("Ⅱ",385,22,42,38)) phase=Phase.Paused;
            Box(15,640,420,48,new Color(.025f,.04f,.065f,.92f));
            string line=distance<600?"Polat: Dayan Elif. Hastaneye gidiyoruz.":distance<1400?"Elif: Buradayım… Yola dikkat et.":distance<2100?"Polat: Az kaldı. Benimle kal.":"ACİL SERVİS  •  Birkaç sokak ileride";
            Label(line,29,650,393,35,15,Color.white);
            Box(0,700,W,100,ink);
            Label("◀  SOL",24,718,130,30,20,Color.white,true); Label("SAĞ  ▶",307,718,130,30,20,Color.white,true);
            Box(168,704,114,55,new Color(.22f,.28f,.32f)); Label("FREN",168,704,114,55,17,gold,true,TextAnchor.MiddleCenter);
            Label("ELİF",24,771,46,20,10,gold); Box(75,775,180,5,new Color(.23f,.25f,.28f)); Box(75,775,180*Mathf.Clamp01(health/100),5,health>35?gold:Color.red);
            Label(Mathf.RoundToInt(speed*3.6f)+" km/sa",305,770,125,24,13,Color.white,false,TextAnchor.UpperRight);
        } else {
            Box(0,170,W,630,new Color(.015f,.025f,.04f,.86f));
            Label(phase==Phase.Intro?"BÖLÜM 01 / GECE":phase==Phase.Paused?"MOLA":phase==Phase.Won?"ACİL SERVİS":"YOLCULUK YARIM KALDI",35,244,380,30,13,gold,true);
            Label(phase==Phase.Intro?"Bir yol.\nBir umut.":phase==Phase.Paused?"Nefes al.":phase==Phase.Won?"Yetiştiniz.":"Tekrar dene.",35,286,385,125,43,Color.white,true);
            string body=phase==Phase.Intro?"Polat’ın yanında Elif var. Önünde gece trafiği ve hastaneye uzanan 2,4 kilometre.\n\n100 saniyen var. Trafikten kaçın; her çarpışma Elif’in durumunu kötüleştirir.":phase==Phase.Paused?"Yolculuk duraklatıldı. Hazır olduğunda devam et.":phase==Phase.Won?"Acil ekibi Elif’i karşılıyor. Polat, hastanenin kapısında bekliyor.\n\n"+hits+" çarpışma • "+Mathf.CeilToInt(remaining)+" saniye kala":health<=0?"Çarpışmalar Elif’in durumunu ağırlaştırdı. Daha açık bir şerit seç; gerektiğinde fren yap.":"Zaman doldu. Açık yolda hızını koru; freni yalnızca gerektiğinde kullan.";
            Label(body,35,424,380,160,18,new Color(.75f,.81f,.85f));
            if(Button(phase==Phase.Intro?"YOLA ÇIK":phase==Phase.Paused?"DEVAM ET":"YENİDEN OYNA",35,613,380,57)) { if(phase==Phase.Paused) phase=Phase.Driving; else StartRun(); }
            Label("TELEFON: Sol / sağ tarafa basılı tut • Ortada fren\nBİLGİSAYAR: Enter: başla • Oklar • Boşluk: fren",35,695,380,52,12,new Color(.6f,.67f,.72f));
            Label("Sahneden esinlenen prototip • Özgün diyaloglar",35,766,380,20,10,new Color(.4f,.48f,.54f));
        }
    }
}
