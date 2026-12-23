using System.Collections;
using UnityEngine;

public class Jeu : MonoBehaviour
{
    public static Jeu instance;

    public Foule foule;
    public Potion potionPrefab;
    public GameObject fiolePrefab;

    [HideInInspector] public Potion potion;

    bool enCours;
    Vector3 derniereSouris;

    void Awake()
    {
        instance = this;
    }

    void Update()
    {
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
        enCours = false;
    }
}
