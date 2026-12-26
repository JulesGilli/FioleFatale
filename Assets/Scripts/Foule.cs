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
        timer += Time.deltaTime;
        if (habitants.Count < nombre && timer > .6f)
        {
            timer = 0;
            float x = Random.value < .5f ? -Village.X : Village.X;
            Spawn(new Vector3(x, 0, Random.Range(-1f, 1f)));
        }
    }

    Habitant Spawn(Vector3 p)
    {
        Habitant h = Instantiate(prefab, Village.instance.Evite(p, .3f), Quaternion.identity, transform);
        habitants.Add(h);
        return h;
    }

    // les gens qui sortent d'une maison cassée
    public void Sortir(Vector3 p)
    {
        int n = Random.Range(2, 4);
        for (int i = 0; i < n; i++)
        {
            Vector2 r = Random.insideUnitCircle;
            Spawn(p + new Vector3(r.x, 0, r.y)).Panique();
        }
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
