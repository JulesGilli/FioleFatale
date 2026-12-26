using UnityEngine;

public static class Utils
{
    // change la couleur d'un seul materiau du modele
    public static void Teinte(GameObject g, Material m, Color c)
    {
        foreach (Renderer r in g.GetComponentsInChildren<Renderer>(true))
        {
            Material[] mats = r.sharedMaterials;
            for (int i = 0; i < mats.Length; i++)
                if (mats[i] == m) r.materials[i].color = c;
        }
    }
}
