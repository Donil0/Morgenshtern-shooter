using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class coin : MonoBehaviour
{
    Text tx;
    public static int x;
    // Start is called before the first frame update
    void Start()
    {
        tx = GetComponent<Text>();
        x = PlayerPrefs.GetInt("lola") + score.x;
        PlayerPrefs.SetInt("lola", x);
    }

    // Update is called once per frame
    void Update()
    {
        tx.text = "coin: " + x;
    }
}
