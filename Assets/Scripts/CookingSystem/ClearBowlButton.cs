using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>ปุ่ม/ถังขยะ สำหรับเทของในชามทิ้งหรือทิ้งของในมือ (ผูกกับ Collider2D หรือ UI ก็ได้)</summary>
public class ClearBowlButton : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private Bowl bowl;
    [SerializeField] private PlayerHand hand;

    public void OnPointerClick(PointerEventData eventData) => Clear();

    public void Clear()
    {
        if (Time.timeScale <= 0f) return;
        hand.ClearHeld();
        bowl.Clear();
    }
}
