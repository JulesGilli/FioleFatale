using UnityEngine;

[System.Serializable]
public class Son
{
    public string nom;
    public AudioClip clip;
    [Range(0, 1)] public float volume = .8f;
}

public class SFX : MonoBehaviour
{
    public Son[] sons;

    static SFX instance;
    AudioSource source;
    float dernierCri;

    void Awake()
    {
        instance = this;
        source = GetComponent<AudioSource>();
    }

    public static void Play(string nom)
    {
        foreach (Son s in instance.sons)
        {
            if (s.nom != nom) continue;
            instance.source.PlayOneShot(s.clip, s.volume);
            return;
        }
        Debug.LogWarning("son introuvable : " + nom);
    }

    public static void Touche()
    {
        Play("choc" + Random.Range(1, 4));
        // pas trop de cris en meme temps sinon c'est l'enfer
        if (Time.time - instance.dernierCri < .25f) return;
        instance.dernierCri = Time.time;
        Play("cri" + Random.Range(1, 4));
    }
}
