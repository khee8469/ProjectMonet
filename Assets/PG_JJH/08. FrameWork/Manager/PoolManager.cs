using System.Collections.Generic;
using UnityEngine;
using JJH;

namespace JJH
{
    public class PoolManager : Singleton<PoolManager>
    {
        private Dictionary<int, ObjectPool> poolDic = new Dictionary<int, ObjectPool>();

        public void CreatePool(PooledObject prefab, int size, int capacity)
        {
            GameObject gameObject = new GameObject();
            gameObject.name = $"Pool_{prefab.name}";

            ObjectPool objectPool = gameObject.AddComponent<ObjectPool>();
            objectPool.CreatePool(prefab, size, capacity);

            // 추가 부분 If문으로 Key값 체크함. 
            if (!poolDic.ContainsKey(prefab.GetInstanceID()))
            {
                poolDic.Add(prefab.GetInstanceID(), objectPool);
            }
        }

        public void DestroyPool(PooledObject prefab)
        {
            ObjectPool objectPool = poolDic[prefab.GetInstanceID()];
            Destroy(objectPool.gameObject);

            poolDic.Remove(prefab.GetInstanceID());
        }

        public void ClearPool()
        {
            foreach (ObjectPool objectPool in poolDic.Values)
            {
                Destroy(objectPool.gameObject);
            }

            poolDic.Clear();
        }

        public PooledObject GetPool(PooledObject prefab, Vector3 position, Quaternion rotation)
        {
            return poolDic[prefab.GetInstanceID()].GetPool(position, rotation);
        }
    }
}

