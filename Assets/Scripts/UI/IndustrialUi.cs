using UnityEngine;
using UnityEngine.UI;

namespace FrecuenciaCero
{
    public static class IndustrialUi
    {
        public static RectTransform Box(Transform parent,string name,Vector2 position,Vector2 size,Color color)
        {
            var obj=new GameObject(name,typeof(RectTransform),typeof(Image));obj.transform.SetParent(parent,false);
            var rect=obj.GetComponent<RectTransform>();rect.anchorMin=rect.anchorMax=rect.pivot=new Vector2(.5f,.5f);rect.anchoredPosition=position;rect.sizeDelta=size;
            obj.GetComponent<Image>().color=color;return rect;
        }
        public static Text Label(Transform parent,string value,int fontSize,Vector2 position,Vector2 size)
        {
            var obj=new GameObject(value,typeof(RectTransform),typeof(Text));obj.transform.SetParent(parent,false);var rect=obj.GetComponent<RectTransform>();rect.sizeDelta=size;rect.anchoredPosition=position;
            var text=obj.GetComponent<Text>();text.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");text.fontSize=fontSize;text.text=value;text.alignment=TextAnchor.MiddleCenter;text.color=new Color(.88f,.9f,.84f);text.raycastTarget=false;return text;
        }
        public static Button Button(Transform parent,string label,Vector2 position,Vector2 size,UnityEngine.Events.UnityAction action)
        {
            var rect=Box(parent,label,position,size,new Color(.16f,.23f,.22f));var button=rect.gameObject.AddComponent<Button>();Label(rect,label,22,Vector2.zero,size-Vector2.one*8);button.onClick.AddListener(action);return button;
        }
        public static Canvas Canvas(GameObject obj,int sortingOrder)
        {
            var canvas=obj.AddComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;canvas.sortingOrder=sortingOrder;
            var scaler=obj.AddComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1920,1080);scaler.matchWidthOrHeight=.5f;obj.AddComponent<GraphicRaycaster>();return canvas;
        }
    }
}
