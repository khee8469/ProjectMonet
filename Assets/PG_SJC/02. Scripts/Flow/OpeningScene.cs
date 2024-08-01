using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Jc
{
    public class OpeningScene : MonoBehaviour
    {
        [SerializeField]
        private TextMeshProUGUI loadTxt;
        [SerializeField]
        private Slider loadSlider;


        private void Start()
        {
            StartCoroutine(OpeningRoutine());
        }

        IEnumerator OpeningRoutine()
        {
            yield return new WaitForSeconds(0.5f);
            Manager.Scene.LoadScene("Lobby");

        }
    }
}
