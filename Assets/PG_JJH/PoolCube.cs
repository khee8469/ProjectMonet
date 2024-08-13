using UnityEngine;

public class PoolCube : MonoBehaviour
{
    // 풀링할 오브젝트인 큐브 프리팹에 달아줄 스크립트

    private void OnEnable()
    {
        Debug.Log("Pool Cube OnEnable");
    }

    private void OnDisable()
    {
        Debug.Log("Pool Cube Disable");
    }
}
