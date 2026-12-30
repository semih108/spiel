using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using System.Linq;
public static class IstanbulAssets {
 public const string Root="Assets/ThirdParty/IstanbulSample/";
 public const string Output="Assets/GeneratedIstanbul/";
 static Dictionary<string,Material> materials=new();
 public static Material Get(string name)=>materials[name];
 public static void Prepare(){
 materials.Clear();
        Make("MM_City_Asphalt", new Color(1.0f,1.0f,1.0f,1.0f), 0.0f,1.0f,1.0f,0.0f, new Color(0.0f,0.0f,0.0f,1.0f), new Vector2(0.33333334f,0.33333334f), false, "Textures/asphalt_05_diffn_1k.png", "Textures/asphalt_05_nor_1k.jpg", "Textures/asphalt_05_ms_1k.png", "Textures/asphalt_05_ao_1k.jpg");
        Make("MM_City_Asphalt_Repair", new Color(1.0f,1.0f,1.0f,1.0f), 0.0f,1.0f,1.0f,0.0f, new Color(0.0f,0.0f,0.0f,1.0f), new Vector2(0.33333334f,0.33333334f), false, "Textures/road_damaged_diffn_1k.png", "Textures/road_damaged_nor_1k.jpg", "Textures/road_damaged_ms_1k.png", "Textures/road_damaged_ao_1k.jpg");
        Make("MM_City_Concrete_Curb", new Color(1.0f,1.0f,1.0f,1.0f), 0.0f,1.0f,1.0f,0.0f, new Color(0.0f,0.0f,0.0f,1.0f), new Vector2(0.8333333f,0.8333333f), false, "Textures/concrete_floor_worn_001_diff_1k.jpg", "Textures/concrete_floor_worn_001_nor_1k.jpg", "Textures/concrete_floor_worn_001_ms_1k.png", "Textures/concrete_floor_worn_001_ao_1k.jpg");
        Make("MM_City_Concrete_Pavement", new Color(1.0f,1.0f,1.0f,1.0f), 0.0f,1.0f,1.0f,0.0f, new Color(0.0f,0.0f,0.0f,1.0f), new Vector2(0.625f,0.625f), false, "Textures/concrete_pavement_03_diffn_1k.png", "Textures/concrete_pavement_03_nor_1k.jpg", "Textures/concrete_pavement_03_ms_1k.png", "Textures/concrete_pavement_03_ao_1k.jpg");
        Make("MM_City_Metal_Steel", new Color(0.3f,0.31f,0.33f,1.0f), 0.85f,0.55f,1.0f,0.0f, new Color(0.0f,0.0f,0.0f,1.0f), new Vector2(1.0f,1.0f), false, "", "", "", "");
        Make("MM_Int_PBR_ABS", new Color(1.0f,1.0f,1.0f,1.0f), 0.0f,1.0f,1.0f,0.0f, new Color(0.0f,0.0f,0.0f,1.0f), new Vector2(1.0f,1.0f), true, "", "Textures/ABS_NormalGL_1k.png", "Textures/ABS_Rough_1k_ms.png", "");
        Make("MM_Int_PBR_Chrome", new Color(0.9163f,0.9261f,0.9357f,1.0f), 1.0f,1.0f,1.0f,0.0f, new Color(0.0f,0.0f,0.0f,1.0f), new Vector2(1.0f,1.0f), true, "", "Textures/BrushedMetal_NormalGL_1k.png", "Textures/BrushedMetal_Rough_1k_ms_m.png", "");
        Make("MM_Int_PBR_Glass", new Color(0.9822f,0.9956f,1.0f,0.18f), 0.0f,1.0f,1.0f,1.0f, new Color(0.0f,0.0f,0.0f,1.0f), new Vector2(1.0f,1.0f), true, "", "Textures/Glass_NormalGL_1k.png", "Textures/Glass_Rough_1k_ms.png", "");
        Make("MM_Int_PBR_GraniteTile", new Color(1.0f,1.0f,1.0f,1.0f), 0.0f,1.0f,0.4f,0.0f, new Color(0.0f,0.0f,0.0f,1.0f), new Vector2(0.8333333f,0.8333333f), true, "Textures/granite_tile_03_diff_1k.jpg", "Textures/granite_tile_03_nor_1k.jpg", "Textures/granite_tile_03_rough_1k_ms.png", "Textures/granite_tile_03_ao_1k.jpg");
        Make("MM_Int_PBR_LED", new Color(1.0f,1.0f,1.0f,1.0f), 0.0f,0.85f,1.0f,0.0f, new Color(1.9f,1.92f,2.0f,2.0f), new Vector2(1.0f,1.0f), true, "", "", "", "");
        Make("MM_Int_PBR_Laminate", new Color(1.0f,1.0f,1.0f,1.0f), 0.0f,1.0f,1.0f,0.0f, new Color(0.0f,0.0f,0.0f,1.0f), new Vector2(1.0f,1.0f), true, "", "Textures/PrintCoat_NormalGL_1k.png", "Textures/PrintCoat_Rough_1k_ms.png", "");
        Make("MM_Int_PBR_Plaster", new Color(1.0f,1.0f,1.0f,1.0f), 0.0f,1.0f,0.3f,0.0f, new Color(0.0f,0.0f,0.0f,1.0f), new Vector2(0.5f,0.5f), true, "Textures/white_stucco_diff_1k.jpg", "Textures/white_stucco_nor_1k.jpg", "Textures/white_stucco_rough_1k_ms.png", "Textures/white_stucco_ao_1k.jpg");
        Make("MM_Int_PBR_PowderCoat", new Color(1.0f,1.0f,1.0f,1.0f), 0.0f,1.0f,1.0f,0.0f, new Color(0.0f,0.0f,0.0f,1.0f), new Vector2(1.0f,1.0f), true, "", "Textures/PowderCoat_NormalGL_1k.png", "Textures/PowderCoat_Rough_1k_ms.png", "");
        Make("MM_Int_PBR_Rubber", new Color(1.0f,1.0f,1.0f,1.0f), 0.0f,0.22000003f,0.6f,0.0f, new Color(0.0f,0.0f,0.0f,1.0f), new Vector2(1.0f,1.0f), true, "", "Textures/PowderCoat_NormalGL_1k.png", "", "");
        Make("MM_Int_PBR_Stainless", new Color(0.7797f,0.7918f,0.8036f,1.0f), 1.0f,1.0f,1.0f,0.0f, new Color(0.0f,0.0f,0.0f,1.0f), new Vector2(1.0f,1.0f), true, "", "Textures/BrushedMetal_NormalGL_1k.png", "Textures/BrushedMetal_Rough_1k_ms_m.png", "");
        Make("MM_Int_PrintTrim", new Color(1.0f,1.0f,1.0f,1.0f), 0.0f,0.45f,1.0f,0.0f, new Color(0.0f,0.0f,0.0f,1.0f), new Vector2(1.0f,1.0f), true, "Textures/Shop_Print_Atlas_1024.png", "", "", "");
        Make("MM_Prop_ReflWhite", new Color(0.7f,0.7f,0.68f,1.0f), 0.0f,0.45f,1.0f,0.0f, new Color(0.0f,0.0f,0.0f,1.0f), new Vector2(1.0f,1.0f), false, "", "", "", "");
        Make("MM_Road_DrainSlot", new Color(0.01f,0.01f,0.012f,1.0f), 0.0f,0.3f,1.0f,0.0f, new Color(0.0f,0.0f,0.0f,1.0f), new Vector2(1.0f,1.0f), false, "", "", "", "");
        Make("MM_Road_Paint_White", new Color(0.8f,0.8f,0.8f,1.0f), 0.1f,0.78f,1.0f,0.0f, new Color(0.0f,0.0f,0.0f,1.0f), new Vector2(1.0f,1.0f), false, "", "", "", "");
        Make("MM_Road_Tactile", new Color(0.6f,0.45f,0.03f,1.0f), 0.0f,0.3f,1.0f,0.0f, new Color(0.0f,0.0f,0.0f,1.0f), new Vector2(1.0f,1.0f), false, "", "", "", "");
 }
 static Texture2D Texture(string name,bool normal,bool linear){
 if(string.IsNullOrEmpty(name))return null;
 var path=Root+name;var importer=AssetImporter.GetAtPath(path) as TextureImporter;
 if(importer){var type=normal?TextureImporterType.NormalMap:TextureImporterType.Default;
 if(importer.textureType!=type||importer.sRGBTexture==linear){importer.textureType=type;importer.sRGBTexture=!linear;importer.maxTextureSize=1024;importer.SaveAndReimport();}}
 return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
 }
 static void Make(string name,Color color,float metallic,float smoothness,float bump,float surface,Color emission,Vector2 tiling,bool vertex,string albedo,string normal,string packed,string ao){
 var shader=Shader.Find(vertex&&surface==0?"SonYolculuk/Vertex PBR":"Standard");
 var path=Output+name+".mat";var m=AssetDatabase.LoadAssetAtPath<Material>(path);if(!m){m=new Material(shader);AssetDatabase.CreateAsset(m,path);}m.shader=shader;m.name=name;
 m.color=color;m.SetFloat("_Metallic",metallic);m.SetFloat("_Glossiness",smoothness);m.SetFloat("_GlossMapScale",smoothness);m.SetFloat("_BumpScale",bump);
 if(albedo!=""){m.mainTexture=Texture(albedo,false,false);m.mainTextureScale=tiling;}
 if(normal!=""){m.SetTexture("_BumpMap",Texture(normal,true,true));m.SetTextureScale("_BumpMap",tiling);m.EnableKeyword("_NORMALMAP");}
 if(packed!=""){m.SetTexture("_MetallicGlossMap",Texture(packed,false,true));m.SetTextureScale("_MetallicGlossMap",tiling);m.EnableKeyword("_METALLICGLOSSMAP");}
 if(ao!=""){m.SetTexture("_OcclusionMap",Texture(ao,false,true));m.SetTextureScale("_OcclusionMap",tiling);}
 m.SetColor("_EmissionColor",emission);if(emission.maxColorComponent>1)m.EnableKeyword("_EMISSION");
 if(surface>0){m.SetFloat("_Mode",3);m.SetInt("_SrcBlend",(int)UnityEngine.Rendering.BlendMode.One);m.SetInt("_DstBlend",(int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);m.SetInt("_ZWrite",0);m.EnableKeyword("_ALPHAPREMULTIPLY_ON");m.renderQueue=3000;}
 m.enableInstancing=true;EditorUtility.SetDirty(m);materials[name]=m;
 }
 public static GameObject Spawn(string name,Transform parent,Vector3 position,Quaternion rotation,Vector3 scale){
 var guid=AssetDatabase.FindAssets(name+" t:Model",new[]{Root+"Models"}).First();
 var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(guid));
 // Keep the FBX axis conversion and unit scale below the placement transform.
 var go=new GameObject();
 go.transform.SetParent(parent,false);
 Object.Instantiate(prefab,go.transform,false);go.name="Istanbul sample - "+name;go.transform.SetPositionAndRotation(position,rotation);go.transform.localScale=scale;
 // FBX exports contain LOD0 and LOD1 as siblings; use LOD0 once, never both overlapping.
 foreach(var r in go.GetComponentsInChildren<Renderer>()){
 if(r.name.Contains("__LOD")){r.gameObject.SetActive(false);continue;}
 var list=r.sharedMaterials;for(int i=0;i<list.Length;i++)if(list[i]&&materials.TryGetValue(list[i].name,out var mapped))list[i]=mapped;r.sharedMaterials=list;
 }
 return go;
 }
}
