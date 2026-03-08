using System.Collections.Generic;
using UnityEngine;

public class TeleportsSpawn : MonoBehaviour
{
    MeshRenderer meshRenderer;
    int collisionCount = 0;
    public static Dictionary<string, Vector3> specificPlaces = new Dictionary<string, Vector3>();
    
    void Awake()
    {
        if (!specificPlaces.ContainsKey("Spawn"))
        {
            specificPlaces.Add("Spawn", new Vector3(103, 0.46f, 92));
        }
    }
    void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            collisionCount++;
            meshRenderer = other.GetComponent<MeshRenderer>();
            other.gameObject.transform.position = specificPlaces["Spawn"];
        }
    }
}
