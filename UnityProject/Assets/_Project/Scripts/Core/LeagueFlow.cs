using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace StarRush
{
    // Boot only. LeagueUI owns all navigation once the lobby opens.
    public sealed class LeagueFlow : MonoBehaviour
    {
        public bool title;
        IEnumerator Start()
        {
            Application.targetFrameRate = 60;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            if (!title) yield break;
            yield return new WaitForSecondsRealtime(1.4f);
            SceneManager.LoadScene("MainLobby");
        }
    }
}
