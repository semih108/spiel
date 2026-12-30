#if DEVELOPMENT_BUILD || UNITY_EDITOR
using UnityEngine;
using System.Collections;
public static class FrameCheck {
 [RuntimeInitializeOnLoadMethod]
 static void Start(){
 if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-frame-check")<0)return;
 var m=Object.FindFirstObjectByType<MissionDrive>();
 m.StartCoroutine(Measure(m));
 }
 static IEnumerator Measure(MissionDrive m){
 Application.runInBackground=true;
 m.Begin();m.input.TestMode=true;m.input.TestThrottle=.75f;
 var frames=new System.Collections.Generic.List<float>(1200);
 float start=Time.realtimeSinceStartup;
 while(Time.realtimeSinceStartup-start<9){
 yield return null;
 if(Time.realtimeSinceStartup-start>2)frames.Add(Time.unscaledDeltaTime*1000);
 }
 frames.Sort();
 Debug.Log($"FRAMES {Screen.width}x{Screen.height} n={frames.Count} median={frames[frames.Count/2]} p95={frames[frames.Count*95/100]} max={frames[frames.Count-1]} z={m.car.position.z}");
 Application.Quit();
 }
}
#endif
