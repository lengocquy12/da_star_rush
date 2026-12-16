using UnityEngine;
namespace StarRush
{
    public sealed class ContactShadow : MonoBehaviour
    {
        public Transform feet;
        void LateUpdate() {
            if(Physics.Raycast(feet.position+Vector3.up*.3f,Vector3.down,out var hit,8,1)) {
                transform.position=hit.point+hit.normal*.021f;
                transform.rotation=Quaternion.FromToRotation(Vector3.back,hit.normal);
            } else transform.position=Vector3.down*100;
        }
    }
}
