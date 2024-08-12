using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Experimental.GlobalIllumination;
using UnityEngine.XR.Interaction.Toolkit;

namespace Jc
{
    // 스테이지 1-3 퍼즐 조각상 오브젝트
    public class StatueObject : InteractObject
    {
        private const int FallSFX = DataID.PUZZLE_SFX + 8;
        private const int CollisionSFX = DataID.PUZZLE_SFX + 9;

        [Header("활성화 이벤트")]
        [SerializeField]
        private Light spotLight;
        [SerializeField]
        private Rigidbody rigid;
        [SerializeField]
        private BoxCollider col;
        [SerializeField]
        private float maxIntensity;
        [SerializeField]
        private float enableRoutineTime;

        public bool isInit = true;
        private bool playOnce = false;

        [SerializeField]
        private Transform startTransform;

        [Header("밸런싱")]
        [SerializeField]
        private Vector3 originPos;
        [SerializeField]
        private Quaternion originRot;

        private Coroutine enableRoutine;
        protected override void Awake()
        {
            base.Awake();
            StartCoroutine(Extension.ActionDelay(1.5f, () => isInit = false));
        }

        protected void Start()
        {
            gameObject.SetActive(false);
        }

        // 시작 루틴 종료
        public void StopRoutine()
        {
            rigid.velocity = Vector3.zero;
            col.enabled = false;
            transform.position = startTransform.position;
            rigid.useGravity = false;
        }

        IEnumerator EnableRoutine()
        {
            rigid.useGravity = false;
            col.enabled = false;

            // 초기세팅
            float rate = 0f;
            Vector3 startPos = transform.position;
            Vector3 endPos = startTransform.position;
            Vector3 startScale = Vector3.one * 2;
            Vector3 endScale = Vector3.one;

            while (rate < 1f)
            {
                rate += Time.deltaTime / enableRoutineTime;
                transform.Rotate(Vector3.up, 2f);
                transform.position = Vector3.Lerp(startPos, endPos, rate);
                transform.localScale = Vector3.Lerp(startScale, endScale, rate);
                spotLight.intensity = Mathf.Lerp(maxIntensity, 0f, rate);
                yield return null;
            }

            col.enabled = true;
            spotLight.enabled = false;
            transform.position = endPos;
            rigid.useGravity = true;
            enableRoutine = null;
            yield return null;
        }
        protected override void OnSelectEntered(SelectEnterEventArgs args)
        {
            base.OnSelectEntered(args);
            transform.rotation = originRot;
        }
        private void OnCollisionEnter(Collision collision)
        {
            if (!isInit)
            {
                // 최초 사운드
                if (!playOnce)
                { 
                    Manager.Sound.PlaySFX(FallSFX);
                    playOnce = true;
                }
                // 이후 충돌 사운드
                else
                    Manager.Sound.PlaySFX(CollisionSFX);

                originPos = transform.position;
                originRot = transform.rotation;
            }
        }

        protected override void ForceDettach()
        {
            base.ForceDettach();

            rigid.velocity = Vector3.zero;
            transform.position = originPos;
            transform.rotation = originRot;
        }

        private void OnTriggerExit(Collider other)
        {
            if (Manager.Layer.puzzleLM.Contain(other.gameObject.layer))
            {
                ForceDettach();
            }
        }
    }
}
