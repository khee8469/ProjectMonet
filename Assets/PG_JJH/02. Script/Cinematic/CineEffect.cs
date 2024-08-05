using UnityEngine;
using UnityEngine.Rendering.Universal;

public class CineEffectController : MonoBehaviour
{
    // 시네머신 적용되는 씬에서 urp render features 의 effect 켜주기.

    [Tooltip("effect 셰이더 적용을 위한 render data")]
    [SerializeField] private UniversalRendererData data;

    [Tooltip("이펙트 셰이더 features 이름")]
    [SerializeField] private const string NAME = "FullScreenPassRendererFeature";

    // 시네마틱 씬에서는 해당 파일을 켜주기 
    // 아니 그런데 speed prefab이랑 어떤 관계인지는 정확히 모르겠는데
    // on off 가 일정치가 않아서.. 그냥 코드로 제어해줘야 할듯함.
    // 이펙트 나오는 구간동안 active 해주고...
    // 이펙트 나오는 구간 끝나면 false 해주고... 
    private void Start()
    {
        if (data != null)
        {
            foreach (var feature in data.rendererFeatures)
            {
                if (feature.name == NAME)
                {
                    feature.SetActive(true);
                }
            }
        }
    }
    // 나갈 때 무조건 꺼줘야함.
    private void OnDisable()
    {
        if (data != null)
        {
            foreach (var feature in data.rendererFeatures)
            {
                if (feature.name == NAME)
                {
                    feature.SetActive(false);
                }
            }
        }
    }

    private void OnDestroy()
    {
        if (data != null)
        {
            foreach (var feature in data.rendererFeatures)
            {
                if (feature.name == NAME)
                {
                    feature.SetActive(false);
                }
            }
        }
    }

    // 혹은 타임라인 종료시에 발동할 이벤트에 같이 넣어서 그 때 한 번에 처리 하는 방법

    public void TimeLineEndEvent()
    {
        
    }

}
