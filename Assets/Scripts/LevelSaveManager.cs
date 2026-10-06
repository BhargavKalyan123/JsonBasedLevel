using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using UnityEngine;

  public enum ObjectType
    {
        KinematicSquare,
        DynamicSquare,
        DynamicCircle,
        RopeAnchor,
        HinjeAnchor,
        Rotator,
        Hen

    }

public class LevelSaveManager : MonoBehaviour
{
    string targetPath;
  
    [System.Serializable]
    public class LevelObject
    {
        
        public ObjectType objectType;
        public List<Vector2> position;
        public bool isLeft;

        public LevelObject(Vector2 leftAnchor,Vector2 rightAnchor)
        {
            objectType = ObjectType.RopeAnchor;
            isLeft = false;
            position = new List<Vector2>();
            position.Add(leftAnchor);
            position.Add(rightAnchor);
        }

        public LevelObject(ObjectType objectType,Vector2 pos,bool isLeft=false)
        {
            this.objectType = objectType;
            this.isLeft = isLeft;
            position = new List<Vector2>();
            position.Add(pos);
        }

    }


    [System.Serializable]
    public class Level
    {
        public List<LevelObject> levelObjects = new List<LevelObject>();

        public void AddRopeJoint(Vector2 leftAnchor,Vector2 rightAnchor)
        {
            var levelObject = new LevelObject(leftAnchor,rightAnchor);
            levelObjects.Add(levelObject);
        }

        
        public void AddLevelObject(ObjectType objectType,Vector2 pos,bool isLeft=false)
        {
            var levelObject = new LevelObject(objectType,pos,isLeft);
            levelObjects.Add(levelObject);
        }

        



    }

    public Level currentLevel;


    public void Save()
    {
        foreach (var item in FindObjectsByType<BodyIntinialiser>())
        {
            currentLevel.AddLevelObject(item.objectType,WPtoVP(item.transform.position));
        }
    }

    Vector3 WPtoVP(Vector2 pos)
    {
        Vector3 targetPos = pos;
        targetPos.z = 10;
        return Camera.main.WorldToViewportPoint(targetPos);
    }
    private void Start() {
        InitialseSaveFolder();
    }
    void InitialseSaveFolder()
    {
        var basePath = Application.persistentDataPath;
        targetPath = Path.Join(basePath,"Level"); 
        Directory.CreateDirectory(targetPath);
    }
}
