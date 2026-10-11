using System;
using System.Collections.Generic;
using UnityEditor.Callbacks;
using UnityEngine;
public enum BodyType
{
    Kinamatic,
    Dynamic
}
public class BodyIntinialiser : AnchorActivator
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
            try
            {
            gameObject.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Kinematic;
            }
            catch
            {
                
            }
    
        }
        else if(bodyType == BodyType.Dynamic)
        {
            try
            {
            gameObject.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Dynamic;
            }
            catch
            {
                
            }
        }
    }
}
