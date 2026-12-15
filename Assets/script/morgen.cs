using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class morgen : MonoBehaviour
{
    private NavMeshAgent nav;
    public GameObject x;
    // Start is called before the first frame update
    void Start()
    {
        nav = GetComponent<NavMeshAgent>();
    }

    // Update is called once per frame
    void Update()
    {
        nav.SetDestination(new Vector3(move.xpos, transform.position.y, move.zpos));
        if (move.zwd == 0)
        {
            nav.enabled = true;
        }
        else
        {
            nav.enabled = false;
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "hero")
        {
            Destroy(gameObject);
        }
    }
}
