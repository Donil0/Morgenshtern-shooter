using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
public class joj : MonoBehaviour, IDragHandler, IPointerUpHandler, IPointerDownHandler
{
    //bg(250), gg(70)
    private Image bg;
    private Image gg;
    public static float x;
    public static float y;
    Vector2 posit;
    public static float z;
    private void Start()
    {
        bg = GetComponent<Image>();
        gg = transform.GetChild(0).GetComponent<Image>();
    }
    public virtual void OnPointerDown(PointerEventData ped)
    {
        OnDrag(ped);
    }
    public virtual void OnPointerUp(PointerEventData ped)
    {
        gg.rectTransform.anchoredPosition = new Vector2(0, 0);
    }
    public virtual void OnDrag(PointerEventData ped)
    {
        gg.rectTransform.position = ped.position;
    }
    private void Update()
    {
        Vector3 pos = gg.rectTransform.anchoredPosition3D;
        gg.rectTransform.anchoredPosition3D = Vector3.ClampMagnitude(pos, 90);
        posit = gg.rectTransform.anchoredPosition;
        if (posit.x != 0)
        {
            x = gg.rectTransform.anchoredPosition.x;
        }
        if (posit.y != 0)
        {
            y = gg.rectTransform.anchoredPosition.y;
        }
        if (posit.x == 0 && posit.y == 0)
        {
            x = 0;
            y = 0;
        }
        z = Vector2.Angle(gg.rectTransform.anchoredPosition, new Vector2(1, 0));
        if (posit.y < 0)
        {
            z = -z;
        }
    }
}
