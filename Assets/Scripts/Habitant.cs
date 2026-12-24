using UnityEngine;

public class Habitant : MonoBehaviour
{
    public float vitesse = 1.6f;
    public float vitesseFuite = 3.6f;
    public Transform jambeG, jambeD;

    [HideInInspector] public bool mort;
    [HideInInspector] public float poison;

    Vector3 but;
    Vector3 vel;
    float tour, peur;
    float pas;

    void Start()
    {
        pas = Random.value * 10;
        NouveauBut();
    }

    void NouveauBut()
    {
        but = Village.PointAuHasard();
    }

    void Update()
    {
        if (mort)
        {
            Vole();
            return;
        }

        if (poison > 0)
        {
            poison -= Time.deltaTime;
            if (poison <= 0)
            {
                Meurt(transform.position + Random.insideUnitSphere, 2);
                return;
            }
        }

        float v = vitesse;
        Potion potion = Jeu.instance.potion;
        if (potion != null && Jeu.instance.etat == Jeu.Etat.Partie)
        {
            Vector3 d = transform.position - potion.transform.position;
            if (d.magnitude < 5)
            {
                peur = 1.2f;
                but = transform.position + d.normalized * 5;
            }
        }
        peur -= Time.deltaTime; 
        if (peur > 0) v = vitesseFuite;

        // le random c'est pour pas qu'ils restent bloqués derriere une maison
        if (Vector3.Distance(transform.position, but) < .5f || Random.value < Time.deltaTime * .1f) NouveauBut();

        Vector3 dir = (but - transform.position).normalized;
        transform.position = Village.instance.Evite(transform.position + dir * v * Time.deltaTime, .3f);
        if (dir != Vector3.zero) transform.rotation = Quaternion.LookRotation(dir);

        pas += Time.deltaTime * v * 5;
        float angle = Mathf.Sin(pas) * 35;
        jambeG.localRotation = Quaternion.Euler(angle, 0, 0);
        jambeD.localRotation = Quaternion.Euler(-angle, 0, 0);
    }

    public void Meurt(Vector3 depuis, float force)
    {
        if (mort) return;
        mort = true;
        Vector3 dir = transform.position - depuis;
        dir.y = 0;
        vel = dir.normalized * force + Vector3.up * (force * .9f + 3);
        tour = Random.Range(300, 700);
        Jeu.instance.Touche();
        SFX.Touche();
        Destroy(gameObject, 3);
    }

    void Vole()
    {
        vel.y -= 18 * Time.deltaTime;
        transform.position += vel * Time.deltaTime;
        transform.Rotate(tour * Time.deltaTime, 0, 0);
        if (transform.position.y < 0)
        {
            transform.position = new Vector3(transform.position.x, 0, transform.position.z);
            vel = Vector3.zero;
            tour = 0;
        }
    }
}
