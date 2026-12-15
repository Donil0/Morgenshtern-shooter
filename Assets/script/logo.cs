using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class logo : MonoBehaviour
{
    public GameObject x;
    public Transform xe;
    public AudioSource a;
    float aa;
    // Start is called before the first frame update
    void Start()
    {
        Invoke("ppp", 2.5f);
        aa = 6;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        xe.Translate(0.5f, 0, 0);
        a.volume = aa;
        aa -= 0.02f;
        if (a.volume <= 0)
        {
            SceneManager.LoadScene("Menu");
        }
    }
    void ppp()
    {
        xe.position = new Vector3(100, 100, 100);
        x.SetActive(true);
    }
}
