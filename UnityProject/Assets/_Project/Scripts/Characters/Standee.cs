using UnityEngine;

namespace StarRush
{
    // Character concept on a flat cutout while the skinned model is being produced.
    public sealed class Standee : MonoBehaviour
    {
        public Transform viewer;
        void LateUpdate()
        {
            var dir=transform.position-viewer.position;
            dir.y=0;
            if (dir.sqrMagnitude>.01f) transform.rotation=Quaternion.LookRotation(dir);
        }
    }
}
