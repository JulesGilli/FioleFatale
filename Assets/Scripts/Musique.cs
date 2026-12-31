using UnityEngine;

public class Musique : MonoBehaviour
{
    public AudioSource calme, danse;
    public float volumeCalme = .4f, volumeDanse = .3f;

    void Update()
    {
        Jeu.Etat e = Jeu.instance.etat;
        bool action = e == Jeu.Etat.Chute || e == Jeu.Etat.Partie || e == Jeu.Etat.Bouquet;
        float v = (action ? 1.2f : .3f) * Time.deltaTime;
        calme.volume = Mathf.MoveTowards(calme.volume, action ? 0 : volumeCalme, v);
        danse.volume = Mathf.MoveTowards(danse.volume, action ? volumeDanse : 0, v);

        // relance la danse du debut a chaque partie
        if (e == Jeu.Etat.Chute && !danse.isPlaying) danse.Play();
        if (danse.volume == 0 && !action) danse.Stop();
    }
}
