using UnityEngine;
using UnityEngine.EventSystems;

public class Bocal : MonoBehaviour
{
    public Ingredient ingredient;
    public Color couleur;
    public Transform modele;

    bool survol;

    void OnMouseEnter() { survol = true; }
    void OnMouseExit() { survol = false; }

    void OnMouseDown()
    {
        if (EventSystem.current.IsPointerOverGameObject()) return; // bouton devant
        if (Jeu.instance.etat != Jeu.Etat.Chaudron) return;
        if (Jeu.instance.livreOuvert) return;
        Jeu.instance.chaudron.Ajouter(this);
    }

    void Update()
    {
        Vector3 but = Vector3.one * (survol ? 1.15f : 1);
        transform.localScale = Vector3.Lerp(transform.localScale, but, 14 * Time.deltaTime);
    }
}
