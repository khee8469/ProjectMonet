using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Jc
{
    public class PuzzleDoor : MonoBehaviour, IPuzzleable
    {
        [SerializeField]
        private PuzzleManager puzzle;
        [SerializeField]
        private float openTime;

        private bool isOpened = false;

        [SerializeField]
        private Vector3 openRot;
        private Vector3 closeRot;

        private Coroutine openRoutine;

        private void Awake()
        {
            closeRot = transform.localEulerAngles;
            RegistObject(puzzle);
        }

        public void ActiveSetting()
        {
            isOpened = true;
            openRoutine = StartCoroutine(OpenRoutine());
        }

        public void CompleteSetting()
        {
            if (isOpened == false)
            {
                transform.localEulerAngles = openRot;
                isOpened = true;
            }
        }

        public void DisActiveSetting(){ }

        public void RegistObject(PuzzleManager puzzle)
        {
            puzzle.puzzleObjects.Add(this);
        }

        public void UpdatePuzzleManager(PuzzleManager puzzle, int index = -1){ }
        
        IEnumerator OpenRoutine()
        {
            float rate = 0f;
            while(rate < 1f)
            {
                transform.localEulerAngles = Vector3.Lerp(closeRot, openRot, rate);
                rate += Time.deltaTime / openTime;
                yield return null;
            }
            transform.localEulerAngles = openRot;
        }
    }
}
