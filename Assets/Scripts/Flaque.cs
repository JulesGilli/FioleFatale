using UnityEngine;

public class Flaque : MonoBehaviour
{
    [HideInInspector] public Recette recette;

    float age;

    void Start()
    {
        GetComponent<Renderer>().material.color = recette.couleur * .8f;
    }

    void Update()
    {
        age += Time.deltaTime;
        Jeu.instance.foule.Touche(transform.position, .9f, recette);
        if (age > recette.flaque) Destroy(gameObject);
    }
}
