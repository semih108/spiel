using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
public static class RouteCheck {
 public static void Validate(){
 int failures=0;
 var scene=EditorSceneManager.OpenScene("Assets/Scenes/IstanbulHospital.unity");
 foreach(var f in Object.FindObjectsByType<MeshFilter>(FindObjectsSortMode.None)){
 if(!f.name.StartsWith("City "))continue;
 int count=0;Vector3 first=default;
 foreach(var v in f.sharedMesh.vertices){
 var p=f.transform.TransformPoint(v);
 if(p.z>0&&p.z<1250&&p.y>.25f&&p.y<6&&Mathf.Abs(p.x-MissionDrive.RoadPoint(p.z).x)<7){if(count++==0)first=p;}
 }
 if(count>0)failures++;
 if(count>0)Debug.Log("IN_ROAD "+f.name+" "+count+" "+first);
 }
 if(failures>0)throw new System.Exception("Obstructed route: "+failures);
 Debug.Log("ROUTE_CLEAR");
 }
}
