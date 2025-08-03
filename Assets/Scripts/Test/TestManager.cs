using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestManager : MonoBehaviour
{
    [SerializeField] private GameObject makerCube;
    // Start is called before the first frame update
    void Start()
    {
        Instantiate(makerCube);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
