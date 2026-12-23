using UnityEngine;

public class Habitant : MonoBehaviour
{
    public float vitesse = 1.6f;
    public Transform jambeG, jambeD;

    Vector3 but;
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
        // le random c'est pour pas qu'ils restent bloqués derriere une maison
        if (Vector3.Distance(transform.position, but) < .5f || Random.value < Time.deltaTime * .1f) NouveauBut();

        Vector3 dir = (but - transform.position).normalized;
        transform.position = Village.instance.Evite(transform.position + dir * vitesse * Time.deltaTime, .3f);
        if (dir != Vector3.zero) transform.rotation = Quaternion.LookRotation(dir);

        pas += Time.deltaTime * vitesse * 5;
        float angle = Mathf.Sin(pas) * 35;
        jambeG.localRotation = Quaternion.Euler(angle, 0, 0);
        jambeD.localRotation = Quaternion.Euler(-angle, 0, 0);
    }
}
