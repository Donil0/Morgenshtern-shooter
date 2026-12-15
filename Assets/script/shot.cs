using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
public class shot : MonoBehaviour, IPointerUpHandler, IPointerDownHandler
{
    public int x;
    public float s;
    bool shit;
    public GameObject sot;
    public GameObject coin;
    public Camera cam;
    private void Start()
    {
        s = 0;
        x = 0;
    }
    public virtual void OnPointerDown(PointerEventData ped)
    {
        if (patroni.x > 0)
        {
            sot.SetActive(true);
        }
        shit = true;
        s = 1;
    }
    public virtual void OnPointerUp(PointerEventData ped)
    {
        sot.SetActive(false);
        shit = false;
        s = 0;
    }
    void FixedUpdate()
    {
        if (shit == true)
        {
            s += 0.08f;
        }
    }
    void Update()
    {
        if (patroni.x <= 0)
        {
            sot.SetActive(false);
        }
        if (patroni.x > 0)
        {
            if (s >= 1)
            {
                x += 1;
                RaycastHit hit;
                if (Physics.Raycast(cam.transform.position, cam.transform.forward, out hit, 25))
                {
                    if (hit.collider.tag == "morgen")
                    {
                        Debug.Log("я лью кристал");
                        hit.transform.GetChild(0).GetComponent<Transform>().localScale -= new Vector3(0.2f, 0, 0);
                        if (hit.transform.GetChild(0).GetComponent<Transform>().localScale.x < 0)
                        {
                            Instantiate(coin, hit.point, Quaternion.Euler(Random.Range(-360f, 360f), Random.Range(-360f, 360f), Random.Range(-360f, 360f)));
                            Destroy(hit.collider.gameObject);
                        }
                    }
                }
                patroni.x -= 1;
                s = 0;
            }
        }
    }
}