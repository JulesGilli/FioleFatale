using UnityEngine;

public class Foule : MonoBehaviour
{
    public Habitant prefab;
    public int nombre = 40;

    float timer;

    void Start()
    {
        for (int i = 0; i < nombre; i++)
            Spawn(Village.PointAuHasard());
    }

    void Update()
    {
        // les nouveaux arrivent par la route
        // TODO les faire sortir des maisons
        timer += Time.deltaTime;
        if (transform.childCount < nombre && timer > 1)
        {
            timer = 0;
            float x = Random.value < .5f ? -Village.X : Village.X;
            Spawn(new Vector3(x, 0, Random.Range(-1f, 1f)));
        }
    }

    void Spawn(Vector3 p)
    {
        Instantiate(prefab, Village.instance.Evite(p, .3f), Quaternion.identity, transform);
    }
}
