using UnityEngine;

public class Potion : MonoBehaviour
{
    public float vitesse = 6, rayon = 1.3f;
    public Transform corps;

    Vector3 vel;

    void Update()
    {
        //transform.position = Jeu.instance.Souris();
        Vector3 d = Jeu.instance.Souris() - transform.position;
        Vector3 voulu = Vector3.ClampMagnitude(d * 2, 1) * vitesse;
        vel = Vector3.Lerp(vel, voulu, 5 * Time.deltaTime);
        transform.position = Village.instance.Evite(transform.position + vel * Time.deltaTime, rayon * .5f);

        // petit rebond
        float s = 1 + Mathf.Sin(Time.time * 9) * .08f;
        corps.localScale = new Vector3(rayon * 2 / s, rayon * 1.4f * s, rayon * 2 / s);
        corps.localPosition = Vector3.up * rayon * .55f;

        Jeu.instance.foule.Touche(transform.position, rayon);
    }
}
