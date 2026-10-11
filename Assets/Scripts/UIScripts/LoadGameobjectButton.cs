using UnityEngine;
using UnityEngine.UI;

public class LoadGameobjectButton : MonoBehaviour
{
    [SerializeField] private Image LeveobjectSprite;
    ObjectType ButtonObjectType; 
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void LoadSprite(Sprite sprite)
    {
        LeveobjectSprite.sprite = sprite;
    }
    public void AssignObjectType(ObjectType objectType)
    {
        ButtonObjectType = objectType;
    }
    public void SpawnGameObject()
    {
        var Spawned = LevelLoadManager.Instance.SpawnAndLoad(ButtonObjectType);
        Instantiate(Spawned);
        UIManager.Instance.LevelObjectPanel.SetActive(false);
    }
}
