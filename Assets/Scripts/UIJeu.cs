using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIJeu : MonoBehaviour
{
    public GameObject titre;
    public GameObject chaudron, visee, partie, fin;

    [Header("chaudron")]
    public Text or;
    public Text melange, doses, infos;
    public Button lancer, sablier, foule;

    [Header("partie")]
    public Text touches;
    public Text maisons, temps, potion;

    [Header("fin")]
    public Text finPotion;
    public Text finTouches, finMot, finMaisons, finOr;

    List<Ingredient> liste = new List<Ingredient>();
    Jeu jeu;

    void Start()
    {
        jeu = Jeu.instance;
    }

    void Update()
    {
        titre.SetActive(jeu.etat == Jeu.Etat.Titre);
        chaudron.SetActive(jeu.etat == Jeu.Etat.Chaudron);
        visee.SetActive(jeu.etat == Jeu.Etat.Visee);
        partie.SetActive(jeu.etat == Jeu.Etat.Partie);
        fin.SetActive(jeu.etat == Jeu.Etat.Fin);

        if (chaudron.activeSelf) UpdateChaudron();
        if (partie.activeSelf) UpdatePartie();
        if (fin.activeSelf) UpdateFin();
    }

    void UpdateChaudron()
    {
        or.text = "Or : " + Save.Or;

        sablier.interactable = Save.Sablier < jeu.niveauMax && Save.Or >= jeu.PrixSablier();
        foule.interactable = Save.Foule < jeu.niveauMax && Save.Or >= jeu.PrixFoule();
        Text t = sablier.GetComponentInChildren<Text>();
        t.text = "Sablier +5 s  " + (Save.Sablier < jeu.niveauMax ? jeu.PrixSablier() + " or" : "max");
        t = foule.GetComponentInChildren<Text>();
        t.text = "Foule +10  " + (Save.Foule < jeu.niveauMax ? jeu.PrixFoule() + " or" : "max");

        doses.text = string.Join(" + ", liste);
        Recette r = liste.Count == 2 ? jeu.grimoire.Trouve(liste[0], liste[1]) : null;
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

    void UpdatePartie()
    {
        touches.text = "Touchés : " + jeu.touches;
        maisons.text = "Maisons : " + jeu.cassees;
        potion.text = jeu.recette.nom;
        temps.text = Mathf.CeilToInt(jeu.reste).ToString();
    }

    void UpdateFin()
    {
        finPotion.text = jeu.recette.nom;
        finTouches.text = jeu.touches.ToString();
        finMaisons.text = "Maisons cassées : " + jeu.cassees;
        finOr.text = "+" + jeu.gain + " or";

        finMot.text = "";
        if (jeu.record) finMot.text = "Nouveau record !";
        if (jeu.nouvelle) finMot.text = "Nouvelle potion !";
    }


    // boutons
    public void Dose(int i)
    {
        if (liste.Count < 2) liste.Add((Ingredient)i);
        SFX.Play("ingredient");
    }

    public void Vider()
    {
        liste.Clear();
    }

    public void Lancer()
    {
        jeu.Preparer(jeu.grimoire.Trouve(liste[0], liste[1]));
        liste.Clear();
    }
    public void Quitter() { Application.Quit(); }
}
