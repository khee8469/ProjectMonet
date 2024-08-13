using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

namespace Jc
{
    // 스테이지 1-4 태양 오브젝트
    public class SunObject : ResizingObject
    {
        private const int SelectSFX = DataID.PUZZLE_SFX + 13;

        [Header("태양 오브젝트 컴포넌트")]
        [SerializeField]
        private Light directionalLight;
        [SerializeField]
        private Light pointLight;

        [SerializeField]
        private Rigidbody rigid;

        private float initScale;

        private bool isActive = false;
        private bool isLoaded = false;   // 로딩된 상태인지
        public bool IsLoaded
        {
            get 
            { 
                return isLoaded; 
            }
            set
            {
                isLoaded = value;
                if (isLoaded)
                    directionalLight.intensity = 0f;
            }
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            initScale = transform.localScale.x;
        }

        protected override void OnSelectEntered(SelectEnterEventArgs args)
        {
            base.OnSelectEntered(args);
            Manager.Sound.PlaySFX(SelectSFX);
        }
        protected override void OnSelectExited(SelectExitEventArgs args)
        {
            base.OnSelectExited(args);
            
            if(gameObject.activeSelf)
                rigid.velocity = Vector3.zero;
        }

        protected override IEnumerator ResizeRoutine()
        {
            while(isGrabbed)
            {
                yield return new WaitForSeconds(0.01f);
                Resize();
                SetIntensity();
            }
        }

        private void SetIntensity()
        {
            float rate = transform.localScale.x / initScale;
            pointLight.intensity = Mathf.Clamp(rate, 0f, 1f);
            pointLight.range = Mathf.Lerp(0, 5f, rate);
        }

        public void ActiveObject()
        {
            isActive = true;
            colliders[0].enabled = false;
            StartCoroutine(IntensityRoutine());
        }

        IEnumerator IntensityRoutine()
        {
            float rate = 0f;
            while(rate < 1f)
            {
                rate += Time.deltaTime / 2f;
                pointLight.intensity = Mathf.Lerp(1f, 0.01f, rate);
                yield return null;
            }


            Destroy(gameObject);
            yield return null;
        }

        // 태양이 오두막 밖으로 나간 경우
        private void OnTriggerEnter(Collider other)
        {
            if (isLoaded)
                return;
            if (!Manager.Layer.puzzleLM.Contain(other.gameObject.layer))
                return;

            directionalLight.intensity = 0f;
        }
        // 태양이 오두막 내부에 들어온 경우
        private void OnTriggerExit(Collider other)
        {
            if (isLoaded)
                return;
            if (!Manager.Layer.puzzleLM.Contain(other.gameObject.layer))
                return;
            if (isActive)
                return;

            directionalLight.intensity = 1.0f;
        }
    }
}
