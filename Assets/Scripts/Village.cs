using UnityEngine;

public class Village : MonoBehaviour
{
    public static Village instance;
    public const float X = 17, Z = 12;

    public float rayonMaison = 1.8f;

    Maison[] maisons;
    ObjetDecor[] objets;

    void Awake()
    {
        instance = this;
        maisons = GetComponentsInChildren<Maison>();
        objets = GetComponentsInChildren<ObjetDecor>();
    }

    public static Vector3 PointAuHasard()
    {
        return new Vector3(Random.Range(-X, X), 0, Random.Range(-Z, Z));
    }

    public void Reparer()
    {
        foreach (Maison m in maisons) m.Reparer();
        foreach (ObjetDecor o in objets) o.Remettre();
    }

    public void Frapper(Vector3 p, float rayon, float degats)
    {
        foreach (Maison m in maisons)
            if (Vector3.Distance(m.transform.position, p) < rayonMaison + rayon) m.Frapper(degats, p);

        bool touche = false;
        foreach (ObjetDecor o in objets)
            if (o.Pousser(p, rayon * 2)) touche = true;
        if (touche) SFX.Play("casse");
    }

    // repousse un point en dehors des maisons et du bord
    public Vector3 Evite(Vector3 p, float rayon)
    {
        foreach (Maison m in maisons)
        {
            if (m.cassee) continue;
            Vector3 d = p - m.transform.position;
            d.y = 0;
            if (d.magnitude < rayonMaison + rayon)
                p = m.transform.position + d.normalized * (rayonMaison + rayon);
        }
        foreach (ObjetDecor o in objets) p = o.Evite(p, rayon);
        p.x = Mathf.Clamp(p.x, -X, X);
        p.z = Mathf.Clamp(p.z, -Z, Z);
        return p;
    }
}
