using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using System.Collections;

namespace StarRush
{
    // Local scene transitions. This build contains no lobby service or match session.
    public sealed class LeagueFlow : MonoBehaviour
    {
        public bool title;
        float opened;
        IEnumerator Start()
        {
            Application.targetFrameRate = 60;
            opened = Time.unscaledTime;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            if (title) {
                yield return new WaitForSecondsRealtime(1.4f);
                SceneManager.LoadScene("MainLobby");
            }
        }
        void Update()
        {
            if (SmokeCapture.Running || title || Time.unscaledTime - opened < .3f) return;
            var kb = Keyboard.current;
            if (kb != null && kb.enterKey.wasPressedThisFrame) EnterPark();
            if (kb != null && kb.escapeKey.wasPressedThisFrame) Application.Quit();
        }
        public void EnterPark() => SceneManager.LoadScene("GameplayTest");
    }
}
