using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.PlayerLoop;
using UnityEngine.UI;
using UnityEditor;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;
    public GameObject LevelObjectKinamatic, LevelObjectDynamic, CircularCrate, Hen;
    public GameObject RopeManager, LeftRotate, RightRotate, HingeJoint;
    public GameObject LevelObjectPanel, PhysicObjectPanel;
    public bool ObjectPanelactive = false;
    public GameObject LevelSavePanel;
    public TextMeshProUGUI LevelName;
    public GameObject LevelLoadPanel;
    public GameObject LevelLoaderButton, LevelobjectButton;
    public Transform LoadField;
    List<string> LevelList = new List<string>();
    string targetPath;
    void Awake()
    {
        Instance = this;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        targetPath = LevelSaveManager.Instance.targetPath;
        LevelObjectPanel.SetActive(false);
        PhysicObjectPanel.SetActive(false);
        LevelSavePanel.SetActive(false);
        LevelLoadPanel.SetActive(false);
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
    public void ShowSave()
    {
        if (ObjectPanelactive == false)
        {
            LevelSavePanel.SetActive(true);
            ObjectPanelactive = true;
        }
        else if (ObjectPanelactive == true)
        {
            LevelSavePanel.SetActive(false);
            ObjectPanelactive = false;
        }
    }
    public void ShowLoads()
    {
        if (ObjectPanelactive == false)
        {
            AssetDatabase.Refresh();
            TextAsset[] loadedLevelFiles = LoadFiles();
            // foreach (var item in loadedLevelFiles)
            // {
            //     Debug.Log(item.name);
            // }
            LevelLoadPanel.SetActive(true);
            ObjectPanelactive = true;
            CreatLoadButtons(loadedLevelFiles);

        }
        else if (ObjectPanelactive == true)
        {
            LevelLoadPanel.SetActive(false);
            ObjectPanelactive = false;
        }
    }
    public void LevelSave()
    {
        Debug.Log("Saved as " + LevelName.text.ToString());
        LevelSaveManager.Instance.Save(LevelName.text.ToString());
    }
    TextAsset[] LoadFiles()
    {
        // foreach (var item in Resources.LoadAll<TextAsset>("SavedLevel"))
        // {
        //     if(LevelList.Find(x => x == item.name) == null)
        //     {
        //         LevelList.Add(item.name);
        //         CreatButtons(item.name);
        //     }
        //     LevelList.Sort();
        // }
        return Resources.LoadAll<TextAsset>("SavedLevel");
    }
    void CreatLoadButtons(TextAsset[] levelFiles)
    {
        List<string> levelNames = new List<string>();
        foreach (var item in levelFiles)
        {
            levelNames.Add(item.name);
        }
        levelNames.Sort();

        for (int i = 0; i < LoadField.childCount; i++)
        {
            Destroy(LoadField.GetChild(i).gameObject);
        }
        for (int i = 0; i < levelNames.Count; i++)
        {
            var levelLoaderButton = Instantiate(LevelLoaderButton, LoadField);
            levelLoaderButton.GetComponent<LevelLoaderButton>().LoadData(i + 1, levelNames[i]);
        }
    }
    void creatGameobjectButton()
    {
        foreach (Transform child in LevelObjectPanel.transform)
        {
            Destroy(child.gameObject);
        }
        foreach (var item in LevelLoadManager.Instance.objectTypePrefabs)
        {
            var LoadGameButton = Instantiate(LevelobjectButton, LevelObjectPanel.transform);
            var component = LoadGameButton.GetComponent<LoadGameobjectButton>();
            component.LoadSprite(item.ConnectedSprite);
            component.AssignObjectType(item.objectType);
        }
    }

    // public void SpawnLevelObjectKinamatic()
    // {
    //     Instantiate(LevelObjectKinamatic);
    //     LevelObjectPanel.SetActive(false);
    //     ObjectPanelactive = false;
    // }
    // public void SpawnLeveobjectDynamic()
    // {
    //     Instantiate(LevelObjectDynamic);
    //     LevelObjectPanel.SetActive(false);
    //     ObjectPanelactive = false;
    // }
    // public void SpawnCircularCrate()
    // {
    //     Instantiate(CircularCrate);
    //     LevelObjectPanel.SetActive(false);
    //     ObjectPanelactive = false;
    // }
    // public void SpawnHen()
    // {
    //     Instantiate(Hen);
    //     LevelObjectPanel.SetActive(false);
    //     ObjectPanelactive = false;
    // }
    // public void SpawnRope()
    // {
    //     Instantiate(RopeManager);
    //     PhysicObjectPanel.SetActive(false);
    //     ObjectPanelactive = false;
    // }
    // public void SpawnLeftRotate()
    // {
    //     Instantiate(LeftRotate);
    //     PhysicObjectPanel.SetActive(false);
    //     ObjectPanelactive = false;
    // }
    // public void SpawnRightRotate()
    // {
    //     Instantiate(RightRotate);
    //     PhysicObjectPanel.SetActive(false);
    //     ObjectPanelactive = false;
    // }
    // public void SpawnHingeJoint()
    // {
    //     Instantiate(HingeJoint);
    //     PhysicObjectPanel.SetActive(false);
    //     ObjectPanelactive = false;
    // }
    public void ShowLevelObjects()
    {
        if (ObjectPanelactive == false)
        {
            LevelObjectPanel.SetActive(true);
            ObjectPanelactive = true;
            creatGameobjectButton();
        }
        else if (ObjectPanelactive == true)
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
            ObjectPanelactive = true;
        }
        else if (ObjectPanelactive == true)
        {
            PhysicObjectPanel.SetActive(false);
            ObjectPanelactive = false;
        }
    }
}
