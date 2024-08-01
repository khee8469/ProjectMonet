using UnityEngine;

namespace Jc
{
    public class PaintRewardPuzzle : PuzzleManager
    {
        [Header("활성화 할 페인트 아이템 ID")]
        [SerializeField]
        private int paintItemID;

        public override void OnClearPuzzle()
        {
            base.OnClearPuzzle();

            // 아이템 획득
            Manager.Item.GetItem(paintItemID, false);

            if (initSetting)
            {
                //보상아이템 토스트 텍스트 출력
                string itemName = Manager.Item.ItemDataDic[paintItemID].itemName;
                Manager.UI.OpenToast(itemName);
            }
        }
    }
}