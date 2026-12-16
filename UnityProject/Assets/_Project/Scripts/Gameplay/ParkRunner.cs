using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace StarRush
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class ParkRunner : MonoBehaviour
    {
        public float speed = 5.4f, sprint = 8.1f, gravity = 24f;
        public Transform focus;
        CharacterController motor;
        float vertical, nextBurst, burstEnd;
        Vector3 burst, start;
        void Awake() { motor = GetComponent<CharacterController>(); start = transform.position; }
        void Update()
        {
            if (SmokeCapture.Running && motor.isGrounded) return;
            var k = SmokeCapture.Running ? null : Keyboard.current;
            if (k != null && k.escapeKey.wasPressedThisFrame) {
                SceneManager.LoadScene("MainLobby");
                return;
            }
            Vector2 axis = k == null ? Vector2.zero : new Vector2(
                (k.dKey.isPressed?1:0) - (k.aKey.isPressed?1:0),
                (k.wKey.isPressed?1:0) - (k.sKey.isPressed?1:0));
            Step(axis, k != null && k.leftShiftKey.isPressed, k != null && k.spaceKey.wasPressedThisFrame,
                k != null && k.leftCtrlKey.wasPressedThisFrame, Time.deltaTime);
        }
        public void Step(Vector2 axis, bool fast, bool jump, bool dodge, float dt)
        {
            var direction = Quaternion.Euler(0,focus.eulerAngles.y,0) * Vector3.ClampMagnitude(new Vector3(axis.x,0,axis.y),1);
            if (motor.isGrounded && vertical <= 0) {
                vertical = jump ? 8.4f : -2;
                if (Physics.Raycast(transform.position + Vector3.up * .3f, Vector3.down, out var hit, .55f, 1)
                    && hit.collider.name.StartsWith("JumpPad")) vertical = 16f;
                if (dodge && Time.time >= nextBurst && direction.sqrMagnitude > 0) {
                    burst = direction; burstEnd = Time.time + .18f; nextBurst = Time.time + 4;
                }
            }
            vertical -= gravity * dt;
            Vector3 move = Time.time < burstEnd ? burst * 14 : direction * (fast ? sprint : speed);
            motor.Move((move + Vector3.up * vertical)*dt);
            if (transform.position.y < -6 || Mathf.Abs(transform.position.x)>48 || Mathf.Abs(transform.position.z)>32) {
                motor.enabled = false; transform.position = start; motor.enabled = true; vertical=0;
            }
        }
    }
}
