using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

namespace Jc
{
    // 스테이지 1-3 퍼즐 조각상 소켓
    public class StatueSocket : CustomSocket, IPuzzleable
    {
        private const int SuccessSFX = DataID.PUZZLE_SFX + 10;
        private const int OpenWindowSFX = DataID.PUZZLE_SFX + 11;
        private const int OpenWindowLinkedSFX = DataID.PUZZLE_SFX + 12;

        [SerializeField]
        private PuzzleManager puzzle;

        [Header("전용 조각상")]
        [SerializeField]
        private StatueObject statue;

        [SerializeField]
        private GameObject[] roofObs;

        protected override void Awake()
        {
            base.Awake();
            RegistObject(puzzle);
        }

        private void ActiveEvent()
        {
            foreach (GameObject go in roofObs)
                Destroy(go);

            puzzle.OnClearPuzzle();
        }

        public override bool CanHover(IXRHoverInteractable interactable)
        {
            // 조각상 오브젝트가 아닐 경우
            if (interactable is not StatueObject)
                return false;

            return base.CanHover(interactable);
        }
        public override bool CanSelect(IXRSelectInteractable interactable)
        {
            // 조각상 오브젝트가 아닐 경우
            if (interactable is not StatueObject)
                return false;

            return base.CanSelect(interactable);
        }
        protected override void OnSelectEntered(SelectEnterEventArgs args)
        {
            base.OnSelectEntered(args);

            StatueObject ob = args.interactableObject as StatueObject;
            if (ob == null) return;
            if (ob != statue) return;

            ob.transform.position = attachTransform.position;
            ob.transform.rotation = attachTransform.rotation;
            ob.col.enabled = false;
            ob.GetComponent<Rigidbody>().isKinematic = true;


            // 조각상이 끼워진 경우 이벤트 발생
            ActiveEvent();

            Manager.Sound.PlaySFX(SuccessSFX);
            StartCoroutine(Extension.ActionDelay(1f, () => Manager.Sound.PlaySFX(OpenWindowSFX)));
            StartCoroutine(Extension.ActionDelay(1f, () => Manager.Sound.PlaySFX(OpenWindowLinkedSFX)));
        }

        public void RegistObject(PuzzleManager puzzle)
        {
            puzzle.puzzleObjects.Add(this);
        }

        public void UpdatePuzzleManager(PuzzleManager puzzle, int index)
        {
            return;
        }

        public void ActiveSetting()
        {
            Debug.Log("조각상 액티브 세팅");
            statue.gameObject.SetActive(true);
        }

        public void DisActiveSetting()
        {
            statue.gameObject.SetActive(false);
        }

        public void CompleteSetting()
        {
            statue.gameObject.SetActive(true);
            if(statue.col != null)
                statue.col.enabled = false;
            statue.StopRoutine();
            statue.transform.position = attachTransform.position;
            statue.transform.rotation = attachTransform.rotation;
            statue.GetComponent<Rigidbody>().isKinematic = true;

            // 조각상이 끼워진 경우 이벤트 발생
            ActiveEvent();
        }
    }
}
