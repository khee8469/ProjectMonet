using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Toast : MonoBehaviour
{
    [Header("버튼 애니 텍스트 프리펩")]
    [SerializeField]
    private GameObject textButtonPrefab;
    [Header("이젤 애니 텍스트 프리펩")]
    [SerializeField]
    private GameObject textEaselPrefab;
    [Header("아이템 획득 텍스트 부모")]
    [SerializeField]
    public RectTransform notificationsPanel;


    // 새로운 알림 메시지 추가
    public void AddNotification(string itemName)
    {
        GameObject newText = new GameObject();
        if (itemName == "물감")
        {
            newText = Instantiate(textEaselPrefab, notificationsPanel);
            newText.GetComponentInChildren<TextMeshProUGUI>().text = $"\n<color=#ffe66b>[{itemName}]</color>을/를 \n<color=#FFFFFF>‘로비 이젤 하단’에</color> " +
            $"<color=#ffe66b>획득</color> <color=#FFFFFF>하였습니다</color>.\n\n <size=24>         로비의 캔버스 이젤 우측          클릭";
        }
        else
        {
            newText = Instantiate(textButtonPrefab, notificationsPanel);
            newText.GetComponentInChildren<TextMeshProUGUI>().text = $"\n<color=#ffe66b>[{itemName}]</color>을/를 \n<color=#FFFFFF>‘인벤토리’에</color> " +
            $"<color=#ffe66b>획득</color> <color=#FFFFFF>하였습니다</color>.\n\n <size=24>                      컨트롤러의          버튼 클릭";
        }

        newText.transform.localScale = Vector3.one;

        StartCoroutine(ToastCorutine(newText));
    }



    IEnumerator ToastCorutine(GameObject text)
    {
        yield return new WaitForSeconds(10);
        Manager.UI.currentToast = null;
        Destroy(gameObject);
    }
}
