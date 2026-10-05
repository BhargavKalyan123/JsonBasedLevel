using UnityEngine;

public class Dragable : MonoBehaviour
{
    Vector2 touchOffset;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void OMouseDown()
    {
        touchOffset = transform.position - mousePosition();
    }
    void OnMouseDrag()
    {
        transform.position = mousePosition() + (Vector3)touchOffset;
    }
    Vector3 mousePosition()
    {
       var mousePoint =  Input.mousePosition;
       mousePoint.z = 10;
       return Camera.main.ScreenToWorldPoint(mousePoint);
    }
}
