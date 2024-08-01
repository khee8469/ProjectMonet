using EPOOutline;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Outlinable))]
public class AlwaysOutLine : MonoBehaviour
{
    [Tooltip("적용 시켜 줄 아웃라인 -> 자동할당 ")]
    [SerializeField]
    public Outlinable myOutline;

    private void Start()
    {
        myOutline = GetComponent<Outlinable>();
        myOutline.ComplexMaskingMode = ComplexMaskingMode.ObstaclesMode;
        myOutline.DrawingMode = OutlinableDrawingMode.Normal;
        myOutline.OutlineLayer = 17; // 사실 크게 의미는 없는듯.
        myOutline.RenderStyle = RenderStyle.FrontBack; // 렌더러 스타일 
        myOutline.BackParameters.Enabled = false;
        myOutline.FrontParameters.BlurShift = 0.3f;
        myOutline.FrontParameters.DilateShift = 0.3f;

        myOutline.FrontParameters.Color = Color.white;
        myOutline.BackParameters.Color = Color.white;

        myOutline.enabled = true; // 항상 켜두기 
    }
}
