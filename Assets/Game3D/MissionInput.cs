using UnityEngine;
using Tips.Part_7_End;
public class MissionInput : MonoBehaviour, IVehicleInput {
 public bool Handbrake{get;private set;} public float Steering{get;private set;} public float Throttle{get;private set;}
 public bool TestMode;public float TestThrottle,TestSteer;public bool TestBrake;
 public void Clear(){Throttle=0;Steering=0;Handbrake=true;}
 public void Sample(){
  if(MissionDrive.Instance==null||!MissionDrive.Instance.IsDriving){Clear();return;}
  if(TestMode){Throttle=TestThrottle;Steering=TestSteer;Handbrake=TestBrake;return;}
  float turn=(Input.GetKey(KeyCode.D)||Input.GetKey(KeyCode.RightArrow)?1:0)-(Input.GetKey(KeyCode.A)||Input.GetKey(KeyCode.LeftArrow)?1:0);
  float gas=(Input.GetKey(KeyCode.W)||Input.GetKey(KeyCode.UpArrow)?1:0)-(Input.GetKey(KeyCode.S)||Input.GetKey(KeyCode.DownArrow)?1:0);
  bool brake=Input.GetKey(KeyCode.Space);
  if(Input.touchCount>0){for(int i=0;i<Input.touchCount;i++){var t=Input.GetTouch(i);if(t.phase!=TouchPhase.Ended&&t.phase!=TouchPhase.Canceled) ReadPointer(t.position,ref turn,ref gas,ref brake);}}
  else if(Input.GetMouseButton(0))ReadPointer(Input.mousePosition,ref turn,ref gas,ref brake);
  Steering=Mathf.MoveTowards(Steering,Mathf.Clamp(turn,-1,1),Time.deltaTime*2.7f);Throttle=Mathf.Clamp(gas,-1,1);Handbrake=brake;
 }
 void ReadPointer(Vector2 p,ref float turn,ref float gas,ref bool brake){p=new Vector2(p.x/Screen.width*1280,(1-p.y/Screen.height)*720);if(MissionDrive.LeftRect.Contains(p))turn-=1;if(MissionDrive.RightRect.Contains(p))turn+=1;if(MissionDrive.GasRect.Contains(p))gas=1;if(MissionDrive.BrakeRect.Contains(p))brake=true;}
}
