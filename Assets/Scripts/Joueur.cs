using UnityEngine;

public class Joueur : MonoBehaviour
{
    public float vitesse = 8f;
    public float forceSaut = 5f;

    Rigidbody corps;
    bool estAuSol;

    void Start()
    {
        corps = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (Time.timeScale == 0f)
        {
            return;
        }

        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        Vector3 vitesseActuelle = corps.linearVelocity;

        vitesseActuelle.x = horizontal * vitesse;
        vitesseActuelle.z = vertical * vitesse;

        corps.linearVelocity = vitesseActuelle;

        // Vérifier si le joueur touche le sol
        estAuSol = Physics.Raycast(
            transform.position,
            Vector3.down,
            1.1f
        );

        // Saut du joueur
        if (Input.GetButtonDown("Jump") && estAuSol)
        {
            corps.AddForce(
                Vector3.up * forceSaut,
                ForceMode.Impulse
            );
        }

        // Défaite si le joueur tombe dans le vide
        if (transform.position.y < -5f)
        {
            GestionPartie.instance.Perdre();
        }
    }
}