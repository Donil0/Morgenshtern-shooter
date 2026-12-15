using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class portal : MonoBehaviour
{
    public GameObject morgen;
    public Transform hero;
    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(lol());
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(0, 0, -1);
        transform.eulerAngles = new Vector3(0, hero.eulerAngles.y, transform.eulerAngles.z);
    }
    IEnumerator lol()
    {
        while (true)
        {
            Instantiate(morgen, transform.position, Quaternion.identity);
            yield return new WaitForSeconds(Random.Range(20f, 50f));
        }
    }
}
