using Jc;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class MiniatureClock : XRSocketInteractor, IPuzzleable
{
    [SerializeField]
    private PuzzleManager puzzleManager;
    [Tooltip("퍼즐 인덱스")]
    [SerializeField]
    private int puzzleIndex;
    [Tooltip("클리어용 아이템 ID")]
    [SerializeField]
    private int itemID;
    [Tooltip("보간 시간")]
    [SerializeField]
    private float trackingTime = 0.5f;
    [Tooltip("충돌확인 콜라이더")]
    [SerializeField]
    private Collider triggerCollider;
    [Tooltip("클리어 활성화 렌더러 위치")]
    [SerializeField]
    private SpriteRenderer clearPoint;




    [Header("시계 작동용")]
    private const float ClockDegrees = 360;

    private const int SecondsInMinute = 60;
    private const int MinutesInHour = 60;
    private const int HoursInDay = 24;
    
    private const float MinutesToDegrees = ClockDegrees / MinutesInHour;
    private const float HoursToDegrees = ClockDegrees / HoursInDay;
    

    private float partOfNextSecond = 0f;

    [Header("시계 바늘")]
    [SerializeField] private Transform pointerHours;
    [SerializeField] private Transform pointerMinutes;

    [Header("시작 시간 세팅")]
    [Range(0, HoursInDay - 1)]
    [SerializeField] private int hour;
    [Range(0, MinutesInHour - 1)]
    [SerializeField] private int minute;

    private float lastMinutesAngle = 0f;
    private float accumulatedMinutesAngle = 0f;

    private Coroutine coroutine;

    protected override void Awake()
    {
        base.Awake();

        if (puzzleManager != null)
            RegistObject(puzzleManager);

    }

    protected override void Start()
    {
        base.Start();
        lastMinutesAngle = pointerMinutes.localEulerAngles.z;
    }


    protected override void OnSelectEntered(SelectEnterEventArgs args)
    {
        base.OnSelectEntered(args);

        if (coroutine != null)
        {
            StopCoroutine(coroutine);
        }
        coroutine = StartCoroutine(ClockHandSetting());
    }

    protected override void OnSelectExited(SelectExitEventArgs args)
    {
        base.OnSelectExited(args);

        if (coroutine != null)
        {
            StopCoroutine(coroutine);
            coroutine = null;
        }

        SaveCurrentTime();
    }

    private void SaveCurrentTime()
    {
        // 현재 각도를 기반으로 시간을 계산
        float minutesAngle = pointerMinutes.localEulerAngles.z;
        minute = (int)(minutesAngle / MinutesToDegrees);

        float hoursAngle = pointerHours.localEulerAngles.z;
        hour = (int)(hoursAngle / HoursToDegrees);

        // 시간 값 조정 (0~23, 0~59 범위)
        hour = (hour < 0) ? hour + HoursInDay : hour % HoursInDay;
        minute = (minute < 0) ? minute + MinutesInHour : minute % MinutesInHour;
    }

    private IEnumerator ClockHandSetting()
    {
        while (true)
        {
            Debug.Log(123);
            float currentMinutesAngle = pointerMinutes.localEulerAngles.z;
            Debug.Log(currentMinutesAngle);
            float angleDifference = Mathf.DeltaAngle(lastMinutesAngle, currentMinutesAngle);

            accumulatedMinutesAngle += angleDifference;
            lastMinutesAngle = currentMinutesAngle;

            minute = (int)((accumulatedMinutesAngle / MinutesToDegrees) % MinutesInHour);
            hour = (int)((accumulatedMinutesAngle / (MinutesToDegrees * MinutesInHour)) % HoursInDay);

            if (minute < 0)
            {
                minute += MinutesInHour;
                hour = (hour <= 0) ? HoursInDay - 1 : hour - 1;
            }

            float newHoursAngle = HoursToDegrees * hour + (MinutesToDegrees * (minute / MinutesInHour));
            pointerHours.localEulerAngles = new Vector3(0f, 0f, -newHoursAngle);

            yield return null;
        }
    }


    public void RegistObject(PuzzleManager puzzle)
    {
        puzzle.puzzleObjects.Add(this);
    }

    public void UpdatePuzzleManager(PuzzleManager puzzle, int index = -1)
    {
        puzzle.UpdateCondition(index);
    }

    public void ActiveSetting()
    {
        triggerCollider.enabled = true;
    }

    public void DisActiveSetting()
    {
        triggerCollider.enabled = false;
    }

    public void CompleteSetting()
    {
        //MeshRenderer 키기
        clearPoint.enabled = true;
        puzzleManager.UpdateCondition(puzzleIndex);
    }
}
