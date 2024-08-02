using Jc;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class Door : XRSocketInteractor
{
    [Header("현재 오브젝트")]

    [Tooltip("키네마틱 끄기용")]
    [SerializeField]
    Rigidbody rb;

    [Tooltip("열쇠 오브젝트 ID")]
    [SerializeField]
    int openKeyID = 1410007;

    [Tooltip("체크할 퍼즐 아이디")]
    [SerializeField]
    int questID = 1510010;


    protected override void OnEnable()
    {
        base.OnEnable();

        if (!Manager.Quest.QuestDic.ContainsKey(questID))
            return;
        //열쇠를 이미 사용했으면
        if (Manager.PlayableData.itemInfoDataDic[openKeyID].isClear)
        {
            //이미 클리어했다면 문을 열기
            if (rb != null) rb.isKinematic = false;
            transform.parent.rotation = Quaternion.Euler(0, 180, 0);
        }
    }

    protected override void OnSelectEntered(SelectEnterEventArgs args)
    {
        base.OnSelectEntered(args);
        
        //맞는 아이템이 아니면 셀렉트 취소
        if (args.interactableObject.transform.GetComponent<ItemObject>().ItemID != openKeyID)
        {
            this.interactionManager.SelectExit(args.interactorObject, args.interactableObject);
        }
        else
        {
            //문열기
            if (rb != null) rb.isKinematic = false;

            args.interactableObject.transform.GetComponent<Collider>().enabled = false;

            //인벤토리에서 열쇠사용완료..
            Manager.Item.UseSuccessItem(openKeyID);
        }
    }
}
