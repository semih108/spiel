using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class MissionDrive : MonoBehaviour
{
    public enum Stage { Intro, Driving, Paused, Won, Lost }
    public static MissionDrive Instance;
    public Rigidbody car;
    public Camera chaseCamera;
    public MissionInput input;
    public Transform hospital;
    public Stage stage=Stage.Intro;
    public const float FinishZ=1250f;
    public float timeLeft=110, condition=100;
    public int impacts;
    public float DistanceLeft => Mathf.Max(0,FinishZ-car.position.z);
    public float Kmh => car.linearVelocity.magnitude*3.6f;
    public bool IsDriving => stage==Stage.Driving;
    float hitCooldown, feedback, steerCamera;
    string feedbackText="";
    GUIStyle normal,bold;
    Vector3 cameraVelocity;
    readonly Color gold=new Color(.94f,.73f,.39f), muted=new Color(.63f,.71f,.77f), dark=new Color(.035f,.055f,.08f,.92f);
    public static Vector3 RoadPoint(float z,float lane=0) => new Vector3(Mathf.Sin(z*.0045f)*22+lane,0,z);
    public static Quaternion RoadRotation(float z) => Quaternion.LookRotation(new Vector3(.099f*Mathf.Cos(z*.0045f),0,1));
    Light[] streetLights;
    float lastLightZ = -1000;
    void Awake() {
        streetLights=System.Array.FindAll(FindObjectsByType<Light>(FindObjectsSortMode.None),l=>l.name=="Street light");
        QualitySettings.shadowDistance=45;
        QualitySettings.pixelLightCount=3;
        QualitySettings.antiAliasing=2;
        Time.fixedDeltaTime=1f/60f;
        Instance=this; Time.timeScale=1; Application.targetFrameRate=60;
        Screen.orientation=ScreenOrientation.LandscapeLeft;
        cameraVelocity=Vector3.zero;
        chaseCamera.transform.position=car.position+new Vector3(0,4.4f,-8.6f);
        chaseCamera.transform.LookAt(car.position+Vector3.forward*9+Vector3.up);
    }
    void Start() {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-smoke-test")>=0) StartCoroutine(SmokeTest());
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-preview")>=0) StartCoroutine(Preview());
#endif
    }
    public void Begin() { stage=Stage.Driving; Time.timeScale=1; }
    public void Pause() { if(stage==Stage.Driving){stage=Stage.Paused;Time.timeScale=0;} else if(stage==Stage.Paused){stage=Stage.Driving;Time.timeScale=1;} }
    void Restart() { Time.timeScale=1; SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); }
    public void ResetCar() {
        float z=Mathf.Clamp(car.position.z,6,FinishZ-10);
        car.position=RoadPoint(z)+Vector3.up*.6f; car.rotation=RoadRotation(z);
        car.linearVelocity=Vector3.zero;car.angularVelocity=Vector3.zero;
        feedbackText="Araç yola alındı";feedback=2;
    }
    void Update() {
        if(Input.GetKeyDown(KeyCode.Return)) { if(stage==Stage.Intro) Begin(); else if(stage==Stage.Paused) Pause(); else if(stage==Stage.Won||stage==Stage.Lost) Restart(); }
        if(Input.GetKeyDown(KeyCode.Escape)) Pause();
        if(IsDriving&&Input.GetKeyDown(KeyCode.R)) ResetCar();
        if(!IsDriving)return;
        timeLeft-=Time.deltaTime;hitCooldown-=Time.deltaTime;feedback-=Time.deltaTime;
        if(car.position.y < -4) ResetCar();
        if(condition<=0||timeLeft<=0) { stage=Stage.Lost; input.Clear(); }
        else if(car.position.z>=FinishZ && Mathf.Abs(car.position.x-RoadPoint(FinishZ).x)<14) { stage=Stage.Won; input.Clear(); }
    }
    void LateUpdate() {
        if(!car)return;
        // Follow velocity gently, keeping a stable view of the road even during a spin.
        // Match the interpolated visual pose, not the last discrete physics pose.
        var pose=car.transform.position;
        if(Mathf.Abs(pose.z-lastLightZ)>5){
            lastLightZ=pose.z;
            foreach(var lamp in streetLights){
                float ahead=lamp.transform.position.z-pose.z;
                lamp.enabled=ahead>-30 && ahead<160;
            }
        }
        Vector3 heading=Vector3.Slerp(RoadRotation(pose.z)*Vector3.forward,car.transform.forward,.45f);
        steerCamera=Mathf.Lerp(steerCamera,input.Steering,Time.unscaledDeltaTime*3);
        Vector3 target=pose-heading*8.5f+Vector3.up*4.2f+Vector3.right*steerCamera*.5f;
        if(Vector3.Distance(chaseCamera.transform.position,target)>18){
            cameraVelocity=Vector3.zero;
            chaseCamera.transform.position=target;
        }
        chaseCamera.transform.position=Vector3.SmoothDamp(chaseCamera.transform.position,target,ref cameraVelocity,.16f,200,Time.unscaledDeltaTime);
        chaseCamera.transform.LookAt(pose+heading*8+Vector3.up*1.1f);
        chaseCamera.fieldOfView=Mathf.Lerp(chaseCamera.fieldOfView,58+Mathf.Clamp01(Kmh/120)*7,Time.unscaledDeltaTime*2);
    }
    void OnApplicationPause(bool paused) { if(paused&&IsDriving)Pause(); }
    void OnApplicationFocus(bool focused) { if(!focused&&IsDriving && !input.TestMode)Pause(); }
    public void Impact(float force) {
        if(!IsDriving||hitCooldown>0||force<2)return;
        condition=Mathf.Max(0,condition-Mathf.Clamp(force*1.8f,6,25));impacts++;hitCooldown=1;
        feedback=2;feedbackText="ÇARPIŞMA  •  Derya'in durumu kötüleşti";
    }
    void Box(Rect r,Color c){GUI.color=c;GUI.DrawTexture(r,Texture2D.whiteTexture);GUI.color=Color.white;}
    void Text(string s,Rect r,int size,Color c,bool strong=false,TextAnchor align=TextAnchor.UpperLeft){var style=strong?bold:normal;style.fontSize=size;style.normal.textColor=c;style.alignment=align;GUI.Label(r,s,style);}
    bool Button(string s,Rect r,bool accent=false){Box(r,accent?gold:new Color(.10f,.15f,.19f,.94f));Text(s,r,17,accent?dark:Color.white,true,TextAnchor.MiddleCenter);return GUI.Button(r,GUIContent.none,GUIStyle.none);}
    public static Rect LeftRect=>new Rect(26,563,86,92);
    public static Rect RightRect=>new Rect(124,563,86,92);
    public static Rect BrakeRect=>new Rect(1025,563,92,92);
    public static Rect GasRect=>new Rect(1130,533,122,122);
    void OnGUI() {
        if(Event.current.type==EventType.Layout)return;
        if(normal==null){normal=new GUIStyle(GUI.skin.label){wordWrap=true};bold=new GUIStyle(normal){fontStyle=FontStyle.Bold};}
        var prior=GUI.matrix;GUI.matrix=Matrix4x4.TRS(Vector3.zero,Quaternion.identity,new Vector3(Screen.width/1280f,Screen.height/720f,1));
        Box(new Rect(24,22,280,84),dark);Box(new Rect(24,22,3,84),gold);
        Text("SON YOLCULUK",new Rect(42,34,250,27),23,Color.white,true);
        Text("İSTANBUL   /   SAHİL YOLU",new Rect(43,70,250,22),11,gold,true);
        Box(new Rect(910,22,346,84),dark);
        Text(Mathf.CeilToInt(DistanceLeft)+" m",new Rect(930,32,170,40),29,Color.white,true);
        Text(Mathf.CeilToInt(Mathf.Max(0,timeLeft))+" sn",new Rect(1100,32,145,40),29,timeLeft<20?new Color(1,.32f,.25f):Color.white,true);
        Text("ACİL SERVİS",new Rect(932,73,170,20),10,gold);Text("KALAN SÜRE",new Rect(1103,73,140,20),10,gold);
        Box(new Rect(910,110,346,3),new Color(.12f,.18f,.22f));Box(new Rect(910,110,346*Mathf.Clamp01(1-DistanceLeft/FinishZ),3),gold);
        if(stage==Stage.Driving) {
            if(Button("Ⅱ",new Rect(610,22,60,45)))Pause();
            Text("↑  ACİL SERVİS",new Rect(475,120,330,32),18,gold,true,TextAnchor.MiddleCenter);
            Box(new Rect(24,125,225,47),dark);Text("DERYA",new Rect(39,136,55,24),12,Color.white,true);
            Box(new Rect(92,144,139,5),new Color(.23f,.27f,.3f));Box(new Rect(92,144,139*condition/100,5),condition>35?gold:Color.red);
            Text(Mathf.RoundToInt(Kmh).ToString("000"),new Rect(1070,447,175,65),55,Color.white,true,TextAnchor.MiddleRight);
            Text("KM / SA",new Rect(1110,508,130,25),11,gold,true,TextAnchor.MiddleRight);
            Button("◀",LeftRect);Button("▶",RightRect);Button("FREN",BrakeRect);Button("GAZ",GasRect,true);
            if(Button("YOLA AL · R",new Rect(26,510,184,39)))ResetCar();
            Box(new Rect(280,618,710,70),dark);
            string line=feedback>0?feedbackText:car.position.z<350?"MERT  /  Dayan Derya. Seni hastaneye götürüyorum.":car.position.z<850?"DERYA  /  Buradayım… Lütfen yola dikkat et.":"MERT  /  Sahili geçtik. Az kaldı.";
            Text(line,new Rect(304,635,662,47),18,feedback>0?gold:Color.white);
            Text("WASD / OKLAR: SÜRÜŞ     BOŞLUK: FREN     ESC: MOLA",new Rect(270,695,740,20),10,muted,false,TextAnchor.MiddleCenter);
        } else {
            Box(new Rect(0,0,1280,720),new Color(.015f,.025f,.045f,.55f));
            Box(new Rect(62,156,520,492),new Color(.025f,.045f,.07f,.94f));
            Box(new Rect(62,156,4,492),gold);
            Text(stage==Stage.Intro?"İSTANBUL  /  GECE YOLU":stage==Stage.Paused?"YOLCULUK DURAKLATILDI":stage==Stage.Won?"ACİL SERVİS":"BİR ŞANS DAHA",new Rect(98,189,450,28),12,gold,true);
            string title=stage==Stage.Intro?"Onu hastaneye\nyetiştir.":stage==Stage.Paused?"Nefes al.":stage==Stage.Won?"Yetiştiniz.":"Zaman daraldı.";
            Text(title,new Rect(94,235,465,123),46,Color.white,true);
            string desc=stage==Stage.Intro?"Derya yanında. Hastaneye 1,25 kilometre var.\nTrafiğin arasından geç, kontrolü kaybetme.\n\nGaz ver, virajlarda yavaşla. Çarpışmalar\nDerya'in durumunu ağırlaştırır.":stage==Stage.Paused?"Hazır olduğunda kaldığın yerden devam et.\n\nW / ↑ : gaz       S / ↓ : fren ve geri\nA – D / ← → : direksiyon\nBoşluk : fren     R : aracı yola al":stage==Stage.Won?"Acil ekibi Derya'i karşılıyor.\nMert kapının önünde bekliyor.\n\n"+impacts+" çarpışma  ·  "+Mathf.CeilToInt(timeLeft)+" saniye kala":condition<=0?"Çarpışmalar Derya'in durumunu ağırlaştırdı.\nVirajlara daha yavaş gir ve trafiğe alan bırak.":"Süre doldu. Açık yolda hızını koru.\nBir kez daha deneyebilirsin.";
            Text(desc,new Rect(98,375,450,155),18,muted);
            if(Button(stage==Stage.Intro?"YOLA ÇIK  →":stage==Stage.Paused?"DEVAM ET  →":"YENİDEN DENE  →",new Rect(98,552,445,58),true)) {if(stage==Stage.Intro)Begin();else if(stage==Stage.Paused)Pause();else Restart();}
            Text("ENTER  /  DEVAM",new Rect(98,621,445,20),10,muted);
            Text("İSTANBUL     /     01",new Rect(760,661,470,25),11,gold,true,TextAnchor.MiddleRight);
        }
        GUI.matrix=prior;
    }
#if UNITY_EDITOR || DEVELOPMENT_BUILD
    IEnumerator Preview() {
        Application.runInBackground=true;
        input.TestMode=true;
        Begin();
        input.TestBrake=true;
        foreach(int z in new[]{30,590,1210}) {
            car.position=RoadPoint(z)+Vector3.up*.35f;
            car.rotation=RoadRotation(z);
            car.linearVelocity=Vector3.zero;
            car.angularVelocity=Vector3.zero;
            yield return new WaitForSeconds(2);
            ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(Application.persistentDataPath,"istanbul-"+z+".png"));
            yield return new WaitForSeconds(.5f);
        }
        Application.Quit();
    }
    IEnumerator SmokeTest() {
        foreach(var traffic in FindObjectsByType<TrafficDriver>(FindObjectsSortMode.None))traffic.gameObject.SetActive(false);
        input.TestMode=true;Begin();input.TestThrottle=1;
        yield return new WaitForSeconds(5);
        float distance=car.position.z, speed=Kmh;
        bool acceleration=distance>15&&speed>15;
        Debug.Log("QA_ACCELERATION distance="+distance+" speed="+speed+" pass="+acceleration);
        input.TestBrake=true;yield return new WaitForSeconds(3);
        bool brake=Kmh<speed*.5f; Debug.Log("QA_BRAKE speed="+Kmh+" pass="+brake);
        input.TestBrake=false;input.TestSteer=.3f;yield return new WaitForSeconds(2);
        bool steer=Mathf.Abs(Mathf.DeltaAngle(car.rotation.eulerAngles.y,RoadRotation(car.position.z).eulerAngles.y))>2;
        Debug.Log("QA_STEERING pass="+steer);
        input.TestSteer=0;input.TestThrottle=0;input.TestBrake=true;
        ResetCar();bool reset=car.linearVelocity.sqrMagnitude<.01f;
        yield return new WaitForSeconds(1.2f);
        var wall=GameObject.CreatePrimitive(PrimitiveType.Cube);wall.layer=8;
        wall.transform.SetPositionAndRotation(car.position+car.transform.forward*6+Vector3.up,car.rotation);wall.transform.localScale=new Vector3(6,3,.5f);
        float hp=condition;input.TestBrake=false;car.linearVelocity=car.transform.forward*16;
        yield return new WaitForSeconds(.7f);bool collision=condition<hp;
        Destroy(wall);
        Pause();float time=timeLeft;yield return new WaitForSecondsRealtime(.2f);bool pause=timeLeft==time;Pause();
        car.position=RoadPoint(FinishZ+1)+Vector3.up;yield return null;yield return null;bool won=stage==Stage.Won;
        stage=Stage.Driving;timeLeft=0;yield return null;yield return null;bool lost=stage==Stage.Lost;
        bool passed=acceleration&&brake&&steer&&collision&&reset&&pause&&won&&lost;
        Debug.Log("QA_STATE collision="+collision+" reset="+reset+" pause="+pause+" won="+won+" lost="+lost);
        Debug.Log(passed?"MISSION_SMOKE_PASSED":"MISSION_SMOKE_FAILED");Application.Quit(passed?0:1);
    }
#endif
}
