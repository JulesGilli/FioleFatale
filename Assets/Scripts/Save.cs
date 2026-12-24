using UnityEngine;

public static class Save
{
    public static int Or
    {
        get { return PlayerPrefs.GetInt("or"); }
        set { PlayerPrefs.SetInt("or", value); }
    }
}
