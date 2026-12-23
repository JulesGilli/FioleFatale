using System.Collections;
using UnityEngine;

public class Jeu : MonoBehaviour
{
    public static Jeu instance;

    public Foule foule;
    public Potion potionPrefab;
    public GameObject fiolePrefab;
    public Recette[] recettes;

    [HideInInspector] public Potion potion;
    [HideInInspector] public Recette recette;

    bool enCours;
    Vector3 derniereSouris;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        recette = recettes[0];
    }

    void Update()
    {
        // pour tester les potions, touches 1 a 6
        for (int i = 0; i < recettes.Length; i++)
            if (Input.GetKeyDown(KeyCode.Alpha1 + i)) recette = recettes[i];

        if (Input.GetMouseButtonDown(0) && !enCours) StartCoroutine(Lancer(Souris()));
    }

    // position de la souris sur le sol
    public Vector3 Souris()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        Plane sol = new Plane(Vector3.up, Vector3.zero);
        if (sol.Raycast(ray, out float d)) derniereSouris = ray.GetPoint(d);
        return derniereSouris;
    }

    IEnumerator Lancer(Vector3 p)
    {
        p = Village.instance.Evite(p, .5f);
        enCours = true;
        if (potion != null) Destroy(potion.gameObject);

        GameObject fiole = Instantiate(fiolePrefab);
        fiole.GetComponentInChildren<Renderer>().material.color = recette.couleur;
        float t = 0;
        while (t < 1)
        {
            t += Time.deltaTime;
            fiole.transform.position = p + Vector3.up * (.5f + 18 * (1 - t));
            fiole.transform.Rotate(300 * Time.deltaTime, 0, 120 * Time.deltaTime);
            yield return null;
        }
        Destroy(fiole);
        
        potion = Instantiate(potionPrefab, p, Quaternion.identity);
        potion.recette = recette;
        enCours = false;
    }
}
