using UnityEngine;

public class Vague : MonoBehaviour
{
    public float vitesse = 5f;

    void Update()
    {
        transform.position += transform.forward
            * vitesse * Time.deltaTime;

        if (Mathf.Abs(transform.position.x) > 12f
            || Mathf.Abs(transform.position.z) > 12f)
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter(Collider autre)
    {
        if (autre.CompareTag("Player"))
        {
            GestionPartie.instance.Perdre();
        }
    }
}