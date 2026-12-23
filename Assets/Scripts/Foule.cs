using UnityEngine;

public class Foule : MonoBehaviour
{
    public Habitant prefab;
    public int nombre = 40;

    void Start()
    {
        for (int i = 0; i < nombre; i++)
            Instantiate(prefab, new Vector3(Random.Range(-17f, 17f), 0, Random.Range(-12f, 12f)), Quaternion.identity, transform);
    }
}
