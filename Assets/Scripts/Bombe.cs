using UnityEngine;

public class Bombe : MonoBehaviour
{
    public float rayon = 2.6f;
    [HideInInspector] public Vector3 vel;

    void Update()
    {
        if (Jeu.instance.etat != Jeu.Etat.Partie)
        {
            Destroy(gameObject);
            return;
        }
        vel.y -= 18 * Time.deltaTime;
        transform.position += vel * Time.deltaTime;
        if (transform.position.y > 0) return;

        Vector3 p = transform.position;
        p.y = 0;
        Jeu.instance.potion.Explosion(p, rayon);
        Destroy(gameObject);
    }
}
