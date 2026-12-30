using UnityEngine;

public class Flaque : MonoBehaviour
{
    public Material[] taches;
    [HideInInspector] public Recette recette;

    float age;

    void Start()
    {
        Renderer rend = GetComponent<Renderer>();
        rend.material = taches[Random.Range(0, taches.Length)];
        rend.material.color = recette.couleur;
        transform.localScale = Vector3.zero;
    }

    void Update()
    {
        if (Jeu.instance.etat != Jeu.Etat.Partie) return;
        age += Time.deltaTime;
        // grossit vite et retrecit a la fin
        float s = 3.6f * Mathf.Clamp01(age * 5) * Mathf.Clamp01((recette.flaque - age) * 2);
        transform.localScale = new Vector3(s, s, 1);
        Jeu.instance.foule.Touche(transform.position, .9f, recette);
        if (age > recette.flaque) Destroy(gameObject);
    }
}
