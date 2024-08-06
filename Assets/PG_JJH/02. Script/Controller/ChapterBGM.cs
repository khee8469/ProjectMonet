using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChapterBGM : MonoBehaviour
{
    // ID값으로 매핑해두고 각 챕터마다 해당되는 ID에 대한 BGM이 재생된다.

    [SerializeField] private int bgmID;

    private void Start()
    {
        Manager.Sound.PlayBGM(bgmID);
    }
}
