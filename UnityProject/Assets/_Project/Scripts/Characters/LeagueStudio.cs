using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;

namespace StarRush
{
    public sealed class LeagueStudio : MonoBehaviour
    {
        public Transform model, pip, backdrop;
        public Camera lens;
        float zoom=1, angle=160, spin;
        bool drag;
        void Update()
        {
            var m=Mouse.current;
            if(m==null || PolishProbe.Running || (LeagueUI.Blocked && !LeagueUI.Previewing)) { drag=false; return; }
            bool free=!EventSystem.current || !EventSystem.current.IsPointerOverGameObject();
            if(m.leftButton.wasPressedThisFrame) drag=free;
            if(!m.leftButton.isPressed) drag=false;
            if(drag) spin=-m.delta.ReadValue().x*.39f/Mathf.Max(.004f,Time.unscaledDeltaTime);
            else spin=Mathf.Lerp(spin,0,1-Mathf.Exp(-12*Time.unscaledDeltaTime));
            angle+=spin*Time.unscaledDeltaTime;
            model.rotation=Quaternion.Euler(0,angle,0);
            if(free) zoom=Mathf.Clamp(zoom+Mathf.Clamp(m.scroll.ReadValue().y,-1,1)*.045f,.87f,1.31f);
        }
        void LateUpdate()
        {
            float dt=Time.unscaledDeltaTime;
            float target=28/zoom*Mathf.Max(1,1.46f/lens.aspect);
            lens.fieldOfView=Mathf.Lerp(lens.fieldOfView,target,1-Mathf.Exp(-dt*11));
            float h=24*Mathf.Tan(lens.fieldOfView*Mathf.Deg2Rad*.5f);
            h*=Mathf.Max(1, lens.aspect/(16f/9));
            backdrop.localScale=new Vector3(h*16/9,h,1)*1.005f;
            float t=Time.time;
            pip.position=new Vector3(.86f+.047f*Mathf.Sin(t*1.8f),.60f+.065f*Mathf.Sin(t*2.6f),-.15f);
            pip.rotation=Quaternion.Euler(0,0,6*Mathf.Sin(t*2));
        }
    }
}
