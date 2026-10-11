using System;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using Unity.VisualScripting;
using UnityEngine;

public class JointManager : AnchorActivator
{
    public static JointManager Instance;
    public Material ropeMaterial;
    public float ropeWidth;
    public Sprite AnchorFalse,AnchorTrue;
    
    [SerializeField]Transform anchorLeft,anchorRight;
    Dictionary<Transform,Rigidbody2D> anchorRBLinks = new Dictionary<Transform, Rigidbody2D>();
    Dictionary<Collider2D,Collider2D> anchorOverlaps = new Dictionary<Collider2D, Collider2D>();
    bool ropeconstructed = false;
    GameObject createdRope;
    private void Awake() {
        Instance = this;
        anchorOverlaps.Add(anchorLeft.GetComponent<Collider2D>(),null);
        anchorOverlaps.Add(anchorRight.GetComponent<Collider2D>(),null);
    }


    void Update()
    {
        
        CheckForOverlaps();
    }

    // public GameObject CreateJoint(Transform A,Transform B)
    // {

    //     Debug.Log("rope constructing....");

    //     GameObject rope = new GameObject("Rope");
    //     var lineChild = new GameObject("Line");

    //     lineChild.transform.SetParent(rope.transform);

    //     // var colliderChild = new GameObject("Collider");

    //     // colliderChild.transform.SetParent(rope.transform);
    //     // colliderChild.transform.position = (B.position + A.position)/2;
      
    //     // colliderChild.transform.right = B.transform.position - A.transform.position;

    //     LineRenderer ropeRenderer = lineChild.AddComponent<LineRenderer>(); 
    //     ropeRenderer.sortingOrder = -10;
    //     ropeRenderer.useWorldSpace = false;

    //     ropeRenderer.positionCount = 2;
    //     ropeRenderer.SetPosition(0,A.position);
    //     ropeRenderer.SetPosition(1,B.position);

    //     ropeRenderer.material = ropeMaterial;
    //     ropeRenderer.startWidth = ropeWidth;
    //     ropeRenderer.endWidth = ropeWidth;

    //     // Add Boxcollider Dynamically
    //     //var collider = colliderChild.AddComponent<BoxCollider2D>();
    //     //var XSize = Vector2.Distance(B.position,A.position);
    //     //collider.size = new Vector2(XSize,ropeWidth);

    //     var h1 =  rope.AddComponent<HingeJoint2D>();
    //     h1.connectedBody = anchorRBLinks[A];
      
    //     var h2 =  rope.AddComponent<HingeJoint2D>();
    //     h2.connectedBody =anchorRBLinks[B];

      
        
    //     h1.anchor = A.position;
    //     h2.anchor = B.position;

    //     return rope;
    // }

    public GameObject CreateJoint(Transform A,Transform B)
    {

        Debug.Log("rope constructing....");

        GameObject rope = new GameObject("Rope");
        rope.transform.position = (A.position + B.position)/2;
        var lineChild = new GameObject("Line");
        LineRenderer ropeRenderer = lineChild.AddComponent<LineRenderer>();
        ropeRenderer.SetPosition(0,A.position);
        ropeRenderer.SetPosition(1,B.position);
        lineChild.transform.SetParent(rope.transform);
        ropeRenderer.sortingOrder = -10;
        ropeRenderer.useWorldSpace = false;
        ropeRenderer.positionCount = 2;

        ropeRenderer.material = ropeMaterial;
        ropeRenderer.startWidth = ropeWidth;
        ropeRenderer.endWidth = ropeWidth;

        var h1 =  rope.AddComponent<HingeJoint2D>();
        h1.connectedBody = anchorRBLinks[A];
      
        var h2 =  rope.AddComponent<HingeJoint2D>();
        h2.connectedBody = anchorRBLinks[B];

      
        
        h1.anchor = rope.transform.InverseTransformPoint(A.position);
        h2.anchor = rope.transform.InverseTransformPoint(B.position);

        return rope;
    }


    Collider2D GetNearByBoxCollider(Collider2D current)
    {
        Collider2D[] allcollidersOveralapping = Physics2D.OverlapCircleAll(current.transform.position,0.05f).Where(col => !col.CompareTag("PhysicObject")).ToArray();
        foreach (var item in allcollidersOveralapping)
        {
            if (item != current && (item.transform != anchorLeft) && (item.transform != anchorRight) )
            {
                anchorRBLinks[current.transform] = item.GetComponent<Rigidbody2D>();
                return item;
            }
        }

        anchorRBLinks[current.transform] = null;
        return null;
    }
    
    void CheckForOverlaps()
    {
        foreach (var item in anchorOverlaps.Keys.ToArray())
        {
            anchorOverlaps[item] = GetNearByBoxCollider(item);
        }
    }

    public override void Activate()
    {
        CheckForOverlaps();
        ConstructRope();
    }

    public void ConstructRope()
    {
        if (bothAnchordOverlap() && !ropeconstructed)
        {
            createdRope = CreateJoint(anchorLeft,anchorRight);
            ropeconstructed = true;
            anchorLeft.gameObject.GetComponent<SpriteRenderer>().sprite = AnchorTrue;
            anchorRight.gameObject.GetComponent<SpriteRenderer>().sprite = AnchorTrue;
        }
        else if(ropeconstructed && !bothAnchordOverlap())
        {

            ropeconstructed = false;
            Destroy(createdRope);
            anchorLeft.gameObject.GetComponent<SpriteRenderer>().sprite = AnchorFalse;
            anchorRight.gameObject.GetComponent<SpriteRenderer>().sprite = AnchorFalse;
        }
    }
    bool bothAnchordOverlap()
    {
        foreach (var item in anchorOverlaps.Keys.ToArray())
        {
            if (anchorOverlaps[item] == null)
            {
                return false;
            }
        }
        return true;
    }
    public void HideAnchor()
    {
        gameObject.SetActive(false);
    }
    public void ShowAnchor()
    {
        gameObject.SetActive(true);
    }
}