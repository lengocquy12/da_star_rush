using System;
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
using Unity.Profiling;

namespace StarRush
{
    public sealed class SmokeCapture : MonoBehaviour
    {
        public static bool Running { get; private set; }
        static void Capture(string file)
        {
            // The OS swap chain is black in a headless player. Render the scene and its canvas together.
            Camera cam = Camera.main;
            Canvas canvas = FindFirstObjectByType<Canvas>();
            var previous = RenderTexture.active;
            var rt = RenderTexture.GetTemporary(1280,720,24,RenderTextureFormat.ARGB32);
            cam.targetTexture=rt;
            canvas.renderMode=RenderMode.ScreenSpaceCamera;
            canvas.worldCamera=cam;
            canvas.planeDistance=.5f;
            Canvas.ForceUpdateCanvases();
            cam.Render();
            RenderTexture.active=rt;
            var tex = new Texture2D(rt.width,rt.height,TextureFormat.RGB24,false);
            tex.ReadPixels(new Rect(0,0,rt.width,rt.height),0,0);
            tex.Apply();
            File.WriteAllBytes(Path.GetFullPath(file),tex.EncodeToPNG());
            Destroy(tex);
            canvas.renderMode=RenderMode.ScreenSpaceOverlay;
            cam.targetTexture=null;
            RenderTexture.active=previous;
            RenderTexture.ReleaseTemporary(rt);
        }

        IEnumerator Start()
        {
            if(Array.IndexOf(Environment.GetCommandLineArgs(),"-starRushSmoke")<0) yield break;
            Running=true;
            Application.runInBackground=true;
            DontDestroyOnLoad(gameObject);
            yield return new WaitForSecondsRealtime(2.6f);
            if(SceneManager.GetActiveScene().name!="MainLobby") { Application.Quit(11); yield break; }
            Debug.Log("STAR_RUSH Lobby loaded");
            Capture("UnityLobby.png");
            yield return new WaitForSecondsRealtime(1.5f);
            SceneManager.LoadScene("GameplayTest");
            yield return new WaitForSecondsRealtime(1f);
            var runner = FindFirstObjectByType<ParkRunner>();
            if(!runner) { Application.Quit(12); yield break; }
            var start = runner.transform.position;
            for(float t=0;t<.7f;t+=Time.deltaTime) {
                runner.Step(Vector2.up,true,false,false,Time.deltaTime);
                yield return null;
            }
            yield return new WaitForSecondsRealtime(.35f);
            Debug.Log("STAR_RUSH Player "+start+" to "+runner.transform.position);
            Capture("UnityPark.png");
            bool moved = runner.transform.position.x>start.x+1 && runner.transform.position.y > -1;
            var ground = runner.transform.position.y;
            runner.Step(Vector2.zero,false,true,false,1f/60);
            float peak=ground;
            for(float t=0;t<1.5f;t+=Time.deltaTime) {
                peak=Mathf.Max(peak,runner.transform.position.y);
                yield return null;
            }
            Debug.Log("STAR_RUSH Jump height="+(peak-ground)+" landed="+runner.transform.position.y);
            using(var memory=ProfilerRecorder.StartNew(ProfilerCategory.Memory,"Total Used Memory"))
            using(var renders=ProfilerRecorder.StartNew(ProfilerCategory.Render,"Draw Calls Count")){
                var dt=new float[120];
                for(int j=0;j<dt.Length;j++){yield return null; dt[j]=1000f*Time.unscaledDeltaTime;}
                Array.Sort(dt);
                Debug.Log("STAR_RUSH Diagnostics (batch, idle) samples=120 frame_ms_p50="+dt[59]+" p95="+dt[113]
                    +" memory_B="+(memory.Valid?memory.LastValue:-1)+" draws="+(renders.Valid?renders.LastValue:-1));
            }
            Application.Quit(moved && peak-ground>.65f && Mathf.Abs(ground-runner.transform.position.y)<.25f ? 0 : 13);
        }
    }
}
