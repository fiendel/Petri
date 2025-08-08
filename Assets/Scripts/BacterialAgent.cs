using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

public class BacteriaAgent : MonoBehaviour
{
    [Header("Neural Network Structure")]
    public int[] layerSizes = new int[] { 2, 4, 4, 2 };  // Scalable architecture

    [Header("DNA Conf")]
    public List<float> WeightsGenome = new List<float>();
    public List<float> BiasesGenome = new List<float>();


    [Header("Target")]
    public GameObject[] foodTargets;
    public Transform target;
    public Vector2[] foodDistances;

    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    public float turnSpeed = 200f;

    private List<float[]> layers;           // Neuron activations
    private List<float[,]> weights;         // Weight matrices between layers
    private List<float[]> biases;           // Bias arrays per layer

    private Rigidbody2D rb;

    public float lifeTime = 60000f; //in ms
    public float currLived;

    public float maxStarvationTime = 15000f; //in ms
    public int foodConsumed = 0;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        InitializeNetwork();
    }

    void FixedUpdate()
    {
        target = foodFinder(foodTargets).transform;
    
        float[] inputs = GetInputs();
        float[] outputs = FeedForward(inputs);
        ApplyMovement(outputs);
        currLived = AgeManager(lifeTime, currLived);
        DigestiveSystem();

    }

    void InitializeDNA()
    {
       
    }

    // Initialize network structure based on layerSizes
    void InitializeNetwork()
    {
        layers = new List<float[]>();
        weights = new List<float[,]>();
        biases = new List<float[]>();

        for (int i = 0; i < layerSizes.Length; i++)
        {
            layers.Add(new float[layerSizes[i]]);

            if (i > 0)
            {
                // Initialize weights and biases between previous and current layer
                float[,] layerWeights = new float[layerSizes[i], layerSizes[i - 1]];
                float[] layerBiases = new float[layerSizes[i]];

                for (int j = 0; j < layerSizes[i]; j++)
                {
                    layerBiases[j] = Random.Range(-1f, 1f);
                    for (int k = 0; k < layerSizes[i - 1]; k++)
                    {
                        layerWeights[j, k] = Random.Range(-1f, 1f);
                    }
                }

                weights.Add(layerWeights);
                biases.Add(layerBiases);
            }
        }
    }

    GameObject foodFinder(GameObject[] foodTarget)
    {

        foodTarget = GameObject.FindGameObjectsWithTag("food");
        foodDistances = new Vector2[foodTarget.Length];
        GameObject closestFood = foodTarget[0];

        foreach (GameObject t in foodTarget)
        {
            int i = 0;
            foodDistances[i] = t.transform.position - this.transform.position;
            if (i > 0 )
            {
                if (foodDistances[i].magnitude < foodDistances[i-1].magnitude)
                {
                    closestFood = t;
                }
            }
            i++;
        }

        

        return closestFood;
    }

    float[] GetInputs()
    {
        Vector2 toTarget = target.position - transform.position;
        float distance = toTarget.magnitude / 10f;
        float angle = Vector2.SignedAngle(transform.up, toTarget) / 180f;

        return new float[] { angle, distance };
    }

    float[] FeedForward(float[] input)
    {
        // Set input layer
        layers[0] = input;

        // For each layer after the input
        for (int i = 1; i < layers.Count; i++)
        {
            float[] prevLayer = layers[i - 1];
            float[] currLayer = layers[i];
            float[,] currWeights = weights[i - 1];
            float[] currBiases = biases[i - 1];

            for (int j = 0; j < currLayer.Length; j++)
            {
                float sum = 0f;
                for (int k = 0; k < prevLayer.Length; k++)
                {
                    sum += currWeights[j, k] * prevLayer[k];
                }
                sum += currBiases[j];

                // Activation functions
                if (i == layers.Count - 1) // Output layer
                {
                    currLayer[j] = (j == 0) ? Mathf.Clamp01(sum) : Mathf.Clamp(sum, -1f, 1f);
                }
                else
                {
                    currLayer[j] = Mathf.Tan(sum); // Hidden layers
                }
            }
        }

        return layers[layers.Count - 1]; // Output layer
    }

    void ApplyMovement(float[] outputs)
    {
        float moveAmount = outputs[0] * moveSpeed * Time.fixedDeltaTime;
        float turnAmount = outputs[1] * turnSpeed * Time.fixedDeltaTime;

        rb.MoveRotation(rb.rotation + turnAmount);
        rb.MovePosition(rb.position + (Vector2)(transform.up * moveAmount));
    }



    float AgeManager(float lifeTime, float currLived)
    {
        if (lifeTime < currLived) 
        { 
            Destroy(this.gameObject);
        }

        return currLived += Time.deltaTime * 1000;

    }

    void DigestiveSystem()
    {
        
        Vector2 toTarget = target.position - transform.position;
        float distance = toTarget.magnitude / 10f;
        
        if (maxStarvationTime < currLived)
        {
            Destroy(this.gameObject);
            

        }

        maxStarvationTime -= Time.deltaTime * 1000;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.gameObject.tag == "food")
        {
            foodConsumed += 1;
            maxStarvationTime += 30000;
            Destroy(collision.collider.gameObject);
        }
    }



    void OnDrawGizmos()
    {
        if (layers == null || weights == null)
            return;

        Vector3 startPos = transform.position + Vector3.up * 2f; // above bacteria
        float layerSpacing = 1.5f;    // horizontal space between layers
        float neuronSpacing = 0.5f;   // vertical space between neurons
        float neuronRadius = 0.15f;   // neuron sphere size

        for (int i = 0; i < layers.Count; i++)
        {
            float layerX = startPos.x + i * layerSpacing;
            float layerHeight = (layers[i].Length - 1) * neuronSpacing;

            for (int j = 0; j < layers[i].Length; j++)
            {
                float neuronY = startPos.y - layerHeight / 2 + j * neuronSpacing;
                Vector3 neuronPos = new Vector3(layerX, neuronY, 0);

                // Activation normalized to 0..1
                float activationNorm = (layers[i][j] + 1f) / 2f;
                Gizmos.color = Color.Lerp(Color.black, Color.cyan, activationNorm);
                Gizmos.DrawSphere(neuronPos, neuronRadius);

                if (i > 0)
                {
                    for (int k = 0; k < layers[i - 1].Length; k++)
                    {
                        float prevLayerHeight = (layers[i - 1].Length - 1) * neuronSpacing;
                        float prevNeuronY = startPos.y - prevLayerHeight / 2 + k * neuronSpacing;
                        Vector3 prevNeuronPos = new Vector3(layerX - layerSpacing, prevNeuronY, 0);

                        float weightVal = weights[i - 1][j, k];
                        float alpha = Mathf.InverseLerp(-1f, 1f, weightVal);

                        Color weightColor = Color.Lerp(Color.red, Color.green, alpha);
                        weightColor.a = Mathf.Abs(weightVal);

                        Gizmos.color = weightColor;
                        Gizmos.DrawLine(prevNeuronPos, neuronPos);
                    }
                }
            }
        }
    }

}

