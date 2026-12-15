using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class move : MonoBehaviour
{
    public GameObject time;
    public GameObject patr;
    public GameObject zwdr;
    public AudioSource zawardo;
    public AudioSource patro;
    public AudioSource coin;
    public AudioSource morgen;
    public static int zwd;
    public Transform zaw;
    public Transform zaw1;
    public static float speed;
    public float y;
    public float x;
    public static float xpos;
    public static float zpos;
    public Transform cam;
    public Camera camra;
    // Start is called before the first frame update
    void Start()
    {
        y = 1;
        zwd = 0;
    }

    // Update is called once per frame
    void Update()
    {
        if (hp.x < 0)
        {
            cam.eulerAngles = new Vector3(cam.eulerAngles.x, cam.eulerAngles.y, 90);
        }
        if (zwd == 1)
        {
            zaw.localScale += new Vector3(1, 1, 0);
            zaw1.localScale += new Vector3(0.6f, 0.6f, 0);
            camra.fieldOfView += 2f;
        }
        if (zwd == 2)
        {
            zaw.localScale -= new Vector3(1, 1, 0);
            zaw1.localScale -= new Vector3(0.6f, 0.6f, 0);
            camra.fieldOfView -= 2f;
        }
        if (camra.fieldOfView <= 60)
        {
            camra.fieldOfView = 60f;
        }
        if (zaw.localScale.x <= 0)
        {
            zaw.localScale = new Vector3(0, 0, 0);
        }
        if (zaw1.localScale.x <= 0)
        {
            zaw1.localScale = new Vector3(0, 0, 0);
        }
        zpos = transform.position.z;
        xpos = transform.position.x;
        x = 0;
        if (joj.x != 0 || joj.y != 0)
        {
            x = 1;
        }
        if (x == 1)
        {
            cam.localPosition += new Vector3(0, y / (speed / 30) * Time.fixedDeltaTime, 0);
            if (cam.localPosition.y >= 0.1f)
            {
                y = -0.7f;
            }
            if (cam.localPosition.y <= -0.1f)
            {
                y = 0.7f;
            }
        }
    }
    void FixedUpdate()
    {
        transform.Translate(joj.x / speed * Time.fixedDeltaTime, 0, joj.y / speed * Time.fixedDeltaTime);
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "time")
        {
            Invoke("sapwntime", 30);
            if (zwd == 0)
            {
                zawardo.Play();
                Invoke("pp", 2);
            }
        }
        if (collision.gameObject.tag == "patr")
        {
            patroni.x = 20;
            patro.Play();
            Invoke("spawnpatroni", 10);
        }
        if (collision.gameObject.tag == "coin")
        {
            score.x += 1;
            coin.Play();
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "morgen")
        {
            hp.x -= 1;
            morgen.Play();
        }
    }
    void pp()
    {
        zwd = 1;
        Invoke("ppp", 1);
    }
    void ppp()
    {
        zwd = 2;
        zwdr.SetActive(true);
        zvd.x = 0;
    }
    void sapwntime()
    {
        Instantiate(time, new Vector3(Random.Range(-42.59f, 18.56f), 17.67f, Random.Range(-45.08f, 16.12f)), Quaternion.Euler(Random.Range(-360f, 360f), Random.Range(-360f, 360f), Random.Range(-360f, 360f)));
    }
    void spawnpatroni()
    {
        Instantiate(patr, new Vector3(Random.Range(-42.59f, 18.56f), 17.67f, Random.Range(-45.08f, 16.12f)), Quaternion.Euler(Random.Range(-360f, 360f), Random.Range(-360f, 360f), Random.Range(-360f, 360f)));
    }
}
