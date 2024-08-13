using JJH;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace JJH
{
    public class Pooling : MonoBehaviour
    {
        [Tooltip("풀링 할 라인렌더러 프리팹")]
        [SerializeField]
        private PooledObject lineRenderer;

        //  pen에서 가져다 쓸 프로퍼티 
        public PooledObject LineRenderer { get { return lineRenderer; } }

        [Tooltip("생성 갯수 size , capacity")]
        [SerializeField] private int count = 30;

        // 풀 등록 
        private void Start()
        {
            if (lineRenderer != null)
            {
                Manager.Pool.CreatePool(lineRenderer, count, count);
            }
        }


        // 풀 생성 ( 가져오기 )
        public void LineSpawn()
        {
            Manager.Pool.GetPool(lineRenderer, transform.position, Quaternion.identity);
        }

        // 풀 돌려주기 
        public void ReleasePool()
        {
            lineRenderer.Release();
        }


    }

}
