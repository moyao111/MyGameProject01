using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Pathfinding;
public class EnemyGFX : MonoBehaviour
{
    private AIPath aiPath;
    private void Start()
    {
        aiPath = GameObject.Find("A*Enemies").GetComponent<AIPath>();
    }

    // Update is called once per frame
    void Update()
    {
        if (aiPath.desiredVelocity.x>=0.01f)
        {
            transform.localScale = new Vector3(-1f, 1f, 1f);
        }
        else if (aiPath.desiredVelocity.x<=-0.01f)
        {
            transform.localScale = new Vector3(1f, 1f, 1f);
        }
    }
}
