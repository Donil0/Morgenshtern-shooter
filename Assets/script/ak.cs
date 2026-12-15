using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ak : MonoBehaviour
{
    Animator an;
    // Start is called before the first frame update
    void Start()
    {
        an = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if (patroni.x > 0)
        {
            an.SetBool("lola", true);
        }
        else
        {
            an.SetBool("lola", false);
        }
    }
}
