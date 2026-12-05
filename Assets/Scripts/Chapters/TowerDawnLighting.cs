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
            phase=Mathf.Clamp01(phase);
            // Night is useful for the flashlight; the established late dawn/day levels stay unchanged.
            light.intensity=phase<.5f?Mathf.Lerp(.09f,.34f,phase/.5f):
                phase<.72f?Mathf.Lerp(.34f,.804f,(phase-.5f)/.22f):Mathf.Lerp(.30f,1,phase);
            light.color=Tint(phase);
        }
        public static float HeightPhase(TowerClimbController climber,float first,float last)
        {
            if(climber==null||climber.DeckCount<2)return first;
            return Mathf.Lerp(first,last,Mathf.InverseLerp(climber.DeckY(0),climber.DeckY(climber.DeckCount-1),climber.transform.position.y));
        }
    }
}
