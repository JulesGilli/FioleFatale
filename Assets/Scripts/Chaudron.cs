using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Chaudron : MonoBehaviour
{
    public Transform marmite;
    public Renderer liquide;
    public Color vide = new Color(.8f, .62f, .85f);
    public List<Ingredient> doses = new List<Ingredient>();

    Color couleur;
    float tremble;

    void Start()
    {
        Vider();
    }

    public Recette Melange()
    {
        if (doses.Count < 2) return null;
        return Jeu.instance.grimoire.Trouve(doses[0], doses[1]);
    }

    public void Vider()
    {
        doses.Clear();
        couleur = vide;
        liquide.material.color = vide;
    }

    public void Ajouter(Bocal b)
    {
        if (doses.Count == 2) return;
        doses.Add(b.ingredient);
        couleur = doses.Count == 1 ? b.couleur : Color.Lerp(couleur, b.couleur, .5f);
        StartCoroutine(Plouf(b, couleur));
    }

    IEnumerator Plouf(Bocal b, Color c)
    {
        Transform copie = Instantiate(b.modele, b.transform.position, b.transform.rotation);
        copie.localScale = b.modele.lossyScale * .5f;
        Vector3 depart = b.transform.position;
        float t = 0;
        while (t < 1)
        {
            t += Time.deltaTime * 2;
            Vector3 p = Vector3.Lerp(depart, liquide.transform.position, t);
            p.y += Mathf.Sin(t * Mathf.PI) * 2.5f;
            copie.position = p;
            copie.Rotate(400 * Time.deltaTime, 250 * Time.deltaTime, 0);
            yield return null;
        }
        Destroy(copie.gameObject);
        SFX.Play("ingredient");
        tremble = 1;
        if (doses.Count == 0) yield break; // vidé entre temps
        liquide.material.color = c;
    }

    void Update()
    {
        tremble = Mathf.Max(0, tremble - Time.deltaTime * 2.5f);
        float s = 1 + Mathf.Sin(Time.time * 25) * tremble * .1f;
        marmite.localScale = new Vector3(2 - s, s, 2 - s);
    }
}
