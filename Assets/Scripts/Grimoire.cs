using UnityEngine;

[CreateAssetMenu(menuName = "Grimoire")]
public class Grimoire : ScriptableObject
{
    public Recette[] potions;
    public Recette derniere;

    public Recette Trouve(Ingredient x, Ingredient y)
    {
        foreach (Recette r in potions)
        {
            if (r.a == x && r.b == y) return r;
            if (r.a == y && r.b == x) return r;
        }
        return null;
    }

    public int NbTrouvees()
    {
        int n = 0;
        foreach (Recette r in potions)
            if (Save.Record(r) >= 0) n++;
        return n;
    }
}
