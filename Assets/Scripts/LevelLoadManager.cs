using System;
using System.Collections.Generic;
using UnityEngine;

public class LevelLoadManager : MonoBehaviour
{


[System.Serializable]
    public class ObjectTypePrefab
    {
        public ObjectType objectType;
        public GameObject connectedPrefab;    
    }

    [SerializeField]private List<ObjectTypePrefab> objectTypePrefabs;
    

    public GameObject SpawnAndLoad(ObjectType objectType)
    {
        return objectTypePrefabs.Find(target=>target.objectType == objectType).connectedPrefab;
    }
}
