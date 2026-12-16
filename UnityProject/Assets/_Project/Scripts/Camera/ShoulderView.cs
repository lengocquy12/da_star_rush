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
        [Range(.01f,.3f)] public float sensitivity = .095f;
        [Range(.3f,1f)] public float shoulder = .86f;
        [Range(2.8f,4)] public float distance = 3.42f, focusDistance = 2.9f;
        public float pitch = 9, yaw = 90;
        bool locked;
        float side=1;
        void SetLock(bool active)
        {
            if(locked==active) return;
            Cursor.lockState=active ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible=!active; locked=active;
        }
        void OnDisable() => SetLock(false);
        void Update()
        {
            if (PolishProbe.Running) return;
            bool manual=!SmokeCapture.Running && !LeagueUI.Blocked && (Application.isFocused || Application.isBatchMode);
            bool skip=locked!=manual;
            SetLock(manual);
            if (LeagueUI.Blocked) return;
            var mouse=manual && !skip ? Mouse.current : null;
            bool aiming=mouse!=null && mouse.rightButton.isPressed;
            // Mouse delta is the integral since the last input update. Do not scale it by dt.
            Vector2 delta=mouse==null ? Vector2.zero : mouse.delta.ReadValue()*sensitivity*(aiming?.7f:1);
            Look(delta,aiming,Keyboard.current!=null && Keyboard.current.vKey.wasPressedThisFrame,Time.deltaTime);
        }
        public void Look(Vector2 delta,bool aiming,bool swap,float dt)
        {
            yaw=Mathf.Repeat(yaw+delta.x,360);
            pitch=Mathf.Clamp(pitch-delta.y,-32,52);
            if(swap) side=1-side;
            rig.ShoulderOffset.x=shoulder;
            rig.CameraSide=Mathf.MoveTowards(rig.CameraSide,side,dt*5);
            rig.CameraDistance=Mathf.MoveTowards(rig.CameraDistance,aiming?focusDistance:distance,dt*4.8f);
            transform.rotation=Quaternion.Euler(pitch,yaw,0);
        }
    }
}
