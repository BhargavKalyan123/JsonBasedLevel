using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

public class AttachFixedJoint : MonoBehaviour
{
    public Sprite RotatorTrue,RotatorFalse;
    [SerializeField]Transform target;
    FixedJoint2D targetfj;
    Vector2 touchOffset;
    bool JointAttached = false;

    void Update()
    {
        CheckForCollider();
    }

    [ContextMenu("Make Fixed Joint")]
    public void MakeJoint()
    {
        transform.SetParent(target);
        Rigidbody2D myRB = gameObject.AddComponent<Rigidbody2D>();
        myRB.bodyType = RigidbodyType2D.Kinematic;
        
        targetfj = target.AddComponent<FixedJoint2D>();
        targetfj.connectedBody = myRB;
        targetfj.anchor = new Vector2(transform.localPosition.x,transform.localPosition.y);

        transform.SetParent(null);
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
    Vector3 mousePosition()
    {
       var mousePoint =  Input.mousePosition;
       mousePoint.z = 10;
       return Camera.main.ScreenToWorldPoint(mousePoint);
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
        }
    }
}
