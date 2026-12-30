using UnityEngine;

public class FX : MonoBehaviour
{
    public ParticleSystem eclats, fumee, confettis;
    public Color[] couleursConfettis;

    static FX instance;

    void Awake()
    {
        instance = this;
    }

    static void Emet(ParticleSystem ps, Vector3 p, Vector3 v, Color c, float taille, float vie)
    {
        var e = new ParticleSystem.EmitParams();
        e.position = p;
        e.velocity = v;
        e.startColor = c;
        e.startSize = taille;
        e.startLifetime = vie;
        e.rotation3D = Random.insideUnitSphere * 180;
        if (ps != instance.fumee) e.angularVelocity3D = Random.insideUnitSphere * 400;
        ps.Emit(e, 1);
    }

    public static void Eclats(Vector3 p, Color c, int nb, float force)
    {
        for (int i = 0; i < nb; i++)
        {
            Vector3 v = Random.insideUnitSphere * force;
            v.y = Mathf.Abs(v.y) + force * .6f;
            Emet(instance.eclats, p + Random.insideUnitSphere * .3f, v, c * Random.Range(.8f, 1.1f), Random.Range(.12f, .34f), Random.Range(.5f, 1));
        }
    }

    public static void Fumee(Vector3 p, Color c, int nb, float taille)
    {
        for (int i = 0; i < nb; i++)
        {
            Vector3 v = Random.insideUnitSphere * taille;
            v.y = Mathf.Abs(v.y) * .5f;
            Emet(instance.fumee, p + v, v * 1.2f, c * Random.Range(.88f, 1), Random.Range(.5f, 1.2f), Random.Range(.5f, 1.2f));
        }
    }

    public static void Confettis(Vector3 p, int nb)
    {
        for (int i = 0; i < nb; i++)
        {
            Vector3 v = Random.insideUnitSphere * 7;
            Color c = instance.couleursConfettis[Random.Range(0, instance.couleursConfettis.Length)];
            Emet(instance.confettis, p + new Vector3(v.x, 0, v.z), v + Vector3.up * 5, c, Random.Range(.18f, .3f), Random.Range(2.5f, 4));
        }
    }
}
