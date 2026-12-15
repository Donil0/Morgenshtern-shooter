using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class gorod : MonoBehaviour, IPointerUpHandler, IPointerDownHandler
{
    Text tx1;
    Text tx0;
    int cena;
    int x;
    public GameObject negg;
    public GameObject gg;
    // Start is called before the first frame update
    void Start()
    {
        tx1 = transform.GetChild(1).GetComponent<Text>();
        tx0 = transform.GetChild(0).GetComponent<Text>();
        x = 0;
        x = PlayerPrefs.GetInt("lol", x);
    }
    public virtual void OnPointerDown(PointerEventData ped)
    {
       
    }
    public virtual void OnPointerUp(PointerEventData ped)
    {
        if (coin.x >= cena)
        {
            x += 1;
            coin.x -= cena;
            PlayerPrefs.SetInt("lola", coin.x);
            PlayerPrefs.SetInt("lol", x);
        }
    }
    // Update is called once per frame
    void Update()
    {
        if (x == 0)
        {
            tx0.text = "Самара";
            tx1.text = ""+cena;
            cena = 50;
        }
        if (x == 1)
        {
            tx0.text = "Урюпинск";
            tx1.text = "" + cena;
            cena = 50;
        }
        if (x == 2)
        {
            tx0.text = "Пермь";
            tx1.text = "" + cena;
            cena = 60;
        }
        if (x == 3)
        {
            tx0.text = "Тольятти";
            tx1.text = "" + cena;
            cena = 60;
        }
        if (x == 4)
        {
            tx0.text = "Петрозаводск";
            tx1.text = "" + cena;
            cena = 70;
        }
        if (x == 5)
        {
            tx0.text = "Уфа";
            tx1.text = "" + cena;
            cena = 70;
        }
        if (x == 6)
        {
            tx0.text = "Омск";
            tx1.text = "" + cena;
            cena = 80;
        }
        if (x == 7)
        {
            tx0.text = "Оренбург";
            tx1.text = "" + cena;
            cena = 80;
        }
        if (x == 8)
        {
            tx0.text = "Пенза";
            tx1.text = "" + cena;
            cena = 90;
        }
        if (x == 9)
        {
            tx0.text = "Сыктывкар";
            tx1.text = "" + cena;
            cena = 100;
        }
        if (x == 10)
        {
            gg.SetActive(true);
            negg.SetActive(false);
        }
    }
}
