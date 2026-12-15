using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
public class CameraApk : MonoBehaviour, IDragHandler, IPointerUpHandler, IPointerDownHandler
{
    public float x;
    public float xe;
    public float y;
    public float ye;
    public Vector2 insane;
    public Transform cam;
    public Transform cam1;
    public Transform gg;
    private void Start()
    {

    }
    public virtual void OnPointerDown(PointerEventData ped)
    {
        insane = ped.position;
        xe = cam.eulerAngles.y;
        ye = cam1.eulerAngles.x;
        if (ye > 90)
        {
            ye = ye - 360;
        }
    }
    public virtual void OnPointerUp(PointerEventData ped)
    {

    }
    public virtual void OnDrag(PointerEventData ped)
    {
        x = ped.position.x - insane.x;
        y = ped.position.y - insane.y;
        ye = Mathf.Clamp(ye, -90, 90);

        cam.eulerAngles = new Vector3(0, xe + x / 3, 0);
        cam1.localEulerAngles = new Vector3(Mathf.Clamp(ye - y / 3, -90, 90), 0, 0);
    }
    private void FixedUpdate()
    {
        cam.position = new Vector3(gg.position.x, gg.position.y + 1, gg.position.z);
        gg.eulerAngles = new Vector3(0, cam.eulerAngles.y, 0);
    }
}