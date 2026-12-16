using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

namespace StarRush
{
    [DefaultExecutionOrder(-100)]
    public sealed class ShoulderView : MonoBehaviour
    {
        public CinemachineThirdPersonFollow rig;
        public Transform facing;
        public float sensitivity = .095f;
        float pitch = 9f, yaw=90, side=1;
        void Start()
        {
            if (SmokeCapture.Running) return;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
        void Update()
        {
            var mouse = SmokeCapture.Running ? null : Mouse.current;
            bool focus = mouse != null && mouse.rightButton.isPressed;
            if (mouse != null) {
                var delta = mouse.delta.ReadValue()*sensitivity*(focus ? .7f : 1);
                yaw += delta.x;
                pitch = Mathf.Clamp(pitch-delta.y,-32,52);
            }
            if (Keyboard.current != null && Keyboard.current.vKey.wasPressedThisFrame) side=1-side;
            rig.CameraSide = Mathf.MoveTowards(rig.CameraSide,side,Time.deltaTime*6);
            rig.CameraDistance = Mathf.MoveTowards(rig.CameraDistance, focus?3.2f:3.85f, Time.deltaTime*5);
            transform.rotation = Quaternion.Euler(pitch,yaw,0);
            facing.rotation = Quaternion.Euler(0,yaw,0);
        }
    }
}
