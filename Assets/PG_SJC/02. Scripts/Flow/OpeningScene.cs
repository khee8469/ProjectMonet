using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Jc
{
    public class OpeningScene : MonoBehaviour
    {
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
