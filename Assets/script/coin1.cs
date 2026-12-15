using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class coin1 : MonoBehaviour
{
    Text tx;
    // Start is called before the first frame update
    void Start()
    {
        tx = GetComponent<Text>();
    }

    // Update is called once per frame
    void Update()
    {
        tx.text = "coin: " + coin.x;
    }
}
