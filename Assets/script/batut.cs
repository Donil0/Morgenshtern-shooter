using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class batut : MonoBehaviour
{
    public GameObject x;
    float s;
    // Start is called before the first frame update
    void Start()
    {
        s = 2f;
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(0, s * Time.deltaTime, 0);
        if (transform.position.y > -12.12f)
        {
            s = -2f;
        }
        if (transform.position.y < -12.43f)
        {
            s = 2f;
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "hero")
        {
            x.GetComponent<Rigidbody>().AddForce(new Vector3(Random.Range(-1f, 1f), 2, Random.Range(-1f, 1f)) * 12f, ForceMode.Impulse);
        }
    }
}
