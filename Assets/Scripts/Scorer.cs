using System.Collections.Generic;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;

public class Scorer : MonoBehaviour
{
    public int score = 1000;
    MeshRenderer meshRenderer;
    public static List<GameObject> hitObjects;
    [SerializeField] ShowWinLoseUI ui;
    [SerializeField] ResetGameWorld reseter;
    int hits = 0;

    void Awake()
    {
        hitObjects = new List<GameObject>();
    }
    void OnCollisionEnter(Collision collision)
    {
        meshRenderer = collision.gameObject.GetComponent<MeshRenderer>();
        if(!collision.gameObject.CompareTag("Hit"))
        {   
            collision.gameObject.tag = "Hit";
            hitObjects.Add(collision.gameObject);
            meshRenderer.material.color = Color.black;
            Debug.Log("Çarpılan Obje: " + collision.gameObject.name + " Etiketi: " + collision.gameObject.tag);
            hits++;
            score -= 100;
            Debug.Log($"Bir şeye şu kadar çarptınız: {hits}");
            Debug.Log($"Skorunuz: {score}");
        }

        if(score <= 0)
        {

            transform.position = TeleportsSpawn.specificPlaces["Spawn"];
            ui.ShowLose();
            score = 1000;
            hits = 0;
            reseter.ResetWorld();
        }
    }
}
