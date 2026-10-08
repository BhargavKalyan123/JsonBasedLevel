using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;

  public enum ObjectType
    {
        KinematicSquare,
        DynamicSquare,
        DynamicCircle,
        RopeAnchor,
        HinjeAnchor,
        RotatorLeft,
        RotatorRight,
        Hen

    }

public class LevelSaveManager : MonoBehaviour
{
    string targetPath;
  
    [System.Serializable]
    public class LevelObject
    {
        
        public ObjectType objectType;
        public List<Vector3> position;
        // public bool isLeft;

        public LevelObject(Vector3 leftAnchor,Vector3 rightAnchor)
        {
            objectType = ObjectType.RopeAnchor;
            //isLeft = false;
            position = new List<Vector3>();
            position.Add(leftAnchor);
            position.Add(rightAnchor);
        }

        public LevelObject(ObjectType objectType,Vector3 pos)
        {
            this.objectType = objectType;
            //this.isLeft = isLeft;
            position = new List<Vector3>();
            position.Add(pos);
        }

    }


    [System.Serializable]
    public class Level
    {
        public List<LevelObject> levelObjects = new List<LevelObject>();

        public void AddRopeJoint(Vector3 leftAnchor,Vector3 rightAnchor)
        {
            var levelObject = new LevelObject(leftAnchor,rightAnchor);
            levelObjects.Add(levelObject);
        }

        
        // public void AddLevelObject(ObjectType objectType,Vector3 pos,bool isLeft=false)
        // {
        //     var levelObject = new LevelObject(objectType,pos,isLeft);
        //     levelObjects.Add(levelObject);
        // }
        public void AddLevelObject(ObjectType objectType,Vector3 pos)
        {
            var levelObject = new LevelObject(objectType,pos);
            levelObjects.Add(levelObject);
        }
    }

    public Level currentLevel;

    private LevelLoadManager levelLoadManager;

    
    private void Start() {

        
        // List<string> levelNames = new List<string>
        // {
        
        //     "level100",
        //     "leve21",
        //     "leve1",
        //     "a124"
        // };


        // levelNames.Sort();

        // foreach (var item in levelNames)
        // {
        //     Debug.Log(item);
        // }
        
        levelLoadManager = GetComponent<LevelLoadManager>();
        InitialseSaveFolder();
    }


    public void Save()
    {
        
        var savePath = Path.Join(targetPath,"Level.json");
        foreach (var item in FindObjectsByType<BodyIntinialiser>())
        {
            if(item.objectType == ObjectType.RopeAnchor)
            {
                var left = item.transform.Find("AnchorL");
                var right = item.transform.Find("AnchorR");
                if (left == null || right == null)
                {
                    Debug.LogError($"RopeAnchor '{item.name}' is missing LeftAnchor or RightAnchor child", item);
                    continue;
                }
                currentLevel.AddRopeJoint(WPtoVP(left.position),WPtoVP(right.position));
            }
            // else
            // {
            //     if(item.objectType == ObjectType.Rotator)
            //     {
            //         var component = item.GetComponent<AttachFixedJoint>();
            //         if(component.rotationDirection == AttachFixedJoint.RotationDirection.Left)
            //         {
            //             currentLevel.AddLevelObject(item.objectType,WPtoVP(item.transform.position),true);   
            //         }
            //         else
            //         {
            //             currentLevel.AddLevelObject(item.objectType,WPtoVP(item.transform.position));
            //         }
            //     }
            //     else
            //     {
            //         currentLevel.AddLevelObject(item.objectType,WPtoVP(item.transform.position));
            //     }
            // }
            else
            {
                currentLevel.AddLevelObject(item.objectType,WPtoVP(item.transform.position));
            }
        }
        var levelInJson = JsonUtility.ToJson(currentLevel);
        File.WriteAllText(savePath,levelInJson);
        Debug.Log("SAVED!");
    }

    Vector3 WPtoVP(Vector3 pos)
    {
        Vector3 targetPos = pos;
   
        return Camera.main.WorldToViewportPoint(targetPos);
    }
    Vector3 VPtoWP(Vector3 pos)
    {
        Vector3 targetPos = pos;
       
        return Camera.main.ViewportToWorldPoint(targetPos);
    }
    void InitialseSaveFolder()
    {
        var basePath = Application.dataPath;
        targetPath = Path.Join(basePath,"SavedLevel"); 
        Directory.CreateDirectory(targetPath);
    }
    public void LoadLevel()
    {
        Load("Level");

        ActivateAllAnchors();
    }

    void ActivateAllAnchors()
    {

        foreach (var item in FindObjectsByType<AnchorActivator>())
        {
            item.Activate();
        }
    }
    void Load(string fileName)
    {
        var path = Path.Join(targetPath, $"{fileName}.json");
        if (File.Exists(path))
        {
            currentLevel = JsonUtility.FromJson<Level>(File.ReadAllText(path));
            LoadSpawnObject();
        }

    }
    void LoadSpawnObject()
    {
        GameObject SpawnObject =null;
        foreach (var item in currentLevel.levelObjects)
        {
            switch (item.objectType)
            {
                
                case ObjectType.KinematicSquare:
                    SpawnObject = levelLoadManager.SpawnAndLoad(ObjectType.KinematicSquare);
                    Spawn(SpawnObject,item.position[0]);
                break;
                case ObjectType.DynamicSquare:
                    SpawnObject = levelLoadManager.SpawnAndLoad(ObjectType.DynamicSquare);
                    Spawn(SpawnObject,item.position[0]);
                break;
                case ObjectType.DynamicCircle:
                    SpawnObject = levelLoadManager.SpawnAndLoad(ObjectType.DynamicCircle);
                    Spawn(SpawnObject,item.position[0]);
                break;
                case ObjectType.RopeAnchor:
                    SpawnObject = levelLoadManager.SpawnAndLoad(ObjectType.RopeAnchor);
                    var GameObjectSpawned = Spawn(SpawnObject,item.position[0]);

                    var left = GameObjectSpawned.transform.Find("AnchorL");
                    var right = GameObjectSpawned.transform.Find("AnchorR");
                    left.gameObject.transform.position = VPtoWP(item.position[0]);
                    right.gameObject.transform.position = VPtoWP(item.position[1]);
                    
                break;
                case ObjectType.HinjeAnchor:
                    SpawnObject = levelLoadManager.SpawnAndLoad(ObjectType.HinjeAnchor);
                    Spawn(SpawnObject,item.position[0]);
                break;
                // case ObjectType.Rotator:
                //     SpawnObject = levelLoadManager.SpawnAndLoad(ObjectType.Rotator);
                //     var ObjectSpawned = Spawn(SpawnObject,item.position[0]);
                //     if (item.isLeft)
                //     {
                //         var Joint = ObjectSpawned.GetComponent<AttachFixedJoint>();
                //         Joint.rotationDirection = AttachFixedJoint.RotationDirection.Left;
                //         Joint.AssignSprites(false);
                //     }
                //     else
                //     {
                //         var Joint = ObjectSpawned.GetComponent<AttachFixedJoint>();
                //         Joint.rotationDirection = AttachFixedJoint.RotationDirection.Right;
                //         Joint.AssignSprites(false);
                //     }
                // break;
                case ObjectType.RotatorLeft:
                    SpawnObject = levelLoadManager.SpawnAndLoad(ObjectType.RotatorLeft);
                    Spawn(SpawnObject,item.position[0]);
                break;
                case ObjectType.RotatorRight:
                    SpawnObject = levelLoadManager.SpawnAndLoad(ObjectType.RotatorLeft);
                    Spawn(SpawnObject,item.position[0]);
                break;
                case ObjectType.Hen:
                    SpawnObject = levelLoadManager.SpawnAndLoad(ObjectType.Hen);
                    Spawn(SpawnObject,item.position[0]);
                break;
            }
        }       
    }
    GameObject Spawn(GameObject gameObject,Vector3 pos)
    {
        pos = VPtoWP(pos);
        return Instantiate(gameObject,pos,quaternion.identity);
    }
}
