using UnityEngine;
using UnityEngine.EventSystems;

// Efek tombol kertas taktil: saat ditekan, kartu tombol "turun" sedikit ke kanan bawah
// dan bayangan kertasnya mengecil (bukan glow). Zero GC allocation.
public class PaperButtonPress : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    public RectTransform faceRect;
    public RectTransform shadowRect;
    public Vector2 restShadowOffset = new Vector2(5f, -7f);
    public Vector2 pressedFaceShift = new Vector2(3f, -4f);

    public void OnPointerDown(PointerEventData eventData) => SetPressed(true);
    public void OnPointerUp(PointerEventData eventData) => SetPressed(false);
    public void OnPointerExit(PointerEventData eventData) => SetPressed(false);

    void OnDisable() => SetPressed(false);

    void SetPressed(bool pressed)
    {
        if (faceRect != null)
        {
            Vector2 shift = pressed ? pressedFaceShift : Vector2.zero;
            faceRect.offsetMin = shift;
            faceRect.offsetMax = shift;
        }
        if (shadowRect != null)
        {
            Vector2 sh = pressed ? restShadowOffset * 0.35f : restShadowOffset;
            shadowRect.offsetMin = sh;
            shadowRect.offsetMax = sh;
        }
    }
}
