using UnityEngine;

public class SpawnController : MonoBehaviour
{
    public float index;
    public Vector3 spawnPosition;
    public Quaternion spawnRotation;
    void Start()
    {
        spawnPosition = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
