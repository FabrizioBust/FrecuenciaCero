using UnityEngine;
using UnityEngine.EventSystems;

namespace FrecuenciaCero
{
    public sealed class WireDragHandle : MonoBehaviour,IBeginDragHandler,IDragHandler,IEndDragHandler
    {
        public FinalRepairPanel Panel { get; set; }
        public int Index { get; set; }
        public void OnBeginDrag(PointerEventData eventData){Panel.BeginWireDrag(Index);OnDrag(eventData);}
        public void OnDrag(PointerEventData eventData)
        {if(RectTransformUtility.ScreenPointToLocalPointInRectangle(Panel.WorkArea,eventData.position,eventData.pressEventCamera,out var point))Panel.DragWire(Index,point);}
        public void OnEndDrag(PointerEventData eventData){Panel.EndWireDrag(Index,eventData.position,eventData.pressEventCamera);}
    }
}
