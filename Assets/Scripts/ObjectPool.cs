using System.Collections.Generic;
using UnityEngine;

public class ObjectPoolRx : MonoBehaviour
{
    public static ObjectPoolRx Instance;

    private Dictionary<GameObject, Queue<GameObject>> _poolDictionary = new();

    private void Awake()
    {
        Instance = this;
    }

    public GameObject Get(GameObject prefab)
    {
        if (!_poolDictionary.ContainsKey(prefab))
            _poolDictionary[prefab] = new Queue<GameObject>();

        if (_poolDictionary[prefab].Count > 0)
        {
            var obj = _poolDictionary[prefab].Dequeue();
            obj.SetActive(true);
            return obj;
        }
        else
        {
            return Instantiate(prefab);
        }
    }

    public void Return(GameObject obj, GameObject prefab)
    {
        obj.SetActive(false);
        if (!_poolDictionary.ContainsKey(prefab))
            _poolDictionary[prefab] = new Queue<GameObject>();

        _poolDictionary[prefab].Enqueue(obj);
    }
}