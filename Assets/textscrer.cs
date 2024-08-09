using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class textscrer : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI text;
    [SerializeField]
    private string st;
    private void Start()
    {
        text.text = st;
    }
}
