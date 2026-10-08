using Unity.VisualScripting;
using UnityEngine;

// public enum AnchorName
// {
//     anchorLeft,
//     anchorRight
// }
public class AnchorMove : MonoBehaviour
{   
    // public AnchorName anchorName;
    Vector2 touchOffset;
    JointManager jointManager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        jointManager = GetComponentInParent<JointManager>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void OMouseDown()
    {
        // if(anchorName == AnchorName.anchorRight)
        // {
        //     JointManager.Instance.anchorRightRelease = false;
        // }
        // else if (anchorName == AnchorName.anchorLeft)
        // {
        //     JointManager.Instance.anchorLeftRelease = false;
        // }
        touchOffset = transform.position - mousePosition();
    }
    void OnMouseDrag()
    {
        transform.position = mousePosition() + (Vector3)touchOffset;
    }

    void OnMouseUp()
    {
        jointManager.ConstructRope();
    }
    Vector3 mousePosition()
    {
       var mousePoint =  Input.mousePosition;
       mousePoint.z = 10;
       var pos = Camera.main.ScreenToWorldPoint(mousePoint);
       pos.z=-5;
       return pos;;
    }
}
