using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
public class shift : MonoBehaviour, IPointerUpHandler, IPointerDownHandler
{

    private void Start()
    {
        move.speed = 30;
    }
    public virtual void OnPointerDown(PointerEventData ped)
    {
        move.speed = 20;
    }
    public virtual void OnPointerUp(PointerEventData ped)
    {
        move.speed = 30;
    }
    void FixedUpdate()
    {

    }
}