using UnityEngine;

public class Onde : MonoBehaviour
{
    public float rayon = 4;

    void Start()
    {
        
    }

    void Update()
    {
        transform.localScale += new Vector3(1, 0, 1) * rayon * 5 * Time.deltaTime;
        if (transform.localScale.x > rayon * 2) Destroy(gameObject);
    }
}
