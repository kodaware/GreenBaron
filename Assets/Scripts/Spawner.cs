using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject prefab;
    public float spawnRate = 1f;
    public float minHeight = -1f;
    public float maxHeight = 1f;

    private void OnEnable()
    {
        InvokeRepeating("Spawn", spawnRate, spawnRate);
    }

    private void OnDisable()
    {
        CancelInvoke("Spawn");
    }

    private void Spawn() 
    { 
        GameObject pipes = Instantiate(prefab, transform.position, Quaternion.identity);  // Quaternion.identity means no rotation
        // adjust up and down position of pipes randomly
        pipes.transform.position += new Vector3(0, Random.Range(minHeight, maxHeight), 0);
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
