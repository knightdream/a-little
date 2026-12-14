using System.Text.RegularExpressions;
using UnityEngine;

namespace NewGame.CaveStory
{
    public sealed partial class OpeningGame
    {
        public CaveMixer Sound {get;private set;}
        private AudioClip mixClip;
        private float volumeUntil;
        public volatile float OutputPeak;

        void InitSound()
        {
            int rate=AudioSettings.outputSampleRate;
            if(rate<=0)rate=48000;
            Sound=new CaveMixer(Resources.Load<TextAsset>("CaveStory/AudioBank").bytes,rate);
            Sound.MusicVolume=Mathf.Clamp01(PlayerPrefs.GetFloat("MusicVolume",.7f));
            Sound.EffectVolume=Mathf.Clamp01(PlayerPrefs.GetFloat("EffectVolume",.7f));
            if(!FindFirstObjectByType<AudioListener>())DisplayCamera.gameObject.AddComponent<AudioListener>();
            var source=gameObject.AddComponent<AudioSource>();
            source.loop=true;source.spatialBlend=0;
            mixClip=AudioClip.Create("Organya and PixTone",rate,2,rate,false);
            source.clip=mixClip;source.Play();
        }

        void OnAudioFilterRead(float[] samples,int channels)
        {
            var mixer=Sound;
            if(mixer==null)return;
            mixer.Render(samples,channels);
            float peak=0;
            foreach(float x in samples)peak=System.Math.Max(peak,System.Math.Abs(x));
            OutputPeak=peak;
        }

        public static int TitleMusic(int ticks)=>new TitleRecord(ticks).Music;

        // Old saves have no music field. Look only in the arrival event, never in later cutscenes.
        int StageMusic(string stage)
        {
            var asset=Resources.Load<TextAsset>("CaveStory/Maps/"+stage+"_tsc");
            var m=Regex.Match(StageScript.Decode(asset.bytes),@"#0090[^#]*?<CMU(\d{4})");
            return m.Success?int.Parse(m.Groups[1].Value):0;
        }

        bool HandleVolume()
        {
            int music=(Input.GetKeyDown(KeyCode.F7)?1:0)-(Input.GetKeyDown(KeyCode.F6)?1:0);
            int effect=(Input.GetKeyDown(KeyCode.F10)?1:0)-(Input.GetKeyDown(KeyCode.F8)?1:0);
            if(music==0&&effect==0)return false;
            AdjustVolume(music,effect);
            return true;
        }
        void AdjustVolume(int music,int effect)
        {
            Sound.MusicVolume=Mathf.Clamp01(Mathf.Round(Sound.MusicVolume*10+music)/10);
            Sound.EffectVolume=Mathf.Clamp01(Mathf.Round(Sound.EffectVolume*10+effect)/10);
            PlayerPrefs.SetFloat("MusicVolume",Sound.MusicVolume);
            PlayerPrefs.SetFloat("EffectVolume",Sound.EffectVolume);
            PlayerPrefs.Save();
            if(effect!=0)Sound.Sound(1);
            volumeUntil=Time.unscaledTime+2;
        }
        void DrawVolume(GUIStyle style)
        {
            if(Time.unscaledTime<volumeUntil||Flow==GameFlow.Title)
                GUI.Label(new Rect(0,4,320,18),$"Music {Sound.MusicVolume:P0}     SFX {Sound.EffectVolume:P0}",style);
        }
    }
}
