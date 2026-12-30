using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.Rendering;
using Tips.Part_7_End;
using System.Collections.Generic;
using System.Linq;

public static class ProjectSetup
{
    const string Generated="Assets/GeneratedIstanbul/";
    static Dictionary<string,List<CombineInstance>> batches;
    static Dictionary<string,Material> batchMaterials;
    static Mesh cubeMesh, sphereMesh;
    static Material road, sidewalk, line, gold, steel, glass, window, darkWindow, red, white;
    static Material[] walls;
    static Material trim,roofTiles,railing,foliage,awning,shopSign,stone,leadRoof,water;
    static GameObject model;
    static Transform city;
    static System.Random random;
    static int meshId;
    static float R(float min,float max)=>(float)(min+random.NextDouble()*(max-min));
    static Material Mat(string name,Color color,float metallic=0,float smooth=.3f,Color? emission=null){
        var m=new Material(Shader.Find("Standard")){name=name,color=color};m.SetFloat("_Metallic",metallic);m.SetFloat("_Glossiness",smooth);
        if(emission.HasValue){m.EnableKeyword("_EMISSION");m.SetColor("_EmissionColor",emission.Value);}
        var path=Generated+name+".mat";var existing=AssetDatabase.LoadAssetAtPath<Material>(path);if(existing){EditorUtility.CopySerialized(m,existing);Object.DestroyImmediate(m);return existing;}AssetDatabase.CreateAsset(m,path);return m;
    }
    static void Cube(string name,Vector3 position,Vector3 scale,Material material,bool collision=false,Quaternion? rot=null){
        Quaternion rotation=rot??Quaternion.identity;string key=Mathf.FloorToInt(position.z/100)+"_"+material.name;
        if(!batches.ContainsKey(key)){batches[key]=new List<CombineInstance>();batchMaterials[key]=material;}
        batches[key].Add(new CombineInstance{mesh=cubeMesh,transform=Matrix4x4.TRS(position,rotation,scale)});
        if(collision){var o=new GameObject(name+" Collider");o.transform.SetParent(city);o.transform.SetPositionAndRotation(position,rotation);o.layer=name.Contains("Road")?0:8;var c=o.AddComponent<BoxCollider>();c.size=scale;}
    }
    static void Sign(string label,Vector3 pos,float size,Color color,Quaternion? rotation=null){
        var o=new GameObject(label);o.transform.SetParent(city);o.transform.SetPositionAndRotation(pos,rotation??Quaternion.identity);var t=o.AddComponent<TextMesh>();t.text=label;t.fontSize=64;t.characterSize=size;t.anchor=TextAnchor.MiddleCenter;t.alignment=TextAlignment.Center;t.color=color;
    }
    static void Flush(){
        foreach(var pair in batches){var mesh=new Mesh{name=pair.Key,indexFormat=IndexFormat.UInt32};mesh.CombineMeshes(pair.Value.ToArray());mesh.RecalculateBounds();string path=Generated+"CityMesh_"+(meshId++)+".asset";AssetDatabase.CreateAsset(mesh,path);var g=new GameObject("City "+pair.Key);g.transform.SetParent(city);g.AddComponent<MeshFilter>().sharedMesh=mesh;g.AddComponent<MeshRenderer>().sharedMaterial=batchMaterials[pair.Key];g.isStatic=true;}
    }
    static Dictionary<PrimitiveType,Mesh> primitiveMeshes=new();
    static void Shape(PrimitiveType type,Vector3 position,Vector3 scale,Material material,Quaternion? rotation=null){
        if(!primitiveMeshes.TryGetValue(type,out var mesh)){var obj=GameObject.CreatePrimitive(type);mesh=obj.GetComponent<MeshFilter>().sharedMesh;primitiveMeshes[type]=mesh;Object.DestroyImmediate(obj);}
        AddMesh(mesh,0,Matrix4x4.TRS(position,rotation??Quaternion.identity,scale),material,position.z);
    }
    static void AddMesh(Mesh mesh,int submesh,Matrix4x4 matrix,Material material,float z){
        string key=Mathf.FloorToInt(z/100)+"_"+material.name;
        if(!batches.ContainsKey(key)){batches[key]=new List<CombineInstance>();batchMaterials[key]=material;}
        batches[key].Add(new CombineInstance{mesh=mesh,subMeshIndex=submesh,transform=matrix});
    }
    static void Pack(GameObject go){
        foreach(var r in go.GetComponentsInChildren<MeshRenderer>()){
            var mesh=r.GetComponent<MeshFilter>().sharedMesh;var mats=r.sharedMaterials;
            for(int i=0;i<mesh.subMeshCount;i++)AddMesh(mesh,i,r.transform.localToWorldMatrix,mats[Mathf.Min(i,mats.Length-1)],go.transform.position.z);
        }
        Object.DestroyImmediate(go);
    }
    static void Imported(string name,Vector3 pos,Quaternion rotation,Vector3 scale){Pack(IstanbulAssets.Spawn(name,city,pos,rotation,scale));}
    static void Roof(Vector3 p,float w,float d){
        float angle=17;float roofHeight=Mathf.Tan(angle*Mathf.Deg2Rad)*w*.5f;
        Cube("Tile roof",p+new Vector3(-w*.25f,roofHeight*.5f,0),new Vector3(w*.53f,.18f,d+.6f),roofTiles,false,Quaternion.Euler(0,0,angle));
        Cube("Tile roof",p+new Vector3(w*.25f,roofHeight*.5f,0),new Vector3(w*.53f,.18f,d+.6f),roofTiles,false,Quaternion.Euler(0,0,-angle));
        Cube("Chimney",p+new Vector3(2,roofHeight+.5f,2),new Vector3(.65f,1.5f,.65f),walls[2]);
    }
    static void MakeBuilding(float z,int side){
        Vector3 p=MissionDrive.RoadPoint(z);float w=R(8,12),d=14.5f;int floors=random.Next(3,6);float h=3.4f+floors*2.85f;
        float x=p.x+side*(14+w*.5f);var wall=walls[random.Next(walls.Length)];
        bool shop=((int)(z/16))%4==0;
        Cube("Apartment",new Vector3(x,(h+3.3f)/2,z),new Vector3(w,h-3.3f,d),wall,true);
        if(shop){
            // Supplied bakkal shell, fitted directly into the street frontage.
            var q=Quaternion.Euler(0,side>0?-90:90,0);var origin=new Vector3(p.x+side*19.2f,.19f,z);
            Imported("shop_shell_bakkal_8x10",origin,q,Vector3.one);
            Imported("fx_deli_counter_L1",origin+q*new Vector3(1,0,1.8f),q,Vector3.one);
            Imported("fx_fridge_door_L0",origin+q*new Vector3(-2.8f,0,2.5f),q,Vector3.one);
            Imported("fx_shelf_flat_L1",origin+q*new Vector3(2.6f,0,2.5f),q,Vector3.one);
            var block=new GameObject("Shop back collision");block.transform.SetParent(city);block.layer=8;block.transform.position=new Vector3(p.x+side*21,1.5f,z);block.AddComponent<BoxCollider>().size=new Vector3(5,3,8);
        }else{
            Cube("Ground shop",new Vector3(x,1.6f,z),new Vector3(w,3.2f,d),wall,true);
            Cube("Shop windows",new Vector3(x-side*(w/2+.03f),1.6f,z),new Vector3(.06f,2.3f,d-1.6f),glass);
            for(float q=-d/2+1;q<d/2;q+=3)Cube("Store frames",new Vector3(x-side*(w/2+.08f),1.6f,z+q),new Vector3(.1f,2.4f,.12f),steel);
        }
        float face=x-side*(w/2+.06f);
        for(int floor=0;floor<floors;floor++){
            float y=4.8f+floor*2.85f;
            for(float q=-4.5f;q<=4.6f;q+=3){
                // Recessed windows with frames, sills, shutters and projecting balconies.
                Cube("Window frame",new Vector3(face,y,z+q),new Vector3(.14f,1.85f,1.65f),trim);
                Cube("Window glass",new Vector3(face-side*.09f,y,z+q),new Vector3(.05f,1.57f,1.37f),random.NextDouble()>.83?window:darkWindow);
                Cube("Window divider",new Vector3(face-side*.13f,y,z+q),new Vector3(.06f,1.6f,.06f),trim);
                Cube("Sill",new Vector3(face-side*.18f,y-.95f,z+q),new Vector3(.43f,.12f,1.9f),trim);
                if(q==1.5f||q==-4.5f){
                    Cube("Balcony slab",new Vector3(face-side*.6f,y-1.05f,z+q),new Vector3(1.3f,.16f,2.3f),trim);
                    Cube("Balcony rail",new Vector3(face-side*1.22f,y-.32f,z+q),new Vector3(.07f,.07f,2.3f),railing);
                    for(float k=-1;k<=1;k+=.25f)Cube("Balcony baluster",new Vector3(face-side*1.22f,y-.68f,z+q+k),new Vector3(.045f,.74f,.045f),railing);
                    for(int e=-1;e<=1;e+=2)Cube("Balcony side",new Vector3(face-side*.63f,y-.32f,z+q+e*1.1f),new Vector3(1.2f,.07f,.07f),railing);
                    Cube("Planter",new Vector3(face-side*.85f,y-.82f,z+q+.65f),new Vector3(.3f,.35f,.7f),roofTiles);
                    Shape(PrimitiveType.Sphere,new Vector3(face-side*.85f,y-.58f,z+q+.65f),new Vector3(.45f,.35f,.8f),foliage);
                }
            }
            for(float q=-w/2+1.4f;q<w/2-1;q+=2.5f){Cube("Front trim",new Vector3(x+q,y,z-d/2-.04f),new Vector3(1.5f,1.8f,.08f),trim);Cube("Front glass",new Vector3(x+q,y,z-d/2-.1f),new Vector3(1.25f,1.55f,.06f),darkWindow);}
            if(floor%2==0){Cube("Air conditioner",new Vector3(face-side*.3f,y-.1f,z+6),new Vector3(.5f,.65f,.85f),trim);Shape(PrimitiveType.Cylinder,new Vector3(face-side*.58f,y-.1f,z+6),new Vector3(.45f,.035f,.45f),steel,Quaternion.Euler(0,0,90));}
        }
        Cube("Cornice",new Vector3(x,h,z),new Vector3(w+.35f,.2f,d+.3f),trim);Roof(new Vector3(x,h+.1f,z),w,d);
        if(random.NextDouble()>.55){Shape(PrimitiveType.Cylinder,new Vector3(x+2,h+2,z-3),new Vector3(1.1f,.65f,1.1f),steel);Shape(PrimitiveType.Sphere,new Vector3(x-2,h+1.7f,z+3),new Vector3(1.1f,.1f,1.1f),trim,Quaternion.Euler(40,0,0));}
        string[] names={"KARDEŞLER BAKKAL","ŞİFA ECZANESİ","ÇINAR KAHVESİ","GÜNEŞ FIRINI","OTO TAMİR","YILDIZ LOKANTASI","EMEK TERZİ","MAHALLE MARKET"};
        string label=shop?"KARDEŞLER BAKKAL":names[Mathf.Abs((int)z/16+side)%names.Length];
        Cube("Shop sign",new Vector3(face-side*.08f,3.05f,z),new Vector3(.15f,.7f,9.5f),label.Contains("ECZANE")?red:shopSign);
        Sign(label,new Vector3(face-side*.18f,3.07f,z),.14f,new Color(.96f,.9f,.75f),Quaternion.Euler(0,side>0?90:-90,0));
        if(!label.Contains("TAMİR")){Cube("Canvas awning",new Vector3(face-side*.8f,2.65f,z),new Vector3(1.6f,.09f,10),awning,false,Quaternion.Euler(0,0,side*8));for(int stripe=-4;stripe<=4;stripe++)Cube("Awning stripe",new Vector3(face-side*.8f,2.70f,z+stripe),new Vector3(1.6f,.025f,.43f),trim,false,Quaternion.Euler(0,0,side*8));}
        if(z<200||((int)z)%64==0){Imported("Bollard_Steel_A",new Vector3(p.x+side*12.3f,.18f,z-4),Quaternion.identity,Vector3.one);Imported("Bollard_Steel_A",new Vector3(p.x+side*12.3f,.18f,z+4),Quaternion.identity,Vector3.one);}
    }
    static void LandmarkMosque(Vector3 p){
        Cube("Mosque",p+Vector3.up*6,new Vector3(24,12,24),stone);
        Shape(PrimitiveType.Sphere,p+Vector3.up*12,new Vector3(24,16,24),leadRoof);
        for(int a=-1;a<=1;a+=2)for(int b=-1;b<=1;b+=2)Shape(PrimitiveType.Sphere,p+new Vector3(a*10,8,b*10),new Vector3(13,10,13),leadRoof);
        for(int a=-1;a<=1;a+=2){var v=p+new Vector3(a*18,0,7);Shape(PrimitiveType.Cylinder,v+Vector3.up*19,new Vector3(2,19,2),stone);Shape(PrimitiveType.Cylinder,v+Vector3.up*28,new Vector3(3.6f,.5f,3.6f),trim);Shape(PrimitiveType.Cylinder,v+Vector3.up*34,new Vector3(3,.4f,3),trim);Shape(PrimitiveType.Sphere,v+Vector3.up*40,new Vector3(2.1f,8,2.1f),leadRoof);Shape(PrimitiveType.Sphere,v+Vector3.up*44.5f,new Vector3(.6f,.6f,.6f),gold);}
        for(int i=-2;i<=2;i++)Cube("Mosque window",p+new Vector3(i*4,7,-12.1f),new Vector3(1.5f,3,.1f),darkWindow);
    }
    static void Coast(){
        Cube("Water",new Vector3(260,-.015f,640),new Vector3(460,.015f,820),water);
        for(float z=352;z<850;z+=12){var p=MissionDrive.RoadPoint(z)+Vector3.right*13.4f;
            Cube("Promenade wall",p+Vector3.up*.25f,new Vector3(.6f,.5f,12.1f),stone,true);Cube("Promenade rail",p+Vector3.up*1.1f,new Vector3(.07f,.07f,12),railing);
            for(int n=-5;n<=5;n+=2)Cube("Promenade post",p+new Vector3(0,.7f,n),new Vector3(.07f,.8f,.07f),railing);
        }
        for(float z=352;z<850;z+=5){
            float edge=MissionDrive.RoadPoint(z).x+13.6f;
            Cube("Shore",new Vector3((edge+31)*.5f,-.016f,z),new Vector3(31-edge,.01f,5.02f),water);
        }
        Cube("Quay",new Vector3(134,0,752),new Vector3(126,1,86),stone);
        for(int i=0;i<30;i++){
            Cube("Quay lamps",new Vector3(73+i*4,1.3f,709),new Vector3(.4f,.55f,.4f),window);
            Cube("Quay houses",new Vector3(75+i*4,3,774),new Vector3(4,6+i%7,9),walls[i%4]);
        }
        LandmarkMosque(new Vector3(100,0,736));
        // A distant suspension-bridge silhouette: atmosphere, not a surveyed real bridge.
        for(int tower=0;tower<2;tower++){float x=62+tower*180;for(int z=-1;z<=1;z+=2)Cube("Bridge tower",new Vector3(x,38,820+z*9),new Vector3(3,76,3),stone);Cube("Bridge brace",new Vector3(x,58,820),new Vector3(3,3,20),stone);}
        Cube("Bridge deck",new Vector3(235,25,820),new Vector3(410,2,20),stone);
        for(int i=0;i<90;i++){float x=32+i*4;float y=32+40*Mathf.Pow(Mathf.Clamp((x-152)/90,-1,1),2);if(x>242)y=72-(x-242)*.28f;if(x<62)y=72-(62-x)*.8f;Cube("Bridge cable",new Vector3(x,y,810),new Vector3(5.7f,.32f,.32f),railing,false,Quaternion.Euler(0,0,Mathf.Atan(x<62?.8f:x>242?-.28f:80*(x-152)/8100)*Mathf.Rad2Deg));Cube("Suspender",new Vector3(x,(y+26)/2,810),new Vector3(.10f,y-26,.10f),railing);}
        for(int i=0;i<95;i++)Cube("Bridge light",new Vector3(34+i*4,26.2f,809),new Vector3(.68f,.6f,.6f),window);
        for(int i=0;i<3;i++){Vector3 p=new Vector3(80+i*70,0,450+i*90);Cube("Ferry hull",p+Vector3.up*.6f,new Vector3(10,1.3f,27),steel);Cube("Ferry deck",p+Vector3.up*2,new Vector3(8,2,22),trim);Cube("Ferry windows",p+Vector3.up*2.3f,new Vector3(8.05f,.75f,19),glass);Cube("Ferry roof",p+Vector3.up*3.4f,new Vector3(8.4f,.2f,23),trim);Cube("Ferry funnel",p+new Vector3(0,4,0),new Vector3(2,2,2),gold);}
    }
    static void StreetLamp(float z,int side){
        Vector3 p=MissionDrive.RoadPoint(z)+Vector3.right*side*9.5f;
        Cube("Lamp pole",p+Vector3.up*3.4f,new Vector3(.12f,6.8f,.12f),steel);
        Cube("Lamp arm",p+new Vector3(-side*.65f,6.8f,0),new Vector3(1.5f,.13f,.13f),steel);
        Cube("Lamp glow",p+new Vector3(-side*1.3f,6.7f,0),new Vector3(.8f,.14f,.5f),window);
        // Sparse actual lights keep the mobile budget low; luminous fixtures define the street.
        if(z>=0){var o=new GameObject("Street light");o.transform.SetParent(city);o.transform.position=p+new Vector3(-side*1.2f,6.5f,0);o.transform.rotation=Quaternion.Euler(90,0,0);var l=o.AddComponent<Light>();l.type=LightType.Spot;l.spotAngle=105;l.range=17;l.intensity=5;l.color=new Color(1,.75f,.45f);l.renderMode=LightRenderMode.Auto;}
    }
    static GameObject CarVisual(Transform parent,Color color){
        var car=Object.Instantiate(model,parent);car.name="Unity SkyCar";car.transform.localPosition=Vector3.zero;car.transform.localRotation=Quaternion.identity;
        var paint=Mat("CarPaint_"+ColorUtility.ToHtmlStringRGB(color),color,.65f,.85f);
        var rubber=Mat("CarRubber",new Color(.035f,.04f,.045f),.1f,.35f);
        foreach(var r in car.GetComponentsInChildren<Renderer>()){
            var mats=r.sharedMaterials;
            for(int i=0;i<mats.Length;i++){
                string n=mats[i]?mats[i].name.ToLower():"";
                mats[i]=n.Contains("wheel")?rubber:n.Contains("glow")?(r.name.Contains("Brake")?red:white):n.Contains("body")?paint:steel;
            }
            r.sharedMaterials=mats;
            if(r.name.Contains("Wheel"))r.sharedMaterial=rubber;
        }
        return car;
    }
    static Rigidbody Player(){
        var root=new GameObject("Mission vehicle");root.SetActive(false);
        var visual=CarVisual(root.transform,new Color(.12f,.16f,.19f));
        var body=root.AddComponent<Rigidbody>();body.mass=1350;body.interpolation=RigidbodyInterpolation.Interpolate;body.collisionDetectionMode=CollisionDetectionMode.ContinuousDynamic;body.linearDamping=.03f;body.angularDamping=.8f;
        var collider=root.AddComponent<BoxCollider>();collider.center=new Vector3(0,.8f,-.15f);collider.size=new Vector3(2.05f,.85f,4.2f);
        foreach(var r in visual.GetComponentsInChildren<Renderer>())if(r.name.StartsWith("SkyCarWheel")){
            var o=new GameObject("Physics "+r.name);o.transform.SetParent(root.transform);o.transform.position=r.transform.position+Vector3.up*.15f;
            var wheel=o.AddComponent<WheelCollider>();wheel.radius=r.bounds.extents.y;wheel.mass=25;wheel.suspensionDistance=.25f;
            var spring=wheel.suspensionSpring;spring.spring=38000;spring.damper=4800;spring.targetPosition=.5f;wheel.suspensionSpring=spring;
            var forwardFriction=wheel.forwardFriction;forwardFriction.stiffness=1.5f;wheel.forwardFriction=forwardFriction;
            var friction=wheel.sidewaysFriction;friction.stiffness=1.6f;wheel.sidewaysFriction=friction;
            var wc=o.AddComponent<WheelControl>();wc.wheelModel=r.transform;wc.motorized=true;wc.steerable=r.name.Contains("Front");
        }
        root.AddComponent<MissionInput>();root.AddComponent<MissionCollision>();var controller=root.AddComponent<CarController>();
        var stats=ScriptableObject.CreateInstance<CarStats>();stats.MotorTorque=1250;stats.BrakeTorque=6500;stats.MaxSpeed=38;stats.SteeringRange=26;stats.SteeringRangeAtMaxSpeed=9;stats.CentreOfGravityOffset=-.5f;AssetDatabase.CreateAsset(stats,Generated+"MissionCarStats.asset");
        var serialized=new SerializedObject(controller);serialized.FindProperty("m_carStats").objectReferenceValue=stats;serialized.ApplyModifiedPropertiesWithoutUndo();
        for(int side=-1;side<=1;side+=2){var h=new GameObject("Headlight");h.transform.SetParent(root.transform);h.transform.localPosition=new Vector3(side*.65f,.7f,1.9f);h.transform.localRotation=Quaternion.Euler(7,0,0);var l=h.AddComponent<Light>();l.type=LightType.Spot;l.spotAngle=65;l.range=38;l.intensity=1.6f;l.color=new Color(.8f,.89f,1);}
        root.transform.SetPositionAndRotation(MissionDrive.RoadPoint(7)+Vector3.up*.5f,MissionDrive.RoadRotation(7));root.SetActive(true);return body;
    }
    static void Hospital(){
        Vector3 p=MissionDrive.RoadPoint(MissionDrive.FinishZ+30);float x=p.x;
        Cube("Hospital",new Vector3(x,11,p.z),new Vector3(44,22,18),walls[1],true);
        Cube("Hospital glass",new Vector3(x,12,p.z-9.1f),new Vector3(40,15,.2f),glass);
        for(int i=-18;i<=18;i+=3)Cube("Hospital facade",new Vector3(x+i,12,p.z-9.3f),new Vector3(.23f,15,.3f),white);
        for(int y=5;y<21;y+=4)Cube("Hospital facade",new Vector3(x,y,p.z-9.3f),new Vector3(40,.2f,.3f),steel);
        Cube("Entrance",new Vector3(x,3,p.z-13),new Vector3(18,.4f,10),steel);
        Cube("Entry left",new Vector3(x-8,1.5f,p.z-17),new Vector3(.3f,3,.3f),white);Cube("Entry right",new Vector3(x+8,1.5f,p.z-17),new Vector3(.3f,3,.3f),white);
        Sign("HASTANE",new Vector3(x,18,p.z-9.6f),.42f,Color.white);
        Sign("ACİL  +  EMERGENCY",new Vector3(x,3.9f,p.z-18.2f),.26f,new Color(1,.32f,.22f));
        Cube("Emergency fascia",new Vector3(x,3.9f,p.z-18),new Vector3(18,1.5f,.2f),steel);
        for(int i=-1;i<=1;i++){
            var lamp=new GameObject("Emergency lighting").AddComponent<Light>();
            lamp.transform.position=new Vector3(x+i*6,2.7f,p.z-17);
            lamp.range=16;lamp.intensity=3;lamp.color=new Color(.65f,.84f,1);
            Cube("Door",new Vector3(x+i*4,1.45f,p.z-9.2f),new Vector3(3.9f,2.9f,.2f),glass);
            Cube("Lobby light",new Vector3(x+i*4,2.86f,p.z-10),new Vector3(3.6f,.06f,1),white);
        }
        Cube("Arrival zone",MissionDrive.RoadPoint(MissionDrive.FinishZ)+Vector3.up*.025f,new Vector3(14,.03f,.25f),gold);
    }
    [MenuItem("Son Yolculuk/Prepare 3D Project")]
    public static void Prepare(){
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        // Only generated mesh assets are replaced; imported sample files and user scene edits remain separate.
        foreach(string guid in AssetDatabase.FindAssets("t:Mesh",new[]{"Assets/GeneratedIstanbul"}))AssetDatabase.DeleteAsset(AssetDatabase.GUIDToAssetPath(guid));
        AssetDatabase.DeleteAsset(Generated+"MissionCarStats.asset");
        batches=new();batchMaterials=new();random=new System.Random(26);meshId=0;
        var primitive=GameObject.CreatePrimitive(PrimitiveType.Cube);cubeMesh=primitive.GetComponent<MeshFilter>().sharedMesh;Object.DestroyImmediate(primitive);
        model=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ThirdParty/UnityVehicleSample/Models/SkyCar.fbx");
        if(model==null)throw new System.Exception("Unity sample SkyCar model missing");
        IstanbulAssets.Prepare();
        city=new GameObject("Istanbul - fictional neighbourhood and waterfront").transform;
        road=Mat("Wet asphalt",new Color(.115f,.145f,.17f),.1f,.5f);sidewalk=Mat("Sidewalk",new Color(.28f,.3f,.31f));line=Mat("Road paint",new Color(.8f,.82f,.72f));gold=Mat("Amber",new Color(.87f,.52f,.18f),.1f,.4f,new Color(.2f,.06f,0));steel=Mat("Dark metal",new Color(.12f,.16f,.19f),.6f,.55f);glass=Mat("Blue glass",new Color(.08f,.21f,.28f),.6f,.9f);window=Mat("Lit windows",new Color(.88f,.67f,.38f),.15f,.7f,new Color(.65f,.39f,.13f));darkWindow=Mat("Dark windows",new Color(.06f,.12f,.16f),.5f,.8f);red=Mat("Red emission",new Color(.6f,.035f,.025f),.2f,.5f,new Color(1,.025f,.01f));white=Mat("White light",new Color(.8f,.9f,1),.2f,.6f,new Color(.8f,.9f,1));
        walls=new[]{Mat("Facade blue",new Color(.26f,.34f,.39f)),Mat("Facade ivory",new Color(.55f,.53f,.47f)),Mat("Facade brick",new Color(.39f,.28f,.24f)),Mat("Facade grey",new Color(.32f,.35f,.38f))};
        road=IstanbulAssets.Get("MM_City_Asphalt");sidewalk=IstanbulAssets.Get("MM_City_Concrete_Pavement");
        trim=Mat("Painted window frames",new Color(.65f,.63f,.55f));roofTiles=Mat("Terracotta roof",new Color(.33f,.14f,.07f));railing=Mat("Wrought iron",new Color(.055f,.065f,.07f),.65f,.3f);foliage=Mat("Plant leaves",new Color(.11f,.19f,.07f));awning=Mat("Burgundy awning",new Color(.26f,.065f,.055f));shopSign=Mat("Old shop board",new Color(.045f,.12f,.10f));stone=Mat("Pale limestone",new Color(.53f,.51f,.43f));leadRoof=Mat("Lead dome",new Color(.16f,.22f,.24f),.35f,.4f);water=Mat("Halic water",new Color(.025f,.105f,.16f),.02f,.16f);
        var stucco=AssetDatabase.LoadAssetAtPath<Texture2D>(IstanbulAssets.Root+"Textures/white_stucco_diff_1k.jpg");var stuccoNormal=AssetDatabase.LoadAssetAtPath<Texture2D>(IstanbulAssets.Root+"Textures/white_stucco_nor_1k.jpg");
        Color[] facadeColors={new Color(.60f,.53f,.40f),new Color(.60f,.64f,.60f),new Color(.57f,.32f,.24f),new Color(.30f,.42f,.43f)};
        for(int i=0;i<walls.Length;i++){walls[i].color=facadeColors[i];walls[i].mainTexture=stucco;walls[i].mainTextureScale=new Vector2(6,7);walls[i].SetTexture("_BumpMap",stuccoNormal);walls[i].SetTextureScale("_BumpMap",new Vector2(6,7));walls[i].EnableKeyword("_NORMALMAP");walls[i].SetFloat("_BumpScale",.4f);EditorUtility.SetDirty(walls[i]);}
        darkWindow.color=new Color(.065f,.105f,.12f);window.SetColor("_EmissionColor",new Color(.64f,.35f,.12f));
        Cube("Ground",new Vector3(0,-.55f,650),new Vector3(500,1,1600),sidewalk,true);
        // Continuous driving surface avoids wheel contact changes at tile joints.
        var pavement=new GameObject("Road surface").AddComponent<BoxCollider>();
        pavement.transform.SetParent(city);
        pavement.center=new Vector3(0,-.09f,630);
        pavement.size=new Vector3(64,.2f,1430);
        for(float z=-80;z<1340;z+=5){var p=MissionDrive.RoadPoint(z);var rotation=MissionDrive.RoadRotation(z);

            for(int side=-1;side<=1;side+=2){Cube("Edge",p+new Vector3(side*8.6f,.045f,0),new Vector3(.12f,.025f,5.08f),line,false,rotation);}
            if(((int)z)%10==0)for(int lane=-1;lane<=1;lane+=2)Cube("Lane marking",p+new Vector3(lane*3,.045f,0),new Vector3(.12f,.025f,3),line,false,rotation);
        }
        for(float z=-80;z<1340;z+=10){
            var go=IstanbulAssets.Spawn("Road_Main_Straight_A",city,MissionDrive.RoadPoint(z)+Vector3.up*.025f,MissionDrive.RoadRotation(z)*Quaternion.Euler(0,90,0),new Vector3(1,1,18f/14f));
            foreach(var r in go.GetComponentsInChildren<Renderer>())if(r.name.Contains("__Paint_w"))r.gameObject.SetActive(false);
            // Join neighbouring sections on the same curved centreline.
            foreach(var filter in go.GetComponentsInChildren<MeshFilter>()){
                var mesh=Object.Instantiate(filter.sharedMesh);
                var vertices=mesh.vertices;
                for(int i=0;i<vertices.Length;i++){
                    var world=filter.transform.TransformPoint(vertices[i]);
                    var local=Quaternion.Inverse(MissionDrive.RoadRotation(z))*(world-MissionDrive.RoadPoint(z));
                    world=MissionDrive.RoadPoint(z+local.z,local.x)+Vector3.up*local.y;
                    vertices[i]=filter.transform.InverseTransformPoint(world);
                }
                mesh.vertices=vertices;
                mesh.RecalculateBounds();
                filter.sharedMesh=mesh;
            }
            Pack(go);
        }
        for(float z=-48;z<1200;z+=16){MakeBuilding(z,-1);if(z<352||z>850)MakeBuilding(z,1);}
        for(float z=50;z<1200;z+=85)Imported("Street_Manhole_A",MissionDrive.RoadPoint(z,3)+Vector3.up*.04f,Quaternion.identity,Vector3.one);
        Coast();
        for(float z=-30;z<1250;z+=30){StreetLamp(z,-1);StreetLamp(z+15,1);}
        // Skyline silhouettes behind the street facades.
        for(int i=0;i<80;i++){float z=R(0,1400),h=R(10,25);Cube("Skyline",new Vector3(MissionDrive.RoadPoint(z).x-R(45,180),h/2,z),new Vector3(R(12,25),h,R(12,25)),walls[i%walls.Length]);}
        foreach(float z in new[]{140f,520f,940f}){var p=MissionDrive.RoadPoint(z);Cube("Sign gantry",p+new Vector3(-8,4,0),new Vector3(.2f,8,.2f),steel);Cube("Sign gantry",p+new Vector3(0,8,0),new Vector3(16,.18f,.18f),steel);Cube("Road sign",p+new Vector3(0,7.3f,0),new Vector3(8,1.6f,.15f),glass);Sign("↑  HASTANE  /  ACİL",p+new Vector3(0,7.3f,-.11f),.24f,Color.white);}
        Hospital();Flush();
        var player=Player();
        var trafficColors=new[]{new Color(.7f,.68f,.6f),new Color(.13f,.33f,.44f),new Color(.58f,.14f,.09f),new Color(.65f,.43f,.12f)};
        for(int i=0;i<9;i++){float z=65+i*58;float lane=(i%3-1)*5.5f;var g=new GameObject("Traffic "+i);g.layer=8;CarVisual(g.transform,trafficColors[i%4]);g.transform.SetPositionAndRotation(MissionDrive.RoadPoint(z,lane)+Vector3.up*.05f,MissionDrive.RoadRotation(z));var rb=g.AddComponent<Rigidbody>();rb.isKinematic=true;rb.interpolation=RigidbodyInterpolation.Interpolate;var c=g.AddComponent<BoxCollider>();c.center=new Vector3(0,.75f,-.15f);c.size=new Vector3(2.1f,1.1f,4.3f);var ai=g.AddComponent<TrafficDriver>();ai.z=z;ai.lane=lane;ai.speed=R(9,15);}
        var camera=new GameObject("Chase Camera").AddComponent<Camera>();camera.tag="MainCamera";camera.nearClipPlane=.25f;camera.farClipPlane=650;camera.fieldOfView=60;camera.allowHDR=false;camera.renderingPath=RenderingPath.DeferredShading;camera.backgroundColor=new Color(.036f,.06f,.125f);camera.clearFlags=CameraClearFlags.SolidColor;camera.gameObject.AddComponent<AudioListener>();
        camera.transform.position=player.position+new Vector3(0,4.4f,-8.6f);camera.transform.LookAt(player.position+Vector3.forward*8);
        var mission=new GameObject("Hospital Mission").AddComponent<MissionDrive>();mission.car=player;mission.chaseCamera=camera;mission.input=player.GetComponent<MissionInput>();
        var sun=new GameObject("Dusk sun").AddComponent<Light>();sun.type=LightType.Directional;sun.intensity=.32f;sun.color=new Color(.54f,.69f,1);sun.shadows=LightShadows.Soft;sun.transform.rotation=Quaternion.Euler(14,-35,0);
        RenderSettings.ambientMode=AmbientMode.Trilight;RenderSettings.ambientSkyColor=new Color(.33f,.43f,.56f);RenderSettings.ambientEquatorColor=new Color(.22f,.26f,.32f);RenderSettings.ambientGroundColor=new Color(.14f,.17f,.22f);
        RenderSettings.fog=true;RenderSettings.fogMode=FogMode.ExponentialSquared;RenderSettings.fogColor=new Color(.065f,.095f,.16f);RenderSettings.fogDensity=.003f;
        var sky=new Material(Shader.Find("Skybox/Procedural"));sky.SetColor("_SkyTint",new Color(.28f,.38f,.55f));sky.SetColor("_GroundColor",new Color(.12f,.16f,.2f));sky.SetFloat("_Exposure",.75f);AssetDatabase.DeleteAsset(Generated+"DuskSky.mat");AssetDatabase.CreateAsset(sky,Generated+"DuskSky.mat");RenderSettings.skybox=sky;RenderSettings.sun=sun;
        QualitySettings.antiAliasing=2;QualitySettings.shadowDistance=45;QualitySettings.shadows=ShadowQuality.HardOnly;QualitySettings.pixelLightCount=3;
        PlayerSettings.companyName="Semih";PlayerSettings.productName="Son Yolculuk Istanbul";PlayerSettings.fullScreenMode=FullScreenMode.Windowed;PlayerSettings.defaultScreenWidth=1280;PlayerSettings.defaultScreenHeight=720;PlayerSettings.defaultInterfaceOrientation=UIOrientation.LandscapeLeft;PlayerSettings.resizableWindow=true;PlayerSettings.colorSpace=ColorSpace.Linear;
        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Standalone,"com.semih.sonyolculukistanbul");
        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(),"Assets/Scenes/IstanbulHospital.unity");EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene("Assets/Scenes/IstanbulHospital.unity",true)};AssetDatabase.SaveAssets();
        Debug.Log("UNITY_VEHICLE_3D_READY "+meshId+" city batches");
    }
    public static void BuildMac(){Prepare();RouteCheck.Validate();var r=BuildPipeline.BuildPlayer(EditorBuildSettings.scenes,"Builds/Son Yolculuk Istanbul.app",BuildTarget.StandaloneOSX,BuildOptions.Development);if(r.summary.result!=UnityEditor.Build.Reporting.BuildResult.Succeeded)throw new System.Exception("3D build failed");Debug.Log("UNITY_VEHICLE_3D_BUILD_PASSED");}
}
