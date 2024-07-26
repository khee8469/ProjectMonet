using System.Collections;
using UnityEngine;

namespace Jc
{
    public class PictureBookPuzzleManager : PaintRewardPuzzle
    {
        [SerializeField]
        private PictureBook book;

        private Coroutine successRoutine;

        public override void OnClearPuzzle()
        {
            base.OnClearPuzzle();

            successRoutine = StartCoroutine(SuccessRoutine());
        }

        IEnumerator SuccessRoutine()
        {
            yield return new WaitForSeconds(3.5f);
            book.CurrentDepth.gameObject.SetActive(false);
            book.Anim.SetBool(book.id_Success, true);
        }
    }
}
