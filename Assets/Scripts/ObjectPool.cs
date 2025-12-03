using System.Collections.Generic;
using UnityEngine;

public class ObjectPool : MonoBehaviour
{
    private Queue<GameObject> pooledObjects = new Queue<GameObject>();
    public int poolSize;

    [SerializeField]
    private GameObject prefab;

    void Start()
    {
        CreatePool(poolSize, prefab);
    }

    public GameObject GetPooledObject()
    { 
        if(pooledObjects.Count > 0)
        {
            GameObject obj = pooledObjects.Dequeue();
            
            return obj;
        }

        GameObject newObj = Instantiate(prefab);
        newObj.SetActive(false);
        return newObj;
    }

    public void ReEnqueue(GameObject obj)
    {
        obj.SetActive(false);
        pooledObjects.Enqueue(obj);
    }

    public void CreatePool(int size, GameObject objPrefab)
    {
        for (int i = 0; i < size; i++)
        {
            GameObject obj = Instantiate(objPrefab);
            pooledObjects.Enqueue(obj);
            obj.SetActive(false);
        }
    }

    public void DestroyPool()
    {
        foreach(GameObject obj in pooledObjects)
        {
            Destroy(obj);
        }
        pooledObjects.Clear();
    }
}
