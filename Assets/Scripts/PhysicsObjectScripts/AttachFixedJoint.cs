using System.Linq;
using Unity.VisualScripting;
using UnityEngine;


public class AttachFixedJoint : AnchorActivator
{
    public Sprite RotatorTrue,RotatorFalse;
    [SerializeField]Transform target;
    FixedJoint2D targetfj;
    Vector3 touchOffset;
    bool JointAttached = false;
    Rigidbody2D myRB;


    
    void Update()
    {
        CheckForCollider();
        // if (isRotating)
        // {
        //     Rotate();
        // }
    }

    [ContextMenu("Make Fixed Joint")]
    public void MakeJoint()
    {
        var targetpos = target.InverseTransformPoint(gameObject.transform.position);
        
        myRB = gameObject.AddComponent<Rigidbody2D>();
        myRB.bodyType = RigidbodyType2D.Kinematic;
        
        targetfj = target.AddComponent<FixedJoint2D>();
        targetfj.connectedBody = myRB;
        targetfj.anchor = targetpos;

    }
    Transform GetNearByCollider(Collider2D current)
    {
        Collider2D[] allcollidersOveralapping = Physics2D.OverlapCircleAll(current.transform.position,0.01f).Where(col => !col.CompareTag("PhysicObject")).ToArray();
        foreach (var item in allcollidersOveralapping)
        {
            if (item != current)
            {
                var targetTransform = item.transform;
                return targetTransform;
            }
        }
        
        return null;
    }
    public void OMouseDown()
    {
        touchOffset = transform.position - mousePosition();
    }
    void OnMouseDrag()
    {
        transform.position = mousePosition() + (Vector3)touchOffset;
    }

    void OnMouseUp()
    {
       ConstructFixedJoint();
    }

    public override void Activate()
    {
        CheckForCollider();
        ConstructFixedJoint();
    }
    Vector3 mousePosition()
    {
       var mousePoint =  Input.mousePosition;
       mousePoint.z = 10;
       var pos = Camera.main.ScreenToWorldPoint(mousePoint);
       pos.z=-5;
       return pos;
    }
    void CheckForCollider()
    {
        target = GetNearByCollider(gameObject.GetComponent<Collider2D>());
    }
    bool FixedJiontOverlap()
    {
        if(target != null)
        {
            return true;
        }
        return false;
    }
    void ConstructFixedJoint()
    {
        if (FixedJiontOverlap() && !JointAttached)
        {
            gameObject.GetComponent<SpriteRenderer>().sprite = RotatorTrue;
            MakeJoint();
            JointAttached = true;
        }
        else if(JointAttached && !FixedJiontOverlap())
        {
            gameObject.GetComponent<SpriteRenderer>().sprite = RotatorFalse;
            JointAttached = false;
            Destroy(targetfj);
            Destroy(myRB);
        }
    }
    // void Rotate()
    // {
    //     if(rotationDirection == RotationDirection.Left)
    //     {
    //         myRB.angularVelocity = rotationSpeed;
    //     }
    //     else if (rotationDirection == RotationDirection.Right)
    //     {
    //         myRB.angularVelocity = -rotationSpeed;
    //     }
    // }
    // public void StartRotate()
    // {
    //     isRotating = true;
    // }
}
