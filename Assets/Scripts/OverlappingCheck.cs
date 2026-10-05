using Unity.Mathematics;
using UnityEngine;

public class OverlappingCheck : MonoBehaviour
{
    public static OverlappingCheck Instance;

    public BoxCollider2D box1;
    public BoxCollider2D box2;

    public bool overlapping;
    private void Awake() {
        Instance = this;
    }

    void Update()
    {
        overlapping = AreOverlapping(box1,box2);
    }
    public bool AreOverlapping(BoxCollider2D box1,BoxCollider2D box2)
    {
        bool yes  = false;

        yes  = box1.bounds.Intersects(box2.bounds);

        return yes; 
    }
    
    public bool AreOverlapping(Collider2D box1,Collider2D box2)
    {
        bool yes  = false;

        yes  = box1.bounds.Intersects(box2.bounds);

        return yes; 
    }


    Collider2D GetNearByBoxCollider(Vector3 current)
    {
       Collider2D[] allcollidersOveralapping = Physics2D.OverlapCircleAll(current,2f);

        if (allcollidersOveralapping.Length > 0)
        {
            return allcollidersOveralapping[0];
        }

        return null;
    }
}
