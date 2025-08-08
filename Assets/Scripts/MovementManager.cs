using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovementManager : MonoBehaviour
{
    public Perceptron perceptron;
    // Start is called before the first frame update
    void Start()
    {
        perceptron = GetComponent<Perceptron>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
