using UnityEngine;

public class Potion : MonoBehaviour
{
    public Transform corps;
    public Recette recette;
    public Flaque flaquePrefab;
    public Onde ondePrefab;

    Vector3 vel;
    float timerFlaque, timerBoum;

    void Start()
    {
        corps.GetComponent<Renderer>().material.color = recette.couleur;
        timerBoum = recette.explosion;
    }

    void Update()
    {
        if (Jeu.instance.etat != Jeu.Etat.Partie) return;
        float rayon = recette.rayon;

        //transform.position = Jeu.instance.Souris();
        Vector3 d = Jeu.instance.Souris() - transform.position;
        Vector3 voulu = Vector3.ClampMagnitude(d * 2, 1) * recette.vitesse;
        vel = Vector3.Lerp(vel, voulu, 5 * Time.deltaTime);
        transform.position = Village.instance.Evite(transform.position + vel * Time.deltaTime, rayon * .5f);

        // petit rebond
        float s = 1 + Mathf.Sin(Time.time * 9) * .08f;
        corps.localScale = new Vector3(rayon * 2 / s, rayon * 1.4f * s, rayon * 2 / s);
        corps.localPosition = Vector3.up * rayon * .55f;

        Jeu.instance.foule.Touche(transform.position, rayon, recette);
        Village.instance.Frapper(transform.position, rayon * .5f + .1f, recette.casse * Time.deltaTime);

        if (recette.flaque > 0) Flaques();
        if (recette.explosion > 0)
        {
            timerBoum -= Time.deltaTime;
            if (timerBoum < 0)
            {
                timerBoum = recette.explosion;
                Explosion(transform.position, 4);
            }
        }
    }

    void Flaques()
    {
        timerFlaque -= Time.deltaTime;
        if (timerFlaque > 0) return;
        timerFlaque = .3f;
        // hauteur random sinon ça clignote quand elles se superposent
        Vector3 p = transform.position + Vector3.up * Random.Range(.02f, .06f);
        Flaque f = Instantiate(flaquePrefab, p, flaquePrefab.transform.rotation);
        f.recette = recette;
    }

    void Explosion(Vector3 p, float rayon)
    {
        Onde o = Instantiate(ondePrefab, p + Vector3.up * .12f, ondePrefab.transform.rotation);
        o.rayon = rayon;
        SFX.Play("boum");
        Jeu.instance.foule.Touche(p, rayon, recette);
        Village.instance.Frapper(p, rayon * .5f, rayon * 2);
    }
}
