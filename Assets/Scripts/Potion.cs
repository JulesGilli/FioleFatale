using UnityEngine;

public class Potion : MonoBehaviour
{
    public Recette recette;
    public Flaque flaquePrefab;
    public Bombe bombePrefab;
    public Onde ondePrefab;

    Transform corps;
    Vector3 vel;
    float timerFlaque, timerBoum;
    float distance;

    void Start()
    {
        corps = Instantiate(recette.modele, transform).transform;
        timerBoum = recette.explosion;
    }

    void Update()
    {
        if (Jeu.instance.etat != Jeu.Etat.Partie) return;
        float rayon = recette.rayon;

        //transform.position = Jeu.instance.Souris();
        Vector3 d = Jeu.instance.Souris() - transform.position;
        Vector3 voulu = Vector3.ClampMagnitude(d * 2, 1) * recette.vitesse;
        vel = Vector3.Lerp(vel, voulu, (recette.roule ? 3 : 5) * Time.deltaTime);
        Vector3 avant = transform.position;
        transform.position = Village.instance.Evite(transform.position + vel * Time.deltaTime, rayon * .5f);

        if (recette.roule) Rouler(transform.position - avant);
        else Rebondir();

        Jeu.instance.foule.Touche(transform.position, rayon, recette);
        float degats = recette.casse;
        if (recette.roule) degats *= Mathf.Clamp(vel.magnitude / recette.vitesse, .5f, 1);
        Village.instance.Frapper(transform.position, rayon * .5f + .1f, degats * Time.deltaTime);
        // si elle tape un mur elle perd son elan
        if (recette.roule && Time.deltaTime > 0) vel = Vector3.Lerp(vel, (transform.position - avant) / Time.deltaTime, 10 * Time.deltaTime);

        if (recette.flaque > 0) Flaques();
        if (recette.explosion > 0) Volcan();
        Traces();
    }

    void Rebondir()
    {
        float s = 1 + Mathf.Sin(Time.time * 9) * .08f;
        float r = recette.rayon;
        corps.localScale = new Vector3(r / s, r * s, r / s);
        corps.localRotation = Quaternion.Euler(vel.z * 1.5f, -vel.x * 5, -vel.x);
    }

    void Rouler(Vector3 pas)
    {
        float r = recette.rayon;
        corps.localPosition = Vector3.up * r;
        corps.localScale = Vector3.one * r;
        corps.Rotate(new Vector3(pas.z, 0, -pas.x), pas.magnitude / r * Mathf.Rad2Deg, Space.World);
    }

    void Traces()
    {
        distance += vel.magnitude * Time.deltaTime;
        if (distance < .7f) return;
        distance = 0;
        Vector3 p = transform.position + Vector3.up * .3f + Random.insideUnitSphere * recette.rayon * .5f;
        if (recette.roule) FX.Fumee(p, new Color(.82f, .75f, .62f), 1, .4f);
        else FX.Eclats(p, recette.couleur, 1, 2.5f);
    }

    void Flaques()
    {
        timerFlaque -= Time.deltaTime;
        if (timerFlaque > 0) return;
        timerFlaque = .3f;
        // hauteur random sinon ça clignote quand elles se superposent
        Vector3 p = transform.position + Vector3.up * Random.Range(.02f, .06f);
        Flaque f = Instantiate(flaquePrefab, p, Quaternion.Euler(90, Random.Range(0, 360), 0));
        f.recette = recette;
    }

    void Volcan()
    {
        timerBoum -= Time.deltaTime;
        if (timerBoum > 0) return;
        timerBoum = recette.explosion;
        SFX.Play("feu");
        for (int i = 0; i < 5; i++)
        {
            Vector2 r = Random.insideUnitCircle.normalized * Random.Range(2f, 4.5f);
            Bombe b = Instantiate(bombePrefab, transform.position + Vector3.up * recette.rayon * 1.4f, Quaternion.identity);
            b.vel = new Vector3(r.x, Random.Range(7f, 10f), r.y);
        }
    }

    public void Explosion(Vector3 p, float rayon)
    {
        Onde o = Instantiate(ondePrefab, p + Vector3.up * .12f, ondePrefab.transform.rotation);
        o.rayon = rayon;
        FX.Fumee(p + Vector3.up * .4f, new Color(1, .72f, .4f), (int)(rayon * 5), rayon * .6f);
        FX.Eclats(p + Vector3.up * .4f, new Color(1, .55f, .15f), (int)(rayon * 5), 3 + rayon);
        SFX.Play("boum");
        Jeu.instance.foule.Touche(p, rayon, recette);
        Village.instance.Frapper(p, rayon * .5f, rayon * 2);
    }

    // le gros boum de la fin
    public void Eclate()
    {
        corps.gameObject.SetActive(false);
        Explosion(transform.position, recette.derniere ? 11 : 5);
    }
}
