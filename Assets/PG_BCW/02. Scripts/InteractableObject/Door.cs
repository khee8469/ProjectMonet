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

    [Tooltip("잠김 사운드")]
    [SerializeField]
    int failedSoundID = 5300001;
    [Tooltip("잠금 해제 사운드")]
    [SerializeField]
    int successSoundID = 5300002;
    [Tooltip("문 열림 사운드")]
    [SerializeField]
    int openSoundID = 5300003;

    [Tooltip("문 열리는 시간")]
    [SerializeField]
    float openSpeed = 3;

    protected override void OnEnable()
    {
        base.OnEnable();
        StartCoroutine(OpenDoor());
        if (!Manager.Quest.QuestDic.ContainsKey(questID))
            return;
        //열쇠를 이미 사용했으면
        if (Manager.PlayableData.itemInfoDataDic[openKeyID].isClear)
        {
            //이미 클리어했다면 문을 열기
            if (rb != null) rb.isKinematic = false;
            transform.parent.rotation = Quaternion.Euler(0, 200, 0);
        }
    }

    protected override void OnSelectEntered(SelectEnterEventArgs args)
    {
        base.OnSelectEntered(args);
        
        //맞는 아이템이 아니면 셀렉트 취소
        if (args.interactableObject.transform.GetComponent<ItemObject>().ItemID != openKeyID)
        {
            this.interactionManager.SelectExit(args.interactorObject, args.interactableObject);

            //실패 사운드
            Manager.Sound.PlaySFX(failedSoundID);
        }
        else
        {
            //문열기
            if (rb != null) rb.isKinematic = false;

            args.interactableObject.transform.GetComponent<Collider>().enabled = false;

            //인벤토리에서 열쇠사용완료..
            Manager.Item.UseSuccessItem(openKeyID);

            //사운드 출력
            Manager.Sound.PlaySFX(successSoundID);
            //자동 문열림
            StartCoroutine(OpenDoor());
        }
    }

    IEnumerator OpenDoor()
    {
        yield return new WaitForSeconds(1F);

        //사운드
        Manager.Sound.PlaySFX(openSoundID);

        float rate = 0f;

        Quaternion startRot = Quaternion.Euler(0, 90, 0);
        Quaternion endRot = Quaternion.Euler(0, 200, 0);

        while(rate < 1f)
        {
            rate += Time.deltaTime / openSpeed;
            transform.parent.localRotation = Quaternion.Lerp(startRot, endRot, rate);
            yield return null;
        }
    }
}
