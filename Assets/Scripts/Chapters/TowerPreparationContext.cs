using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace FrecuenciaCero
{
    [DefaultExecutionOrder(250)]
    public sealed class TowerPreparationContext : MonoBehaviour
    {
        public enum Site {Approach,Summit,Cabin}
        [SerializeField] private Site site;
        [SerializeField] private Light2D ambient;
        [SerializeField] private Light2D[] windows=new Light2D[0];
        [SerializeField] private SpriteRenderer[] skyline=new SpriteRenderer[0];
        [SerializeField] private NarrativeDirector director;
        [SerializeField] private DialogueSequence introduction;
        private float dawn;
        private AudioSource cabinAmbience;
        private IEnumerator Start()
        {
            if(site==Site.Cabin)
            {
                var clip=Resources.Load<AudioClip>("Audio/CabanaTorre");
                if(clip!=null)
                {
                    cabinAmbience=gameObject.AddComponent<AudioSource>();
                    cabinAmbience.clip=clip;cabinAmbience.loop=true;cabinAmbience.playOnAwake=false;cabinAmbience.spatialBlend=0;
                    cabinAmbience.volume=MenuPreferences.EffectsVolume*.25f;cabinAmbience.Play();
                }
            }
            var progress=LateChapters.Progress.Preparation;
            if(site==Site.Summit)progress.VisitSummit();else if(site==Site.Cabin)progress.VisitCabin();else progress.RefreshObjective();
            dawn=progress.DawnPhase;
            while(RetenTravel.IsLoading)yield return null;
            string key="n4_preparation_intro_"+site;
            if(introduction!=null&&!FunicularState.Seen(key))
            {yield return new WaitForSeconds(.8f);FunicularState.MarkSeen(key);yield return LateChapterTravel.Speak(director,introduction);}
        }
        private void Update()
        {
            if(GameplayPause.IsPaused){if(cabinAmbience!=null&&cabinAmbience.isPlaying)cabinAmbience.Pause();return;}
            if(cabinAmbience!=null)
            {
                cabinAmbience.volume=MenuPreferences.EffectsVolume*.25f;
                if(!cabinAmbience.isPlaying)cabinAmbience.Play();
            }
            dawn=Mathf.MoveTowards(dawn,LateChapters.Progress.Preparation.DawnPhase,Time.deltaTime*.025f);
            float early=Mathf.Clamp01(dawn/.5f);
            TowerDawnLighting.Apply(ambient,dawn);
            foreach(var light in windows)if(light!=null){light.intensity=Mathf.Lerp(.08f,.42f,early);light.color=Color.Lerp(new Color(.43f,.59f,.84f),new Color(.95f,.79f,.67f),early);}
            foreach(var art in skyline)if(art!=null)art.color=Color.Lerp(new Color(.76f,.83f,1),new Color(1,.94f,.9f),early);
        }
    }
}
