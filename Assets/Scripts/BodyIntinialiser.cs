using System;
using UnityEditor.Callbacks;
using UnityEngine;
public enum BodyType
{
    Kinamatic,
    Dynamic
}
public class BodyIntinialiser : MonoBehaviour
{   
    public ObjectType objectType;
    public BodyType bodyType;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void changeBodyType()
    {
        if(bodyType == BodyType.Kinamatic)
        {
            gameObject.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Kinematic;
        }
        else if(bodyType == BodyType.Dynamic)
        {
            gameObject.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Dynamic;
        }
    }
}
