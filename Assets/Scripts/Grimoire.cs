using UnityEngine;

[CreateAssetMenu(menuName = "Grimoire")]
public class Grimoire : ScriptableObject
{
    public Recette[] potions;

    public Recette Trouve(Ingredient x, Ingredient y)
    {
        foreach (Recette r in potions)
        {
            if (r.a == x && r.b == y) return r;
            if (r.a == y && r.b == x) return r;
        }
        return null;
    }
}
