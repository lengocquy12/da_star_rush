using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace StarRush
{
    public static class RushDisplay
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Configure()
        {
            bool integrated=SystemInfo.graphicsDeviceVendor.ToLowerInvariant().Contains("intel");
            int tier=LocalProfile.GetInt("rush.graphics",integrated || SystemInfo.graphicsMemorySize<3072 ? 1 : 2);
            SetQuality(tier,false);
            Application.targetFrameRate=60;
            Debug.Log($"RUSH GPU={SystemInfo.graphicsDeviceName} {SystemInfo.graphicsDeviceType} display={Screen.currentResolution} buffer={Screen.width}x{Screen.height} dpi={Screen.dpi} mode={Screen.fullScreenMode}");
        }
        public static void SetQuality(int index) => SetQuality(index,true);
        public static void SetQuality(int index,bool save)
        {
            index=Mathf.Clamp(index,0,2);
            QualitySettings.SetQualityLevel(index,true);
            QualitySettings.vSyncCount=0;
            QualitySettings.globalTextureMipmapLimit=0;
            if(save && LocalProfile.CanRecord) LocalProfile.SetInt("rush.graphics",index);
            var pipe=GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
            if(pipe) Debug.Log($"RUSH quality={QualitySettings.names[index]} scale={pipe.renderScale} samples={pipe.msaaSampleCount} shadows={pipe.shadowDistance}");
        }
        public static void SetScreen(int width,int height,FullScreenMode mode)
        {
            Screen.SetResolution(width,height,mode);
        }
    }
}
