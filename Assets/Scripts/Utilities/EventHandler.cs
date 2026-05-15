using System;
using UnityEngine;

public static class EventHandler
{
    public static event Action<int> GameMinuteEvent;
    public static void CallGameMinuteEvent(int minutes)
    {
        GameMinuteEvent?.Invoke(minutes);
    }
    public static event Action<int> GameHourEvent;
    public static void CallGameHourEvent(int hour)
    {
        GameHourEvent?.Invoke(hour);
    }
    public static event Action<int,int> GameDateEvent;
    public static void CallGameDateEvent(int day,int month)
    {
        GameDateEvent?.Invoke(day,month);
    }
    public static event Action<GameSeasons> GameSeasonEvent;
    public static void CallGameSeasonEvent(GameSeasons season)
    {
        GameSeasonEvent?.Invoke(season);
    }
}