using Jc;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class ClockPuzzle : InteractObject, IPuzzleable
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
    private MeshRenderer clearPoint;


    [Header("시계 작동용")]
    private const float ClockDegrees = 360;
    private const int MinutesInHour = 60;
    private const int HoursInDay = 12;

    private const float MinutesToDegrees = ClockDegrees / MinutesInHour;
    private const float HoursToDegrees = ClockDegrees / HoursInDay;


    [Header("시계 바늘")]
    [SerializeField] private Transform pointerHours;
    [SerializeField] private Transform pointerMinutes;

    [Header("시작 시간 세팅")]
    [Range(0, 11)]
    [SerializeField] private int hour;
    [Range(0, 59)]
    [SerializeField] private int minute;
    [Header("클리어 시간 세팅")]
    [Range(0, 11)]
    [SerializeField] private float maxHour;
    [Range(0, 11)]
    [SerializeField] private float minHour;


    private float lastMinutesAngle = 0f;
    private float accumulatedMinutesAngle = 0f;
    [SerializeField] private Transform lerpHour;
    [SerializeField] private Transform lerpMinute;
    private Coroutine coroutine;

    protected override void Awake()
    {
        base.Awake();

        if (puzzleManager != null)
            RegistObject(puzzleManager);

    }

    private void Start()
    {
        //바늘 위치 설정
        InitializeClock();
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

        CheckPuzzleCompletion();
    }

    private void InitializeClock()
    {
        float newMinutesAngle = MinutesToDegrees * minute;
        float newHoursAngle = HoursToDegrees * hour + (MinutesToDegrees * (minute / (float)MinutesInHour));

        pointerMinutes.localEulerAngles = new Vector3(0f, 0f, newMinutesAngle);
        pointerHours.localEulerAngles = new Vector3(0f, 0f, newHoursAngle);
    }


    IEnumerator ClockHandSetting()
    {
        while (true)
        {
            float currentMinutesAngle = pointerMinutes.localEulerAngles.z;
            float angleDifference = Mathf.DeltaAngle(lastMinutesAngle, currentMinutesAngle);

            accumulatedMinutesAngle += angleDifference;
            lastMinutesAngle = currentMinutesAngle;

            minute = Mathf.FloorToInt((accumulatedMinutesAngle / MinutesToDegrees) % MinutesInHour);
            hour = Mathf.FloorToInt((accumulatedMinutesAngle / (MinutesToDegrees * MinutesInHour)) % HoursInDay);

            if (minute < 0)
            {
                minute += MinutesInHour;
                hour = (hour <= 0) ? HoursInDay - 1 : hour - 1;
            }
            
            float newHoursAngle = HoursToDegrees * accumulatedMinutesAngle / (MinutesToDegrees * MinutesInHour);
            pointerHours.localEulerAngles = new Vector3(0f, 0f, newHoursAngle);
            
            yield return null;
        }
    }


    //퍼즐클리어 확인
    private void CheckPuzzleCompletion()
    {
        float hoursAngle = pointerHours.localEulerAngles.z;
        float normalizedHoursAngle = (hoursAngle < 0) ? hoursAngle + ClockDegrees : hoursAngle;

        float lowerBound = HoursToDegrees * minHour;
        float upperBound = HoursToDegrees * maxHour;
        if (normalizedHoursAngle >= lowerBound && normalizedHoursAngle <= upperBound)
        {
            Debug.Log("클리어");
            UpdatePuzzleManager(puzzleManager, puzzleIndex);
            StartCoroutine(ClearLerp());
        }

        
    }

    IEnumerator ClearLerp()
    {
        float rate = 0f;
        Quaternion startHourRot = pointerHours.rotation;
        Quaternion endHourRot = lerpHour.rotation;

        Quaternion startMinuteRot = pointerMinutes.rotation;
        Quaternion endMinuteRot = lerpMinute.rotation;

        while (rate < 1f)
        {
            rate += Time.deltaTime / trackingTime;
            pointerMinutes.rotation = Quaternion.Lerp(startMinuteRot, endMinuteRot, rate);
            pointerHours.rotation = Quaternion.Lerp(startHourRot, endHourRot, rate);

            yield return null;
        }

        //완성이미지 활성화
        //clearPoint.enabled = true;
        // 퍼즐매니저 업데이트
        UpdatePuzzleManager(puzzleManager, puzzleIndex);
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
        if (triggerCollider != null)
            triggerCollider.enabled = true;
    }

    public void DisActiveSetting()
    {
        if (triggerCollider != null)
            triggerCollider.enabled = false;
    }

    public void CompleteSetting()
    {
        //MeshRenderer 키기
        if(clearPoint != null)
        {
            //clearPoint.enabled = true;
        }
            
        StartCoroutine(ClearLerp());
    }
}
