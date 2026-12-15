using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

public class butmenu : MonoBehaviour, IPointerUpHandler, IPointerDownHandler
{
    public int x;
    public GameObject c;
    public GameObject cm;
    public virtual void OnPointerDown(PointerEventData ped)
    {

    }
    public virtual void OnPointerUp(PointerEventData ped)
    {
        if (x == 1)
        {
            SceneManager.LoadScene("Game");
        }
        if (x == 2)
        {
            cm.SetActive(true);
            c.SetActive(false);
        }
        if (x == 3)
        {
            Application.Quit();
        }
    }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
