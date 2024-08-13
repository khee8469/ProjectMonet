using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Jc
{
    public class ChessManager : PaintRewardPuzzle
    {
        [Header("체스 오브젝트 모음")]
        [SerializeField]
        private List<ChessObject> chessObjects;
        [Header("태양 오브젝트")]
        [SerializeField]
        private GameObject sunObject;

        [SerializeField]
        private StatueObject statueOb;

        private bool isInPlayer = false;

        private bool isLoadPuzzle = true;

        private void Start()
        {
            StartCoroutine(Extension.ActionDelay(0.5f, () => isLoadPuzzle = false));
        }

        public void ResetBoard()
        {
            foreach(ChessObject ob in chessObjects)
            {
                ob.ResetObject();
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!Manager.Layer.playerObjectLM.Contain(other.gameObject.layer))
                return;
            if (isInPlayer) 
                return;
            isInPlayer = true;
            Debug.Log("오두막 진입");

            if (sunObject != null && !sunObject.activeSelf)
                sunObject.SetActive(true);

        }
        private void OnTriggerExit(Collider other)
        {
            if (!Manager.Layer.playerObjectLM.Contain(other.gameObject.layer))
                return;
            if (!isInPlayer)
                return;
            isInPlayer = false;
            Debug.Log("오두막 탈출");

            if (sunObject != null && sunObject.activeSelf)
                sunObject.SetActive(false);
            
            ResetBoard();
        }

        public override void OnClearPuzzle()
        {
            base.OnClearPuzzle();

            if(!isLoadPuzzle)
                StartCoroutine(Extension.ActionDelay(0.5f, () => Manager.Sound.PlaySFX(DataID.PUZZLE_SFX + 8)));
        }
    }
}
