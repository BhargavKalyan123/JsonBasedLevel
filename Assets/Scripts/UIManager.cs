using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.PlayerLoop;

public class UIManager : MonoBehaviour
{
    public GameObject LevelObjectKinamatic,LevelObjectDynamic,CircularCrate,Hen;
    public GameObject RopeManager,LeftRotate,RightRotate,HingeJoint;
    public GameObject LevelObjectPanel,PhysicObjectPanel;
    public bool ObjectPanelactive = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        LevelObjectPanel.SetActive(false);
        PhysicObjectPanel.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ActivateBodies()
    {
        foreach (var item in FindObjectsByType<BodyIntinialiser>())
        {
            item.changeBodyType();
        }
        foreach (var item in FindObjectsByType<JointManager>())
        {
            item.HideAnchor();
        }
        foreach (var item in FindObjectsByType<AttachFixedJoint>())
        {
            item.GetComponent<SpriteRenderer>().enabled = false;
            item.GetComponent<Collider2D>().enabled = false;
            item.GetComponent<Rotator>().enabled = true;
        }
        foreach (var item in FindObjectsByType<AttachHingeJoint>())
        {
            item.GetComponent<SpriteRenderer>().sprite = null;
            item.GetComponent<Collider2D>().enabled = false;
        }
    }
    public void SpawnLevelObjectKinamatic()
    {
        Instantiate(LevelObjectKinamatic);
        LevelObjectPanel.SetActive(false);
        ObjectPanelactive = false;
    }
    public void SpawnLeveobjectDynamic()
    {
        Instantiate(LevelObjectDynamic);
        LevelObjectPanel.SetActive(false);
        ObjectPanelactive = false;
    }
    public void SpawnCircularCrate()
    {
        Instantiate(CircularCrate);
        LevelObjectPanel.SetActive(false);
        ObjectPanelactive = false;
    }
    public void SpawnHen()
    {
        Instantiate(Hen);
        LevelObjectPanel.SetActive(false);
        ObjectPanelactive = false;
    }
    public void SpawnRope()
    {
        Instantiate(RopeManager);
        PhysicObjectPanel.SetActive(false);
        ObjectPanelactive = false;
    }
    public void SpawnLeftRotate()
    {
        Instantiate(LeftRotate);
        PhysicObjectPanel.SetActive(false);
        ObjectPanelactive = false;
    }
    public void SpawnRightRotate()
    {
        Instantiate(RightRotate);
        PhysicObjectPanel.SetActive(false);
        ObjectPanelactive = false;
    }
    public void SpawnHingeJoint()
    {
        Instantiate(HingeJoint);
        PhysicObjectPanel.SetActive(false);
        ObjectPanelactive = false;
    }
    public void ShowLevelObjects()
    {
        if (ObjectPanelactive == false)
        {
            LevelObjectPanel.SetActive(true);
            ObjectPanelactive =true;
        }
        else if(ObjectPanelactive == true)
        {
            LevelObjectPanel.SetActive(false);
            ObjectPanelactive = false;
        }
    }
    public void ShowPhysicObjects()
    {
        if (ObjectPanelactive == false)
        {
            PhysicObjectPanel.SetActive(true);
            ObjectPanelactive =true;
        }
        else if(ObjectPanelactive == true)
        {
            PhysicObjectPanel.SetActive(false);
            ObjectPanelactive = false;
        }
    }
}
