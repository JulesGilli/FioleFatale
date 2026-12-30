using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

public class Jeu : MonoBehaviour
{
    public static Jeu instance;
    public enum Etat { Titre, Chaudron, Visee, Chute, Partie, Bouquet, Fin }

    public Foule foule;
    public Chaudron chaudron;
    public CameraJeu cam;
    public Grimoire grimoire;
    public Potion potionPrefab;
    public GameObject fiolePrefab;
    public Material liquideFiole;
    public float duree = 30;

    [Header("shop")]
    public int prixSablier = 60;
    public int prixFoule = 80;
    public int niveauMax = 4;

    [HideInInspector] public Potion potion;
    [HideInInspector] public Recette recette;
    [HideInInspector] public Etat etat;
    [HideInInspector] public float reste;
    [HideInInspector] public int touches, cassees, gain;
    [HideInInspector] public bool nouvelle, record;
    [HideInInspector] public bool livreOuvert;

    Vector3 derniereSouris;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        Titre();
        cam.AllerDirect();
    }

    void Update()
    {
        if (etat == Etat.Visee && Input.GetMouseButtonDown(0) && !EventSystem.current.IsPointerOverGameObject())
            StartCoroutine(Lancer(Souris()));

        if (etat != Etat.Partie) return;
        if (reste < 5 && Mathf.Ceil(reste) != Mathf.Ceil(reste - Time.deltaTime)) SFX.Play("tic");
        reste -= Time.deltaTime;
        if (reste <= 0) StartCoroutine(Bouquet());
    }

    // position de la souris sur le sol
    public Vector3 Souris()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        Plane sol = new Plane(Vector3.up, Vector3.zero);
        if (sol.Raycast(ray, out float d)) derniereSouris = ray.GetPoint(d);
        return derniereSouris;
    }

    public void Titre()
    {
        Recommencer();
        etat = Etat.Titre;
        cam.Aller(cam.vueTitre);
    }

    public void Jouer()
    {
        etat = Etat.Chaudron;
        cam.Aller(cam.vueChaudron);
    }

    public void Preparer(Recette r)
    {
        recette = r;
        etat = Etat.Visee;
        livreOuvert = false;
        chaudron.Vider();
        cam.Aller(cam.vueVillage);
    }

    IEnumerator Lancer(Vector3 p)
    {
        p = Village.instance.Evite(p, .5f);
        etat = Etat.Chute;
        SFX.Play("lance");

        GameObject fiole = Instantiate(fiolePrefab);
        Utils.Teinte(fiole, liquideFiole, recette.couleur);
        float t = 0;
        while (t < 1)
        {
            t += Time.deltaTime;
            fiole.transform.position = p + Vector3.up * (.5f + 18 * (1 - t));
            fiole.transform.Rotate(300 * Time.deltaTime, 0, 120 * Time.deltaTime);
            cam.Suivre(p, 2);
            yield return null;
        }
        Destroy(fiole);
        
        SFX.Play("verre");
        SFX.Play("splat");
        FX.Eclats(p + Vector3.up * .5f, recette.couleur, 40, 7);
        FX.Eclats(p + Vector3.up * .5f, new Color(.85f, .95f, .95f), 14, 6);
        cam.Secouer(1);
        potion = Instantiate(potionPrefab, p, Quaternion.identity);
        potion.recette = recette;
        touches = 0;
        cassees = 0;
        reste = duree + 5 * Save.Sablier;
        if (recette.derniere) reste = 30;
        etat = Etat.Partie;
    }

    IEnumerator Bouquet()
    {
        etat = Etat.Bouquet;
        cam.Secouer(1.6f);
        potion.Eclate();
        yield return new WaitForSeconds(1.8f);
        Finir();
    }

    public void Touche()
    {
        // ceux qui meurent du poison apres la fin comptent pas
        if (etat == Etat.Partie || etat == Etat.Bouquet) touches++;
    }

    void Finir()
    {
        etat = Etat.Fin;
        cam.Aller(cam.vueFin);
        SFX.Play("resultat");
        int ancien = Save.Record(recette);
        nouvelle = ancien < 0;
        record = touches > ancien;
        if (record) Save.SetRecord(recette, touches);

        gain = touches + cassees * 3;
        if (nouvelle) gain *= 2;
        Save.Or += gain;
        PlayerPrefs.Save();
        if (nouvelle || record)
        {
            FX.Confettis(Vector3.up * 5, 200);
            SFX.Play("fete");
        }
    }

    public void Recommencer()
    {
        if (potion != null) Destroy(potion.gameObject);
        foreach (Flaque f in FindObjectsByType<Flaque>(FindObjectsSortMode.None)) Destroy(f.gameObject);
        Village.instance.Reparer();
        foule.Remplir();
        Jouer();
    }

    public int PrixSablier() { return prixSablier * (Save.Sablier + 1); }
    public int PrixFoule() { return prixFoule * (Save.Foule + 1); }

    public void AcheterSablier()
    {
        if (Save.Sablier >= niveauMax || Save.Or < PrixSablier()) return;
        Save.Or -= PrixSablier();
        Save.Sablier++;
        SFX.Play("achat");
    }

    public void AcheterFoule()
    {
        if (Save.Foule >= niveauMax || Save.Or < PrixFoule()) return;
        Save.Or -= PrixFoule();
        Save.Foule++;
        foule.nombre += 10;
        SFX.Play("achat");
    }
}
