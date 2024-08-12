using System.Collections;
using System.Collections.Generic;
using System.Security.Principal;
using UnityEngine;
using UnityEngine.Pool;

// 유니티 공식 오브젝트 풀링을 이용해보자. UnityEngine.Pool 

public class ObjectPoolManager : MonoBehaviour
{
    public static ObjectPoolManager instance;

    public int defalutCapacity = 20;
    public int maxPoolSize = 30;
    public GameObject cubePrefab; 

    // 밖에서 가져다 쓰려고 만든거 같은데?
    public IObjectPool<GameObject> Pool { get; private set; }

    // 싱글톤 세팅 
   /* private void Awake()
    {
        if(instance ==null)
        {
            instance = this;    
        }
        else
        {
            Destroy(this.gameObject);
        }

        Init(); 
    }*/

    // Object Pool 기본 세팅 
    /*private void Init()
    {
        Pool = new ObjectPool<GameObject>();

        for (int i=0; i <defalutCapacity;i++)
        {
            // 큐브에 스크립트 하나 대충 달아두자.
            PoolCube cube = 
        }

    }

    // Pool에 들어갈 오브젝트 생성 
    private GameObject CreatePooledItem()
    {
        GameObject poolGo = Instantiate(cubePrefab);
        poolGo.GetComponent<PoolCube>().Pool
    }*/

    // 풀에서 사용 (Get)
    private void OnTakeFromPool(GameObject poolGo)
    {
        poolGo.SetActive(true);
    }

    // 풀에 다시 반환 (Release)
    
    private void OnReturnedToPool(GameObject poolGo)
    {
        poolGo.SetActive(false);
    }

    // 풀에서 아예 삭제 
    private void OnDestroyPoolObject(GameObject poolGo)
    {
        Destroy(poolGo);
    }


}
