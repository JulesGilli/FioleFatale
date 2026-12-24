using System.Collections.Generic;
using UnityEngine;

public class Foule : MonoBehaviour
{
    public Habitant prefab;
    public int nombre = 40;
    public List<Habitant> habitants = new List<Habitant>();

    float timer;

    public void Remplir()
    {
        foreach (Transform t in transform) Destroy(t.gameObject);
        habitants.Clear();
        nombre = 40 + 10 * Save.Foule;
        for (int i = 0; i < nombre; i++) Spawn(Village.PointAuHasard());
    }

    void Update()
    {
        habitants.RemoveAll(h => h == null || h.mort);

        // les nouveaux arrivent par la route
        // TODO les faire sortir des maisons
        timer += Time.deltaTime;
        if (habitants.Count < nombre && timer > .6f)
        {
            timer = 0;
            float x = Random.value < .5f ? -Village.X : Village.X;
            Spawn(new Vector3(x, 0, Random.Range(-1f, 1f)));
        }
    }

    void Spawn(Vector3 p)
    {
        Habitant h = Instantiate(prefab, Village.instance.Evite(p, .3f), Quaternion.identity, transform);
        habitants.Add(h);
    }

    public void Touche(Vector3 centre, float rayon, Recette r)
    {
        foreach (Habitant h in habitants)
        {
            if (h == null || h.mort) continue;
            if (Vector3.Distance(h.transform.position, centre) > rayon) continue;
            if (r.delai > 0)
            {
                if (h.poison <= 0) h.poison = r.delai;
            }
            else h.Meurt(centre, r.force);
        }
    }
}
