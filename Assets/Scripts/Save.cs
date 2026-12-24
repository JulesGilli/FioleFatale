using UnityEngine;

public static class Save
{
    public static int Or
    {
        get { return PlayerPrefs.GetInt("or"); }
        set { PlayerPrefs.SetInt("or", value); }
    }

    public static int Sablier
    {
        get { return PlayerPrefs.GetInt("sablier"); }
        set { PlayerPrefs.SetInt("sablier", value); }
    }

    public static int Foule
    {
        get { return PlayerPrefs.GetInt("foule"); }
        set { PlayerPrefs.SetInt("foule", value); }
    }

    // -1 si la potion a jamais été testée
    public static int Record(Recette r)
    {
        return PlayerPrefs.GetInt("record_" + r.name, -1);
    }

    public static void SetRecord(Recette r, int score)
    {
        PlayerPrefs.SetInt("record_" + r.name, score);
    }
}
