using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

public class back : MonoBehaviour, IPointerUpHandler, IPointerDownHandler
{
    public GameObject c;
    public GameObject cm;
    public virtual void OnPointerDown(PointerEventData ped)
    {
        
    }
    public virtual void OnPointerUp(PointerEventData ped)
    {
        c.SetActive(true);
        cm.SetActive(false);
    }
}
