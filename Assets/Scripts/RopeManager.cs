using System;
using Unity.GraphToolkit.Editor;
using Unity.Mathematics;
using UnityEngine;
public class RopeManager : MonoBehaviour
{
    public Transform StartRope;
    public GameObject StartDummy,EndDummy,StartNode,EndNode;
    public GameObject StartAnchor,EndAnchor;
    public GameObject node;
    public int NoOfNodes;
    GameObject PreviousNode,CurrentNode;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //ConstuctRope(NoOfNodes);
        var Direction = GetDirection(StartAnchor,EndAnchor);
        Debug.Log(Direction);
       
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
             ConstructRope();
        }
    }
    float calDistance(GameObject StartAnchor,GameObject EndAnchor)
    {
        float distance = Vector3.Distance(StartAnchor.transform.position,EndAnchor.transform.position);
        return distance;
    }
    Vector3 GetDirection(GameObject StartAnchor,GameObject EndAnchor)
    {
        Vector3 heading = EndAnchor.transform.position - StartAnchor.transform.position;
        Vector3 Direction = heading.normalized;
        return Direction; 
    }

    void ConstructRope()
    {
        GameObject Rope = new GameObject("Rope");
        Rope.transform.position = StartAnchor.transform.position;
        float distance = calDistance(StartAnchor,EndAnchor);
        Debug.Log(distance);

        Vector3 direction = GetDirection(StartAnchor,EndAnchor);

        float  nodeSize = node.transform.localScale.x;

        int NoOfNodes = Mathf.FloorToInt(distance / nodeSize);
       
        Debug.Log(NoOfNodes);

        Rigidbody2D previousRB = null;

        for (int i = 0; i < NoOfNodes; i++)
        {
        
            if(i == 0)
            {
                var dummyStartNode = SpawnNode(StartAnchor.transform.position + (i * nodeSize * direction),Rope.transform);
                var startNode = SpawnNode(StartAnchor.transform.position + (i * nodeSize * direction),Rope.transform);
                startNode.AddComponent<CircleCollider2D>();
                
                dummyStartNode.AddComponent<HingeJoint2D>();
                
                var dummmyHinjeRB = dummyStartNode.GetComponent<Rigidbody2D>();

                var NodeHinje =  startNode.AddComponent<HingeJoint2D>();
          
                //NodeHinje.enableCollision = true;
                NodeHinje.autoConfigureConnectedAnchor = false;
                NodeHinje.connectedBody = dummmyHinjeRB;
                NodeHinje.connectedAnchor = Vector2.zero;

                previousRB = NodeHinje.GetComponent<Rigidbody2D>();

                dummyStartNode.name = "Dummy Start";
                startNode.name = "Start Node";
            }
            else if(i == (NoOfNodes - 1))
            {
                var dummyEndNode = SpawnNode(StartAnchor.transform.position + (i * nodeSize * direction),Rope.transform);
                var endNode = SpawnNode(StartAnchor.transform.position + (i * nodeSize * direction),Rope.transform);
                endNode.AddComponent<CircleCollider2D>();
                dummyEndNode.AddComponent<HingeJoint2D>();
                var dummmyHinjeRB = dummyEndNode.GetComponent<Rigidbody2D>();

                var NodeHinje =  endNode.AddComponent<HingeJoint2D>();
          
                NodeHinje.autoConfigureConnectedAnchor = false;
                NodeHinje.connectedBody = dummmyHinjeRB;
                NodeHinje.connectedAnchor = Vector2.zero;



                var NewNodeHinje = endNode.AddComponent<HingeJoint2D>();
                NewNodeHinje.connectedBody = previousRB;
                NewNodeHinje.anchor =  new Vector2(0,0.5f);



                dummyEndNode.name = "Dummy End";
                endNode.name = "End Node";

               
            }
            else
            {
               var node = SpawnNode(StartAnchor.transform.position + (i * nodeSize * direction),Rope.transform);
               node.AddComponent<CircleCollider2D>();
               var hinjeJoint = node.AddComponent<HingeJoint2D>();
               hinjeJoint.connectedBody = previousRB;
               hinjeJoint.anchor = new Vector2(0,0.5f);
               previousRB = node.GetComponent<Rigidbody2D>();

               node.name = "Node";
               

            }
        }

         Debug.LogError("Pause");

    }

    // void ConstructRope()
    // {
    //     float distance = calDistance(StartAnchor,EndAnchor);
    //     Debug.Log(distance);


    //     int NoOfNodes = Mathf.FloorToInt(distance / node.transform.localScale.x);
    //     NoOfNodes -=1;
    //     Debug.Log(NoOfNodes);

    //     Vector3 direction = GetDirection(StartAnchor,EndAnchor);
    //     var currentPosition = StartAnchor.transform.position;

    //     for(int i = 0; i <= NoOfNodes; i++)
    //     {
    //         if (i == 0)
    //         {
    //             float currentdistance = node.transform.localScale.x;
    //             currentPosition = currentPosition + (direction * currentdistance);
                
    //             PreviousNode = SpawnNodes(StartDummy,currentPosition);
    //             CurrentNode = SpawnNodes(node,currentPosition);
    //             CurrentNode.AddComponent<HingeJoint2D>().autoConfigureConnectedAnchor=false;
    //             CurrentNode.GetComponent<HingeJoint2D>().connectedBody = PreviousNode.GetComponent<Rigidbody2D>();
    //             PreviousNode = CurrentNode;
    //         }
    //         else if(i == NoOfNodes)
    //         {
    //             float currentdistance = node.transform.localScale.x;
    //             currentPosition = currentPosition + (direction * currentdistance);

    //             GameObject EndSpawn = SpawnNodes(EndDummy,currentPosition);
    //             CurrentNode = SpawnNodes(node,currentPosition);
    //             CurrentNode.AddComponent<HingeJoint2D>().connectedBody = EndSpawn.GetComponent<Rigidbody2D>();
    //             CurrentNode.GetComponent<HingeJoint2D>().autoConfigureConnectedAnchor = false;
                
    //             CurrentNode.AddComponent<HingeJoint2D>().connectedBody = PreviousNode.GetComponent<Rigidbody2D>();
    //             PreviousNode = CurrentNode;
    //         }
    //         else
    //         {
    //             float currentdistance = node.transform.localScale.x;
    //             currentPosition = currentPosition + (direction * currentdistance);

    //             CurrentNode = SpawnNodes(node,currentPosition);
    //             CurrentNode.AddComponent<HingeJoint2D>().anchor = new Vector2(0,0.5f);
    //             CurrentNode.GetComponent<HingeJoint2D>().connectedBody = PreviousNode.GetComponent<Rigidbody2D>();
    //             PreviousNode = CurrentNode;
    //         }
    //     }
        
    // }
    
    // void ConstuctRope(int NoOfNodes)
    // {
    //     var currentPosition = StartRope.position;
    //     for(int i = 0 ; i < NoOfNodes; i++)
    //     {
    //         if (i==0)
    //         {
    //             PreviousNode = SpawnNodes(StartDummy,currentPosition);
    //             CurrentNode = SpawnNodes(StartNode,currentPosition);
    //             CurrentNode.GetComponent<HingeJoint2D>().connectedBody = PreviousNode.GetComponent<Rigidbody2D>();
    //             currentPosition.y = currentPosition.y - node.transform.localScale.y;
    //             PreviousNode = CurrentNode;
    //         }
    //         else if (i == NoOfNodes-1)
    //         {
    //             //SpawnNodes(EndDummy,currentPosition);
    //             CurrentNode = SpawnNodes(EndNode,currentPosition);
    //             CurrentNode.GetComponent<HingeJoint2D>().connectedBody = PreviousNode.GetComponent<Rigidbody2D>();
    //             currentPosition.y = currentPosition.y - node.transform.localScale.y;
    //             PreviousNode = CurrentNode;
    //         }
    //         else
    //         {

    //             CurrentNode = SpawnNodes(node,currentPosition);
    //             CurrentNode.GetComponent<HingeJoint2D>().connectedBody = PreviousNode.GetComponent<Rigidbody2D>();
    //             currentPosition.y = currentPosition.y - node.transform.localScale.y;
    //             PreviousNode = CurrentNode;
                
    //         }
    //     }
    // }
    GameObject SpawnNode(Vector3 position,Transform parent)
    {
        var nodeObj = Instantiate(node,position,Quaternion.identity);
        nodeObj.transform.SetParent(parent);
        return nodeObj;
    }
}