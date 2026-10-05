using UnityEngine;

public class LevelObject : MonoBehaviour
{
    [SerializeField] private LevelObjectData attatchedLevelData;
    SpriteRenderer spriteRenderer;
    

    private void Awake() {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }


    public void InitialseData(LevelObjectData levelObjectData)
    {
        attatchedLevelData = levelObjectData; // reference level
        UpdateVisual();
    }

    void Update()
    {
        
        var viewePortPos = Camera.main.WorldToViewportPoint(transform.position);
        attatchedLevelData.UpdatePosition(viewePortPos.x,viewePortPos.y);
        attatchedLevelData.UpdateColor(spriteRenderer.color);
        attatchedLevelData.UpdateScale(transform.localScale);

    }

    void UpdateVisual()
    {
        transform.position = Camera.main.ViewportToWorldPoint(new Vector3(attatchedLevelData.positionX,attatchedLevelData.positionY,10));
        spriteRenderer.color = attatchedLevelData.color;
        transform.localScale = attatchedLevelData.scale;
    }
}