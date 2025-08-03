using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GridFollower : MonoBehaviour
{
    [SerializeField] private Transform followTarget;

    // Update is called once per frame
    void Update()
    {
        transform.position = new Vector3(followTarget.position.x, 0, followTarget.position.z);
    }
}
