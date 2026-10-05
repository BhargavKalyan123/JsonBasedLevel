using UnityEngine;

public class TransformInverseExample : MonoBehaviour
{
   public Transform parent;
   public Transform child;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       Debug.Log(parent.InverseTransformPoint(child.position));
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
