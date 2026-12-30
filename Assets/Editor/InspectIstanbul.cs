using UnityEngine;
using UnityEditor;
public static class InspectIstanbul {
 public static void Run(){
 foreach(var guid in AssetDatabase.FindAssets("t:Model",new[]{"Assets/ThirdParty/IstanbulSample/Models"})){
 var path=AssetDatabase.GUIDToAssetPath(guid);var model=AssetDatabase.LoadAssetAtPath<GameObject>(path);var go=Object.Instantiate(model);
 var all=go.GetComponentsInChildren<Renderer>();Bounds b=new Bounds();bool first=true;
 foreach(var r in all){if(first){b=r.bounds;first=false;}else b.Encapsulate(r.bounds);}
 Debug.Log("ISTANBUL_MODEL "+model.name+" "+b);
 foreach(var r in all) Debug.Log("PART "+r.name+" mats="+string.Join(",",System.Array.ConvertAll(r.sharedMaterials,m=>m?m.name:"NULL"))+" bounds="+r.bounds+" mesh="+(r.GetComponent<MeshFilter>()?r.GetComponent<MeshFilter>().sharedMesh.vertexCount:0));
 Object.DestroyImmediate(go);
 }
 }
}
