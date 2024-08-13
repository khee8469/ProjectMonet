using System.Collections;
using System.Collections.Generic;
using System.Security.Principal;
using UnityEngine;
using UnityEngine.Pool;

// 유니티 공식 오브젝트 풀링을 이용해보자. UnityEngine.Pool 사용 ! 

public class ObjectPoolManager : MonoBehaviour
{
    // Start에서 Pool 돌리고... 

    private static ObjectPoolManager instance;

    // 이거로 가져다가 쓰자.
    public static ObjectPoolManager Instance { get { return instance; } set { instance = value; } }

    public IObjectPool<GameObject> Pool { get; private set; }

    public int Capacity = 20;
    public int maxPoolSize = 15;
    public GameObject cube; // 프리팹 

    private void Awake()
    {
        if(instance ==null)
        {
            instance = this;
        }
        else
        {
            Destroy(instance.gameObject);
        }

        Init();
    }

    private void Init()
    {

    }

    


}
