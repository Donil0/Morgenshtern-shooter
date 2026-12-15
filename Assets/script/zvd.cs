using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class zvd : MonoBehaviour
{
    public static float x;
    public AudioSource z;
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void FixedUpdate()
    {
        x += 0.02f;
        if (x >= 5) { ppp(); }
    }
    void ppp()
    {
        move.zwd = 0;
        z.Play();
        gameObject.SetActive(false);
    }
}
