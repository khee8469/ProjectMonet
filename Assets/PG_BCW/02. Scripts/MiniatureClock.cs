using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MiniatureClock : MonoBehaviour
{
    private const float SecondsInMinute = 60;
    private const float MinutesInHour = 60;
    private const float HoursInDay = 24;
    private const float ClockDegrees = 360F;
    private const float HoursToDegrees = ClockDegrees / HoursInDay;
    private const float MinutesToDegrees = ClockDegrees / MinutesInHour;
    private const float SecondsToDegrees = ClockDegrees / SecondsInMinute;

    private float partOfNextSecond = 0f;

    [Header("시계 바늘")]
    [SerializeField] private Transform pointerHours;
    [SerializeField] private Transform pointerMinutes;
    [SerializeField] private Transform pointerSeconds;
    [Header("시작 시간 세팅")]
    [Range(0, HoursInDay - 1)]
    [SerializeField] private sbyte hour = 0;
    [Range(0, MinutesInHour - 1)]
    [SerializeField] private sbyte minute = 0;
    [Range(0, SecondsInMinute - 1)]
    [SerializeField] private sbyte second = 0;


    private void Start()
    {
        partOfNextSecond = 0f;
    }

    private void Update()
    {
        MoveClockPointers();
        CalculatePositiveTime();
    }

    //바늘 회전값
    private void MoveClockPointers()
    {
        float newSecondsAngle = SecondsToDegrees * second;

        float newMinutesAngleMinutesPart = MinutesToDegrees * minute;
        float newMinutesAngle = newMinutesAngleMinutesPart;


        float newHoursAngleHoursPart = HoursToDegrees * hour;
        float newHoursAngleMinutesPart = ClockDegrees / (MinutesInHour * HoursInDay) * minute;
        float newHoursAngle = newHoursAngleHoursPart + newHoursAngleMinutesPart;

        pointerSeconds.localEulerAngles = new Vector3(0f, 0f, newSecondsAngle);
        pointerMinutes.localEulerAngles = new Vector3(0f, 0f, newMinutesAngle);
        pointerHours.localEulerAngles = new Vector3(0f, 0f, newHoursAngle);
    }

    //실시간 시간 흐름
    private void CalculatePositiveTime()
    {
        partOfNextSecond += Time.deltaTime;

        if (partOfNextSecond < 1.0f)
        {
            return;
        }
        partOfNextSecond -= 1.0f;
        second++;

        if (second < SecondsInMinute)
        {
            return;
        }
        second = 0;
        minute++;

        if (minute < MinutesInHour)
        {
            return;
        }
        minute = 0;
        hour++;

        if (hour < HoursInDay)
        {
            return;
        }
        hour = 0;
    }
}
