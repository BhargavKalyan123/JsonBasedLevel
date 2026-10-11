using UnityEngine;
public enum RotationDirection
{
    Right,
    Left
}
public class Rotator : MonoBehaviour
{
    public RotationDirection rotationDirection;
    [SerializeField] float rotationSpeed = 50f;
    Rigidbody2D myRb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        myRb =GetComponent<Rigidbody2D>();
    }
    // Update is called once per frame
    void Update()
    {
        if(rotationDirection == RotationDirection.Left)
        {
            myRb.angularVelocity = rotationSpeed;
        }
        else if (rotationDirection == RotationDirection.Right)
        {
            myRb.angularVelocity = -rotationSpeed;
        }
    }
}
