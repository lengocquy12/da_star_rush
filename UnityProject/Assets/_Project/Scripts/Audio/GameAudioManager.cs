using UnityEngine;
using UnityEngine.Audio;

namespace StarRush
{
    public enum Cue { Rush, RushOut, Barrier, Shatter, Absorb, Dodge, Ready, Reject, Wave, Bubble, Glove, Pulse, Switch, Refill, Dry, Contact, Pop, Star, Gate, Finish,
        NovaBasic, NovaQ, NovaE, NovaF, PixieBasic, PixieQ, PixieE, PixieF, BoltBasic, BoltQ, BoltE, BoltF, NYXBasic, NYXQ, NYXE, NYXF, LyraBasic, LyraQ, LyraE, LyraF, VoiceNovaM, VoiceNovaF, VoicePixieM, VoicePixieF, VoiceBoltM, VoiceBoltF, VoiceNYXM, VoiceNYXF, VoiceLyraM, VoiceLyraF,
        HealPing, LinkLost, ShieldCrack, Gauntlet, ScopeBell, ReturnVeil,
        Step, Stride, Jump, Land, Pad, Air, Click, Wind, Park, Motor, Lobby, Track }

    // Scene-local sources. Mixer parameters are set from Start, after Unity loads the snapshot.
    public sealed class GameAudioManager : MonoBehaviour
    {
        public static GameAudioManager Current {get;private set;}
        public static readonly string[] Keys={"Master","Music","SFX","Environment","UI"};
        static readonly string[] Routes={"Master","Music","Character","Environment","UI","Skills"};
        readonly float[] levels={.85f,.53f,.89f,.57f,.68f};
        readonly AudioMixerGroup[] buses=new AudioMixerGroup[6];
        readonly AudioClip[] bank=new AudioClip[(int)Cue.Track+1];
        readonly AudioSource[] voices=new AudioSource[16];
        readonly int[] counts=new int[(int)Cue.Track+1];
        AudioMixer mixer;
        AudioSource air;
        int next;
        public event System.Action<Cue,float,float> Played;
        public bool Muted {get;private set;}
        public int Count(Cue cue)=>counts[(int)cue];
        public float Level(int group)=>levels[group];

        public void Initialize(bool playing)
        {
            Current=this;
            mixer=Resources.Load<AudioMixer>("StarRush");
            for(int i=0;i<Routes.Length;i++)buses[i]=System.Array.Find(mixer.FindMatchingGroups(Routes[i]),g=>g.name==Routes[i]);
            for(int i=0;i<bank.Length;i++)bank[i]=Resources.Load<AudioClip>("Arcade/"+(Cue)i);
            for(int i=0;i<voices.Length;i++) voices[i]=Voice();
            for(int i=0;i<levels.Length;i++) {
                if(i==4 && LocalProfile.GetInt("League.Click",1)==0)levels[i]=0;
                levels[i]=Mathf.Clamp01(LocalProfile.GetFloat("Audio."+Keys[i],levels[i]));
            }
            Muted=LocalProfile.GetInt("Audio.Mute",0)!=0;
            Apply();
            Loop(playing?Cue.Track:Cue.Lobby,1,.53f);
            Loop(Cue.Wind,3,.22f);
            Loop(Cue.Park,3,.17f);
            if(playing) {
                Loop(Cue.Motor,3,.068f);
                air=Loop(Cue.Air,2,0);
            }
        }
        AudioSource Voice()
        {
            var v=gameObject.AddComponent<AudioSource>();
            v.playOnAwake=false;v.spatialBlend=0;
            return v;
        }
        AudioSource Loop(Cue cue,int bus,float volume)
        {
            var v=Voice();
            v.loop=true;v.clip=bank[(int)cue];v.volume=volume;
            v.outputAudioMixerGroup=buses[bus];v.Play();
            return v;
        }
        public void Speed(float amount)
        {
            if(air)air.volume=Mathf.MoveTowards(air.volume,Mathf.Clamp01(amount)*.17f,Time.deltaTime);
        }
        public void ClassSound(Hero hero,int index,float volume=.51f)
        {
            Play((Cue)((int)Cue.NovaBasic+(int)hero*4+index),volume);
        }
        public void Call(AppearanceDefinition look)=>Play((Cue)((int)Cue.VoiceNovaM+2*(int)look.Class.Id+(look.Female?1:0)),.55f);
        public void Play(Cue cue,float volume=.65f,float pitch=1)
        {
            int id=(int)cue;
            int bus=cue==Cue.Click?4:id>=(int)Cue.Step?2:5;
            var v=voices[next];
            next=(next+1)%voices.Length;
            v.Stop();
            v.outputAudioMixerGroup=buses[bus]; v.ignoreListenerPause=bus==4;
            v.pitch=pitch;v.volume=volume;
            v.clip=bank[id]; v.Play();
            counts[id]++;
            Played?.Invoke(cue,volume,pitch);
        }
        public bool Playing(Cue cue)
        {
            foreach(var v in voices)if(v.clip==bank[(int)cue] && v.isPlaying)return true;
            return false;
        }
        public void Set(int index,float value)
        {
            levels[index]=Mathf.Clamp01(value);
            LocalProfile.SetFloat("Audio."+Keys[index],levels[index]);
            Apply();
        }
        public void Mute(bool muted)
        {
            Muted=muted;LocalProfile.SetInt("Audio.Mute",muted?1:0);
            Apply();
        }
        void Apply()
        {
            for(int i=0;i<Routes.Length;i++) {
                float gain=i==0 && Muted?0:levels[i==5?2:i];
                if(!mixer.SetFloat(Routes[i]+"Level",gain<.0001f?-80:20*Mathf.Log10(gain)))
                    Debug.LogError("Mixer parameter missing "+Routes[i]);
            }
        }
        void OnDestroy()
        {
            if(Current==this) { Current=null; AudioListener.pause=false; }
        }
    }
}
