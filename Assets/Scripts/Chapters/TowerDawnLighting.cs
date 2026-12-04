using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace FrecuenciaCero
{
    // One chronological light scale for the existing chapter IV controllers.
    // DawnPhase belongs to the mission, so revisiting a landing never rewinds time.
    public static class TowerDawnLighting
    {
        public static Color Tint(float phase)
        {
            if(phase<.60f)return Color.Lerp(new Color(.60f,.70f,.86f),new Color(.75f,.80f,.98f),phase/.60f);
            if(phase<.72f)return Color.Lerp(new Color(.75f,.80f,.98f),new Color(.98f,.84f,.93f),(phase-.60f)/.12f);
            if(phase<.84f)return Color.Lerp(new Color(.98f,.84f,.93f),new Color(1,.93f,.82f),(phase-.72f)/.12f);
            return Color.Lerp(new Color(1,.93f,.82f),new Color(1,.97f,.91f),(phase-.84f)/.16f);
        }
        public static void Advance(Light2D light,float phase)
        {
            LateChapters.Progress.Preparation.AdvanceDawn(phase);
            Apply(light,LateChapters.Progress.Preparation.DawnPhase);
        }
        public static void Apply(Light2D light,float phase)
        {
            if(light==null)return;
            light.intensity=Mathf.Lerp(.30f,1,Mathf.Clamp01(phase));light.color=Tint(Mathf.Clamp01(phase));
        }
        public static float HeightPhase(TowerClimbController climber,float first,float last)
        {
            if(climber==null||climber.DeckCount<2)return first;
            return Mathf.Lerp(first,last,Mathf.InverseLerp(climber.DeckY(0),climber.DeckY(climber.DeckCount-1),climber.transform.position.y));
        }
    }
}
