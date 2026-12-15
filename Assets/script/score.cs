using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class score : MonoBehaviour
{
    Text tx;
    public static int x;
    public AudioSource m;
    // Start is called before the first frame update
    void Start()
    {
        tx = GetComponent<Text>();
        x = 0;
    }

    // Update is called once per frame
    void Update()
    {
        tx.text = "coin: " + x;
        if (move.zwd == 0)
        {
            m.volume = 1;
        }
        else { m.volume = 0; }
    }
}
