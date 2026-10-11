using UnityEngine;

public class TestRopeCreate : MonoBehaviour
{

    public Rigidbody2D linked1;
    public Rigidbody2D linked2;

    public Transform end1;
    public Transform end2;





    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        CreateRope();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void CreateRope()
    {
        GameObject rope = new GameObject();
        rope.transform.position = (end1.position + end2.position)/2;


        LineRenderer line = new GameObject("Line").AddComponent<LineRenderer>();

        line.SetPosition(0,end1.position);
        line.SetPosition(1,end2.position);
        line.transform.SetParent(rope.transform);
        line.useWorldSpace = false;
        line.startWidth = 0.1f;
        line.endWidth = 0.1f;

        var h1 = rope.AddComponent<HingeJoint2D>();
        var h2 = rope.AddComponent<HingeJoint2D>();

        h1.connectedBody = linked1;
        h2.connectedBody = linked2;

        h1.anchor = rope.transform.InverseTransformPoint(end1.position);
        h2.anchor = rope.transform.InverseTransformPoint(end2.position);
        
        
    }
}
