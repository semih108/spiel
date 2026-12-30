using UnityEngine;
using UnityEditor;
public static class InspectVehicle {
 public static void Run() {
 var model=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ThirdParty/UnityVehicleSample/Models/SkyCar.fbx");
 var go=Object.Instantiate(model);
 foreach(var r in go.GetComponentsInChildren<Renderer>()) Debug.Log("MODEL "+r.name+" pos="+r.transform.position+" bounds="+r.bounds+" rot="+r.transform.eulerAngles);
 Object.DestroyImmediate(go);
 }
}
