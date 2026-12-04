using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace FrecuenciaCero
{
    [DefaultExecutionOrder(600)]
    public sealed class FinalTowerStage : MonoBehaviour
    {
        [SerializeField] private SurvivalPlayer leo;
        [SerializeField] private bool deepArena;
        [SerializeField] private Material enemyMaterial;
        [SerializeField] private AudioSource combatMusic;
        private TowerFinalBoss deep;
        private bool celebrating;
        private Light2D daylight;
        private TowerClimbController climber;
        private IEnumerator Start()
        {
            while(RetenTravel.IsLoading)yield return null;
            climber=leo.GetComponent<TowerClimbController>();
            foreach(var light in FindObjectsByType<Light2D>())if(light.lightType==Light2D.LightType.Global){daylight=light;break;}
            TowerDawnLighting.Advance(daylight,deepArena?.76f:.85f);
            if(deepArena)
            {
                // Only this scene owns Deep. No Herald controller, sentinel or persistent enemy is created.
                var obj=new GameObject("Deep",typeof(SpriteRenderer),typeof(TowerFinalBoss));deep=obj.GetComponent<TowerFinalBoss>();
                deep.Configure(leo,leo.GetComponent<TowerClimbController>(),enemyMaterial);
                RetenMission.Session.Objectives.Set("n4_deep",LateChapters.Progress.Finale.DeepDefeated?"Alcanza el origen de la señal":"Supera a Deep y libera el acceso superior");
            }
            else RetenMission.Session.Objectives.Set("n4_final_ascent","Alcanza el origen de la señal");
        }
        private void Update()
        {
            if(daylight!=null&&!GameplayPause.IsPaused)TowerDawnLighting.Advance(daylight,TowerDawnLighting.HeightPhase(climber,deepArena?.76f:.85f,deepArena?.82f:.91f));
            if(deepArena&&deep!=null&&deep.Defeated&&!celebrating&&!LateChapters.Progress.Finale.FinalRouteOpen)
            {celebrating=true;StartCoroutine(AfterDeep());}
        }
        private IEnumerator AfterDeep()
        {
            float initial=combatMusic!=null?combatMusic.volume:0;
            for(float t=0;t<2;t+=Time.deltaTime){if(combatMusic!=null)combatMusic.volume=initial*(1-t/2);yield return null;}
            if(combatMusic!=null)combatMusic.Stop();yield return new WaitForSeconds(2.2f);
            LateChapters.Progress.Finale.OpenFinalRoute();RetenMission.Session.Objectives.Set("n4_final_ascent","Alcanza el origen de la señal");
            SurvivalPlayer.Notify("El acceso superior está libre.");
        }
    }
}
