using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

namespace Jc
{
    public class BookPage : MonoBehaviour
    {
        [Header("정답 소켓")]
        public Transform socketTransform;

        [Header("페이지 정보")]
        public GameObject pageInfoGroup;

        [Header("일화 텍스트")]
        [SerializeField]
        private TextMeshProUGUI mainText;
        [Header("일화 텍스트 페이드인 시간")]
        [SerializeField]
        private float fadeTime;
        [Header("텍스트 컬러")]
        [SerializeField]
        private Color fadeColor;

        public bool isAssigned = false;
        private bool isSuccess = false;

        private Coroutine successRoutine;

        public bool IsSuccess 
        { 
            get { return isSuccess; }  
            set 
            {
                isSuccess = value;
                if (value)
                    successRoutine = StartCoroutine(SuccessRoutine());
            } 
        }

        private void Start()
        {
            gameObject.SetActive(false);
        }

        private void OnEnable()
        {
            pageInfoGroup.SetActive(true);
        }
        private void OnDisable()
        {
            pageInfoGroup.SetActive(false);
            if(successRoutine != null)
            {
                StopCoroutine(successRoutine);
                successRoutine = null;
                mainText.color = fadeColor;
            }
        }

        IEnumerator SuccessRoutine()
        {
            float rate = 0f;
            Color startColor = new Color(0, 0, 0, 0);
            Color endColor = fadeColor;
            while(rate < 1f)
            {
                mainText.color = Color.Lerp(startColor, endColor, rate);
                rate += Time.deltaTime / fadeTime;
                yield return null;
            }
            mainText.color = endColor;
            successRoutine = null;
            yield return null;
        }
    }
}
