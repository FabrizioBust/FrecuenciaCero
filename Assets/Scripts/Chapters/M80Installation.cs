using System.Collections;
using UnityEngine;

namespace FrecuenciaCero
{
    public sealed class M80Installation : WorldInteraction
    {
        [SerializeField] private SurvivalPlayer leo;
        [SerializeField] private SpriteRenderer artwork;
        [SerializeField] private DialogueSequence inspect,installed;
        [SerializeField] private AudioClip exteriorSound;
        private bool busy,ownsControl,oldMovement,oldCinematic;
        private AudioSource exterior;
        private System.IDisposable hud;
        public override string Prompt=>"[E] Examinar e instalar módulo M-80";
        public override bool IsAvailable(InteractionProbe player)=>!busy&&!LateChapters.Progress.Herald.ModuleInstalled&&player.CanReach(InteractionPoint,1.05f,Vector2.down,1.05f);
        private void Start()
        {
            var obj=new GameObject("Ruido al otro lado de la caseta",typeof(AudioSource));obj.transform.SetParent(transform,false);obj.transform.localPosition=new Vector3(-2,1,0);
            exterior=obj.GetComponent<AudioSource>();exterior.playOnAwake=false;exterior.loop=false;exterior.spatialBlend=.35f;exterior.maxDistance=12;
            artwork.enabled=!LateChapters.Progress.Herald.ModuleInstalled;
        }
        public override void Interact(NarrativeDirector director)
        {
            if(busy||LateChapters.Progress.Herald.ModuleInstalled||director==null||director.IsOpen||!leo.CanAct||leo.Aiming)return;
            busy=true;StartCoroutine(Install(director));
        }
        private IEnumerator Install(NarrativeDirector director)
        {
            yield return LateChapterTravel.Speak(director,inspect);
            var movement=leo.GetComponent<LeoMovement>();oldMovement=movement.enabled;oldCinematic=leo.Cinematic;ownsControl=true;
            leo.Cinematic=true;movement.enabled=false;leo.GetComponent<Rigidbody2D>().linearVelocity=Vector2.zero;hud=HudVisibility.HideForCinematic();
            SurvivalPlayer.Notify("Instalando el M-80 en el Walkman...");
            exterior.volume=MenuPreferences.EffectsVolume*.13f;if(exteriorSound!=null)exterior.PlayOneShot(exteriorSound);
            yield return new WaitForSeconds(2.4f);
            LateChapters.Progress.Herald.InstallModule();artwork.enabled=false;LateChapters.Progress.Preparation.RefreshObjective();Release();
            yield return LateChapterTravel.Speak(director,installed);busy=false;
        }
        private void Update(){if(exterior!=null)exterior.volume=MenuPreferences.EffectsVolume*.13f;}
        private void Release()
        {
            if(!ownsControl)return;ownsControl=false;hud?.Dispose();hud=null;
            if(leo!=null){leo.Cinematic=oldCinematic;leo.GetComponent<LeoMovement>().enabled=oldMovement;leo.GetComponent<LeoMovement>().IsBlocked=false;}
        }
        private void OnDisable(){Release();busy=false;exterior?.Stop();}
    }
}
