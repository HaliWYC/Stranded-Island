using UnityEngine;

public class TimeManager: Singleton<TimeManager>
{
    public int gameMinutes, gameHours, gameDay, gameMonth;
    public GameSeasons gameSeason;
    public float tikTime;
    public bool gameClockPause;

    private void Awake()
    {
        base.Awake();
        NewGameTime();
    }
    
    private void NewGameTime()
    {
        gameMinutes = 0;
        gameHours = 2;
        gameDay = 1;
        gameMonth = 1;
        gameSeason = GameSeasons.Autumn;
        gameClockPause = false;
    }
    
    public void Update()
    {
        if (gameClockPause) return;
        tikTime += Time.deltaTime;
        if (!(tikTime >= Settings.timePassThreshold)) return;
        tikTime -= Settings.timePassThreshold;
        if (Input.GetKey(KeyCode.T))
        {
            for (var i = 0; i < 60; i++)
            {
                UpdateGameTime();
            }
        }
        UpdateGameTime();
    }
    private void UpdateGameTime()
    {
        gameMinutes += 5;
        //Debug.Log("Minutes: "+ gameMinutes+" Hours: "+ gameHours+" Days: "+ gameDay);
        if (gameMinutes > Settings.minuteHold)
        {
            gameHours++;
            gameMinutes = 0;
            if (gameHours > Settings.hourHold)
            {
                gameDay++;
                gameHours = 0;
                if (gameDay > Settings.dayHold)
                {
                    gameMonth++;
                    gameDay = 1;
                    if (gameMonth > Settings.monthHold)
                    {
                        gameSeason++;
                        gameMonth = 1 + (int)gameSeason * 3;
                        if ((int)gameSeason > Settings.seasonHold)
                        {
                           
                            gameSeason = 0;
                        }
                        EventHandler.CallGameSeasonEvent(gameSeason);
                    }
                }
                EventHandler.CallGameDateEvent(gameDay, gameMonth);
            }
            EventHandler.CallGameHourEvent(gameHours);
        }
        EventHandler.CallGameMinuteEvent(gameMinutes);
    }

    public void AddGameTime(int days, int hours, int minutes)
    {
        gameClockPause = true;
        gameDay += days;
        gameHours += hours;
        gameMinutes += minutes;
        CheckTimeOverflow();
    }

    private void CheckTimeOverflow()
    {
        while (gameMinutes >= Settings.minuteHold)
        {
            gameMinutes -= Settings.minuteHold;
            gameHours += 1;
        }

        while (gameHours >= Settings.hourHold)
        {
            gameHours -= Settings.hourHold;
            gameDay += 1;
        }
        while (gameDay >= Settings.dayHold)
        {
            gameDay -= Settings.dayHold;
            gameMonth += 1;
        }
        while (gameMonth >= Settings.monthHold)
        {
            gameMonth -= Settings.monthHold;
            gameSeason += 1;
        }

        while ((int)gameSeason >= Settings.seasonHold)
        {
            gameSeason -= Settings.seasonHold;
        }
    }
}