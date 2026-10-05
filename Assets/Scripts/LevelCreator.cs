using System.Collections.Generic;
using System.IO;
using UnityEngine;

[System.Serializable]
public class LevelObjectData
{
    public string nameOfObject;

    public Color color;

    [Range(0f,1f)]
    public float positionX;

    [Range(0f,1f)]
    public float positionY;
    public Vector2 scale = Vector2.one;

    public LevelObjectData(string nameOfObject)
    {
        this.nameOfObject = nameOfObject;
        positionX = 0.5f;
        positionY = 0.5f;

        scale = Vector2.one;

        color = Color.green;
    }
    public void UpdatePosition(float x,float y)
    {
        positionX = x;
        positionY = y;
    }
    public void UpdateColor(Color colorData)
    {
        color = colorData;
    }
    public void UpdateScale(Vector2 ScaleData)
    {
        scale = ScaleData;
    }
}
[System.Serializable]
public class Level{

    public List<LevelObjectData> levelObjects;
    
}
public class LevelCreator : MonoBehaviour
{


    public Level testLevel;

    string targetPath;

    public GameObject levelObjectPrefab;
    public GameObject AnchorManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InitialseSaveFolder();
    }

    void InitialseSaveFolder()
    {
        var basePath = Application.persistentDataPath;
        targetPath = Path.Join(basePath,"Levels"); 
        Directory.CreateDirectory(targetPath);
    }

    void Update()
    {

        if (Input.GetKeyDown(KeyCode.Space))
        {
            Save();
        }

        if (Input.GetKeyDown(KeyCode.S))
        {
           SpawnLevelObject();
        }


        if (Input.GetKeyDown(KeyCode.L))
        {
            Load("testLevel");
        }
        if (Input.GetKeyDown(KeyCode.D))
        {
            Delete("testLevel");
        }
    }

    void Save()
    {
        var savePath = Path.Join(targetPath,"testLevel.json");
      
        var levelInJson = JsonUtility.ToJson(testLevel);
        File.WriteAllText(savePath,levelInJson);
        Debug.Log("SAVED!");
    }

    void Load(string fileName)
    {
        var path = Path.Join(targetPath, $"{fileName}.json");
        if (File.Exists(path))
        {
            testLevel = JsonUtility.FromJson<Level>(File.ReadAllText(path));
            LoadSpawnObject();
        }

    }

    void Delete(string fileName)
    {

        var path = Path.Join(targetPath, $"{fileName}.json");
        if (File.Exists(path))
        {
            File.Delete(path);
            Debug.Log("File Deleted");
        }
    }

    public void SpawnLevelObject()
    {
        LevelObjectData levelObjectData = new LevelObjectData($"Object {testLevel.levelObjects.Count + 1}");
        testLevel.levelObjects.Add(levelObjectData);

        Instantiate(levelObjectPrefab).GetComponent<LevelObject>().InitialseData(levelObjectData);
        Save();

    }
    void LoadSpawnObject()
    {
        for(int i = 0 ;i < testLevel.levelObjects.Count ; i++)
        {
            LevelObjectData levelObjectData = testLevel.levelObjects[i];
            Instantiate(levelObjectPrefab).GetComponent<LevelObject>().InitialseData(levelObjectData);
        }
    }
    void LoadLevel(Level level)
    {
        // spawning level
    }
    
}
