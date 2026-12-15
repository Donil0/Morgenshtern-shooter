using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class hp : MonoBehaviour
{
    public static int x;
    Image im;
    // Start is called before the first frame update
    void Start()
    {
        x = 5;
        im = GetComponent<Image>();
    }
    // Update is called once per frame
    void Update()
    {
        im.fillAmount = x * 0.2f;
    }
}
