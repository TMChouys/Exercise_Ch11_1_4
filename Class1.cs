using System;

public class MyTime
{
    private int Hour;
    private int Minute;
    private int Second;
    public MyTime(int h, int m, int s)
    {// 建構子(1)
        Hour = h;
        Minute = m;
        Second = s;
    }
    public MyTime(int h, int m)
    {// 建構子(2)
        Hour = h;
        Minute = m;
        Second = 0;
    }
    public string GetTime()
    {// 物件方法: 取得時間字串

        string str;
        str = Hour + "/" + Minute + "/" + Second;
        return str;
    }
}

