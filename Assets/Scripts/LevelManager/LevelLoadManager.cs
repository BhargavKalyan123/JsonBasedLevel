using System;
using System.Collections.Generic;
using UnityEngine;

public class LevelLoadManager : MonoBehaviour
{
    public static LevelLoadManager Instance;
    void Awake()
    {
        Instance = this;
    }
    [System.Serializable]

    public class ObjectTypePrefab
    {
        public ObjectType objectType;
        public GameObject connectedPrefab;
        public Sprite ConnectedSprite;   
    }

    [SerializeField]public List<ObjectTypePrefab> objectTypePrefabs;
    

    public GameObject SpawnAndLoad(ObjectType objectType)
    {
        return objectTypePrefabs.Find(target=>target.objectType == objectType).connectedPrefab;
    }
}
