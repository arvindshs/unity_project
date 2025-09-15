using UnityEngine;

public class PipeSpawner : MonoBehaviour
{
    public GameObject pipe;    // Assign this in the Unity Inspector
    public float heightOffset = 2f;  // Time between pipe spawns
    private float timer = 0f;
    void Start()
    {
        Spawnpipe();
    }
    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= heightOffset)
        {
            Spawnpipe();
            timer = 0f;  
        }
    }
    void Spawnpipe()
    {
        float lowestPoint = transform.position.y - heightOffset;
        float highestPoint = transform.position.y + heightOffset;

        Instantiate(pipe, new Vector3(transform.position.x, Random.Range(lowestPoint, highestPoint), 0), transform.rotation);


    }
}
