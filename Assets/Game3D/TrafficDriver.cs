using UnityEngine;
public class TrafficDriver : MonoBehaviour {
 public float lane,speed=11,z; Rigidbody body;
 void Awake(){body=GetComponent<Rigidbody>();}
 void FixedUpdate(){var m=MissionDrive.Instance;if(m==null||!m.IsDriving)return;z+=speed*Time.fixedDeltaTime;if(z<m.car.position.z-35)z=m.car.position.z+200;if(z>MissionDrive.FinishZ-25){gameObject.SetActive(false);return;}body.MovePosition(MissionDrive.RoadPoint(z,lane)+Vector3.up*.05f);body.MoveRotation(MissionDrive.RoadRotation(z));}
}
