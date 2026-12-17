using System;
using UnityEngine;

namespace StarRush
{
    // Batch runs have a separate namespace, including reads at BeforeSceneLoad.
    static class LocalProfile
    {
        static readonly string prefix=Application.isBatchMode?"StarRush.QA.":"";
        static readonly bool persistence=Application.isBatchMode &&
            Array.Exists(Environment.GetCommandLineArgs(),s=>s=="saveProfile" || s=="loadProfile");
        public static bool CanRecord=>persistence || (!Application.isBatchMode && !PolishProbe.Running);
        public static float GetFloat(string key,float fallback=0)=>PlayerPrefs.GetFloat(prefix+key,fallback);
        public static int GetInt(string key,int fallback=0)=>PlayerPrefs.GetInt(prefix+key,fallback);
        public static void SetFloat(string key,float value)
        {
            PlayerPrefs.SetFloat(prefix+key,value);
            PlayerPrefs.Save();
        }
        public static void SetInt(string key,int value)
        {
            PlayerPrefs.SetInt(prefix+key,value);
            PlayerPrefs.Save();
        }
        public static void BeginTest()
        {
            if(!persistence)throw new InvalidOperationException("QA namespace required");
            PlayerPrefs.DeleteKey(prefix+"SkyPark.Lap1");
            PlayerPrefs.Save();
        }
    }
}
