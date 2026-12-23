using UnityEngine;

public class Village : MonoBehaviour
{
    public static Village instance;
    public const float X = 17, Z = 12;

    public Transform maisons;
    public float rayonMaison = 1.8f;

    void Awake()
    {
        instance = this;
    }

    public static Vector3 PointAuHasard()
    {
        return new Vector3(Random.Range(-X, X), 0, Random.Range(-Z, Z));
    }

    // repousse un point en dehors des maisons et du bord
    public Vector3 Evite(Vector3 p, float rayon)
    {
        foreach (Transform m in maisons)
        {
            Vector3 d = p - m.position;
            d.y = 0;
            if (d.magnitude < rayonMaison + rayon)
                p = m.position + d.normalized * (rayonMaison + rayon);
        }
        p.x = Mathf.Clamp(p.x, -X, X);
        p.z = Mathf.Clamp(p.z, -Z, Z);
        return p;
    }
}
