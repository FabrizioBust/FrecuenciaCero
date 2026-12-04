using UnityEngine;

namespace FrecuenciaCero
{
    // Short non-vocal UI pulses only. No recordings, speech synthesis or phoneme imitation.
    [DisallowMultipleComponent]
    public sealed class DialogueTextAudio : MonoBehaviour
    {
        private NarrativeDirector director;
        private AudioSource source;
        private AudioClip key,connection,disconnection;
        private string speaker;
        private int count;
        private float nextTick;
        private void Awake()
        {
            director=GetComponent<NarrativeDirector>();
            var obj=new GameObject("Texto — pulsos electrónicos",typeof(AudioSource));obj.transform.SetParent(transform,false);
            source=obj.GetComponent<AudioSource>();source.playOnAwake=false;source.loop=false;source.spatialBlend=0;
            key=Tone("Tecla de texto",.016f,1150,.09f);connection=Tone("Conexión de radio limpia",.06f,1550,.11f);disconnection=Tone("Desconexión de radio limpia",.085f,920,.10f);
        }
        private static AudioClip Tone(string name,float duration,float hz,float level)
        {
            const int rate=22050;var samples=new float[Mathf.CeilToInt(duration*rate)];
            for(int i=0;i<samples.Length;i++)samples[i]=Mathf.Sin(i/(float)rate*hz*2*Mathf.PI)*Mathf.Sin(Mathf.PI*i/(samples.Length-1))*level;
            var clip=AudioClip.Create(name,samples.Length,1,rate,false);clip.SetData(samples,0);return clip;
        }
        private void Update()
        {
            source.volume=MenuPreferences.EffectsVolume*.25f;
            if(director==null||GameplayPause.InputsBlocked)return;
            if(director.CurrentLine!=null)Feed(director.CurrentLine.speaker,director.VisibleText.Length);
            else if(speaker!=null){if(IsRadio(speaker))ElectronicCue(false);speaker=null;count=0;}
        }
        private static bool IsRadio(string name)=>name!=null&&(name.ToUpperInvariant().Contains("SUPERVISOR")||name.ToUpperInvariant().Contains("RADIO"));
        public void Feed(string name,int visibleCharacters)
        {
            if(GameplayPause.InputsBlocked)return;
            if(speaker!=name){speaker=name;count=0;if(IsRadio(name))ElectronicCue(true);}
            int added=visibleCharacters-count;count=visibleCharacters;
            if(added<=0||added>3||Time.unscaledTime<nextTick)return;
            source.pitch=IsRadio(name)?1.12f:.92f;source.PlayOneShot(key);nextTick=Time.unscaledTime+.045f;
        }
        public void ElectronicCue(bool connected){source.pitch=1;source.volume=MenuPreferences.EffectsVolume*.25f;source.PlayOneShot(connected?connection:disconnection);}
        public static bool IsSpeechClip(AudioClip clip)
        {if(clip==null)return false;string name=clip.name.ToLowerInvariant();return name.Contains("voz")||name.Contains("voice")||name.Contains("speech")||name.Contains("narrac");}
        public static bool IsSpokenCue(string cue)=>cue=="whisper_leo"||cue=="radio_warning"||cue=="stranger_station"||cue=="leo_technician"||cue=="stranger_unsaid"||cue=="heraldo_voice";
        private void OnDisable(){source?.Stop();speaker=null;count=0;}
        private void OnDestroy(){if(key!=null)Destroy(key);if(connection!=null)Destroy(connection);if(disconnection!=null)Destroy(disconnection);}
    }
}
