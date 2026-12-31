using UnityEngine;
using UnityEngine.UI;

public class UIJeu : MonoBehaviour
{
    public GameObject titre, quitter;
    public GameObject chaudron, grimoire, visee, partie, fin;
    public Color encre, pale, craie, rouge;

    [Header("chaudron")]
    public Text or;
    public Text melange, doses, infos;
    public GameObject page;
    public Button lancer, sablier, foule;

    [Header("grimoire")]
    public Text trouvees;
    public Text[] noms, details;
    public GameObject dernierePage, pageCollee;

    [Header("partie")]
    public Text touches;
    public Text maisons, temps, potion;
    public Image cercle;
    public GameObject bande;
    public SuitObjet fleche;

    [Header("fin")]
    public Text finPotion;
    public Text finTouches, finMot, finMaisons, finOr;
    public Text finBouton;
    public GameObject gain;

    Jeu jeu;
    float timerBande;

    void Start()
    {
        jeu = Jeu.instance;
#if UNITY_WEBGL
        quitter.SetActive(false);
#endif
    }

    void Update()
    {
        titre.SetActive(jeu.etat == Jeu.Etat.Titre);
        chaudron.SetActive(jeu.etat == Jeu.Etat.Chaudron && !jeu.livreOuvert && jeu.cam.Arrivee());
        grimoire.SetActive(jeu.etat == Jeu.Etat.Chaudron && jeu.livreOuvert);
        visee.SetActive(jeu.etat == Jeu.Etat.Visee && jeu.cam.Arrivee());
        partie.SetActive(jeu.etat == Jeu.Etat.Partie || jeu.etat == Jeu.Etat.Bouquet);
        fin.SetActive(jeu.etat == Jeu.Etat.Fin);

        if (chaudron.activeSelf) UpdateChaudron();
        if (grimoire.activeSelf) UpdateGrimoire();
        if (partie.activeSelf) UpdatePartie();
        else timerBande = 2.5f;
        if (fin.activeSelf) UpdateFin();
    }

    void UpdateChaudron()
    {
        or.text = Save.Or.ToString();
        trouvees.text = "Grimoire " + jeu.grimoire.NbTrouvees() + "/" + jeu.grimoire.potions.Length;

        sablier.interactable = Save.Sablier < jeu.niveauMax && Save.Or >= jeu.PrixSablier();
        foule.interactable = Save.Foule < jeu.niveauMax && Save.Or >= jeu.PrixFoule();
        Text t = sablier.GetComponentInChildren<Text>();
        t.text = "Sablier +5 s  " + (Save.Sablier < jeu.niveauMax ? jeu.PrixSablier() + " or" : "max");
        t.color = sablier.interactable ? encre : pale;
        t = foule.GetComponentInChildren<Text>();
        t.text = "Foule +10  " + (Save.Foule < jeu.niveauMax ? jeu.PrixFoule() + " or" : "max");
        t.color = foule.interactable ? encre : pale;

        page.SetActive(jeu.chaudron.doses.Count > 0);
        doses.text = string.Join(" + ", jeu.chaudron.doses);
        Recette r = jeu.chaudron.Melange();
        lancer.gameObject.SetActive(r != null);
        melange.text = "...";
        infos.text = "";
        if (r == null) return;

        int record = Save.Record(r);
        if (record < 0)
        {
            melange.text = "Potion inconnue";
            infos.text = "or x2";
        }
        else
        {
            melange.text = r.nom;
            infos.text = "record " + record;
        }
    }

    void UpdateGrimoire()
    {
        for (int i = 0; i < noms.Length; i++)
        {
            Recette r = jeu.grimoire.potions[i];
            int record = Save.Record(r);
            bool connue = record >= 0;
            noms[i].text = connue ? r.nom : "?";
            noms[i].color = connue ? encre : pale;
            details[i].text = connue ? r.a + " + " + r.b + ", record " + record : "";
        }
        bool complet = jeu.grimoire.NbTrouvees() == jeu.grimoire.potions.Length;
        dernierePage.SetActive(complet);
        pageCollee.SetActive(!complet);
    }

    void UpdatePartie()
    {
        potion.text = jeu.recette.nom;
        if (jeu.grimoire.NbTrouvees() == 0) potion.text = "Bouge ta souris !";
        temps.text = Mathf.CeilToInt(Mathf.Max(0, jeu.reste)).ToString();
        touches.text = jeu.touches.ToString();
        maisons.text = jeu.cassees > 0 ? Maisons() : "";

        bool urgent = jeu.reste < 5;
        temps.fontSize = urgent ? 64 : 56;
        temps.color = urgent ? rouge : craie;
        cercle.color = temps.color;

        timerBande -= Time.deltaTime;
        bande.SetActive(timerBande > 0 && jeu.etat == Jeu.Etat.Partie);

        fleche.gameObject.SetActive(jeu.etat == Jeu.Etat.Partie);
        fleche.cible = jeu.potion.transform;
        fleche.decalage = Vector3.up * (jeu.recette.rayon * 2 + 1.2f);
    }

    void UpdateFin()
    {
        finPotion.text = jeu.recette.nom;
        finTouches.text = jeu.touches.ToString();
        finMaisons.text = Maisons();
        finOr.text = "+" + jeu.gain;

        finMot.text = "";
        if (jeu.record) finMot.text = "Nouveau record !";
        if (jeu.nouvelle) finMot.text = "Nouvelle potion !";
        if (jeu.recette.derniere) finMot.text = "Fin, merci d'avoir joué";
        finBouton.text = jeu.recette.derniere ? "Retour au titre" : "Au chaudron";
        gain.SetActive(!jeu.recette.derniere);
    }

    string Maisons()
    {
        return jeu.cassees + (jeu.cassees > 1 ? " maisons" : " maison");
    }


    // boutons
    public void Lancer() { jeu.Preparer(jeu.chaudron.Melange()); }
    public void LancerDerniere() { jeu.Preparer(jeu.grimoire.derniere); }
    public void FermerGrimoire() { jeu.livreOuvert = false; }
    public void Quitter() { Application.Quit(); }

    public void Continuer()
    {
        if (jeu.recette.derniere) jeu.Titre();
        else jeu.Recommencer();
    }
}
