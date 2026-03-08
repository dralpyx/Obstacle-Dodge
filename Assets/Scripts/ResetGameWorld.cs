using System;
using UnityEngine;

public class ResetGameWorld : MonoBehaviour
{    
    [SerializeField] Material wallColor;
    MeshRenderer meshRenderer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void ResetWorld()
    {
        foreach(GameObject obj in Scorer.hitObjects)
        {   
            if(obj != null){
                meshRenderer = obj.GetComponent<MeshRenderer>();
                obj.tag = "Environment";
                meshRenderer.material = wallColor;
            }
        }
    }
}
