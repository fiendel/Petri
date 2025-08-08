using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Perceptron : MonoBehaviour
{
    // Start is called before the first frame update
    public float[] weights; // Weights for each input
    public float bias; // Bias term
    public float[] inputs = new float[] { 0.3f, 0.8f };

    // Start is called before the first frame update
    void Start()
    {
        // Initialize weights and bias (you can adjust these values)
        weights = new float[] { 0.5f, -0.2f };
        bias = 0.1f;

        // Example input values
        

        // Calculate and print the output
        
        
    }

    float CalculateOutput(float[] inputs)
    {
        if (inputs.Length != weights.Length)
        {
            Debug.LogError("Number of inputs does not match the number of weights.");
            return 0f;
        }

        float sum = bias;

        for (int i = 0; i < inputs.Length; i++)
        {
            sum += inputs[i] * weights[i];
        }

        // Simple step activation function (you can use other activation functions)
        return sum > 0 ? 1 : 0;
    }

    private void Update()
    {
        float output = CalculateOutput(inputs);
        Debug.Log("Perceptron Output: " + output);
    }
}