using UnityEngine;
public class MissionCollision : MonoBehaviour {
 void OnCollisionEnter(Collision c){if(c.gameObject.layer==8)MissionDrive.Instance?.Impact(c.relativeVelocity.magnitude);}
}
