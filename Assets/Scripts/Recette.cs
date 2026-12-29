using UnityEngine;

public enum Ingredient { Eau, Poison, Magma }

[CreateAssetMenu(menuName = "Recette")]
public class Recette : ScriptableObject
{
    public string nom;
    public Ingredient a, b;
    public Color couleur = Color.white;
    public GameObject modele;
    public bool derniere;

    public float vitesse = 6;
    public float rayon = 1.3f;
    public float force = 5;
    public float casse = 5;
    public float delai; // poison, en secondes
    public float flaque; // duree de vie des flaques, 0 = pas de flaque
    public float explosion; // temps entre 2 salves
    public bool roule;
}
