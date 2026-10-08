using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

public class AttachHingeJoint : AnchorActivator
{
    public Sprite RotatorTrue,RotatorFalse;
    [SerializeField]Transform target;
    Transform[] Target;
    HingeJoint2D targetHj;
    Vector2 touchOffset;
    bool JointAttached = false;
    void Update()
    {
        CheckForCollider();
    }
    [ContextMenu("Make Fixed Joint")]
    public void MakeJoint()
    {
        // transform.SetParent(target);
        // Rigidbody2D myRB = gameObject.AddComponent<Rigidbody2D>();
        // myRB.bodyType = RigidbodyType2D.Kinematic;
        
        // targetHj = target.AddComponent<HingeJoint2D>();
        // targetHj.connectedBody = myRB;
        // targetHj.anchor = new Vector2(transform.localPosition.x,transform.localPosition.y);
        // transform.SetParent(null);

        var targetpos = Target[0].InverseTransformPoint(gameObject.transform.position);
        if(Target[1] == null)
        {
            Rigidbody2D myRB = gameObject.AddComponent<Rigidbody2D>();
            myRB.bodyType = RigidbodyType2D.Kinematic;

            targetHj = Target[0].AddComponent<HingeJoint2D>();
            targetHj.connectedBody = myRB;
            targetHj.anchor = targetpos;
            targetHj.useLimits = true;
            targetHj.limits = new JointAngleLimits2D { min = -90, max = 90 };
        }
        else
        {
            targetHj = Target[0].AddComponent<HingeJoint2D>();
            targetHj.connectedBody = Target[1].GetComponent<Rigidbody2D>();
            targetHj.anchor = targetpos;
            targetHj.useLimits = true;
            targetHj.limits = new JointAngleLimits2D { min = -90, max = 90 };
        }
    }
    Transform[] GetNearByBoxCollider(Collider2D current)
    {
        Collider2D[] allcollidersOveralapping = Physics2D.OverlapCircleAll(current.transform.position,0.01f).Where(col => col != current && !col.CompareTag("PhysicObject")).ToArray();
        // foreach (var item in allcollidersOveralapping)
        // {
        //     if (item != current)
        //     {
        //         var targetTransform = item.transform;
        //         return targetTransform;
        //     }
        // }
        if(allcollidersOveralapping.Length == 0)
        {
            return null;
        }
        Transform[] targetTransforms = new Transform[2];
        
        targetTransforms[0] = allcollidersOveralapping[0].transform;
        if(allcollidersOveralapping.Length > 1)
        {
            targetTransforms[1] = allcollidersOveralapping[1].transform;
        }
        else
        {
            targetTransforms[1] =null;
        }
        return targetTransforms;
        // for (int i = 0; i < 3; i++)
        // {
        //     if(allcollidersOveralapping[i] != current)
        //     {
        //         targetTransforms[0] = allcollidersOveralapping[i].transform;
        //         if(allcollidersOveralapping[i++] != null)
        //         {
        //             targetTransforms[1] = allcollidersOveralapping[i++].transform;
        //         }
        //         else
        //         {
        //             targetTransforms[1] = null; 
        //         }
        //         return targetTransforms;
        //     }
        // }
        // return null;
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
       ConstructHingeJoint();
    }

    public override void Activate()
    {
        CheckForCollider();
        ConstructHingeJoint();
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
        //target = GetNearByBoxCollider(gameObject.GetComponent<Collider2D>());
        Target = GetNearByBoxCollider(gameObject.GetComponent<Collider2D>());
    }
    bool FixedJiontOverlap()
    {
        if(Target != null && Target[0] !=null)
        {
            return true;
        }
        return false;
    }
    void ConstructHingeJoint()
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
            Destroy(targetHj);
        }
    }
}