
using UnityEngine;

public class SuivreJoueur : MonoBehaviour
{
    public Transform cible;

    public Vector3 decalage = new Vector3(15f, 15f, -15f);

    public float fluidite = 5f;

    void LateUpdate()
    {
        if (cible == null)
        {
            return;
        }

        Vector3 positionCible = new Vector3(
            cible.position.x,
            1.1f,
            cible.position.z
        );

        Vector3 positionCamera = positionCible + decalage;

        transform.position = Vector3.Lerp(
            transform.position,
            positionCamera,
            fluidite * Time.deltaTime
        );

        transform.rotation = Quaternion.LookRotation(-decalage);
    }
}
