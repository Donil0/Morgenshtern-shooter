using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class patroni : MonoBehaviour
{
    public static int x;
    public GameObject gun;
    Image im;
    // Start is called before the first frame update
    void Start()
    {
        x = 20;
        im = GetComponent<Image>();
    }
    // Update is called once per frame
    void Update()
    {
        im.fillAmount = x * 0.05f;
       
    }
}
