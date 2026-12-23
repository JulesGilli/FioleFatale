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
        but = new Vector3(Random.Range(-17f, 17f), 0, Random.Range(-12f, 12f));
    }

    void Update()
    {
        if (Vector3.Distance(transform.position, but) < .5f) NouveauBut();

        Vector3 dir = (but - transform.position).normalized;
        transform.position += dir * vitesse * Time.deltaTime;
        if (dir != Vector3.zero) transform.rotation = Quaternion.LookRotation(dir);

        pas += Time.deltaTime * vitesse * 5;
        float angle = Mathf.Sin(pas) * 35;
        jambeG.localRotation = Quaternion.Euler(angle, 0, 0);
        jambeD.localRotation = Quaternion.Euler(-angle, 0, 0);
    }
}
