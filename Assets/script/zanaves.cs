using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class zanaves : MonoBehaviour
{
    Image im;
    public GameObject gun;
    public GameObject joj;
    public GameObject but;
    public GameObject cam;
    public AudioSource m;
    // Start is called before the first frame update
    void Start()
    {
        im = GetComponent<Image>();
    }

    // Update is called once per frame
    void Update()
    {
        if (hp.x < 0)
        {
            m.volume = 0;
            gun.SetActive(false);
            joj.SetActive(false);
            but.SetActive(false);
            cam.SetActive(false);
            im.color += new Color(0, 0, 0, 0.5f * Time.deltaTime);
        }
        if (im.color.a >= 1)
        {
            SceneManager.LoadScene("Menu");
        }
    }
}
