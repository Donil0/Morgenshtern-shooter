using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class portalmenu : MonoBehaviour
{
    public int x;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (x == 1)
        {
            transform.Rotate(0, 1, 0);
        }
        if (x == 2)
        {
            transform.Rotate(0, 0, -1);
        }
    }
}
