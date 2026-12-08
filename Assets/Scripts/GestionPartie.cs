using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GestionPartie : MonoBehaviour
{
    public static GestionPartie instance;

    public TMP_Text chronometre;

    public GameObject ecran;
    public GameObject carteDefaite;
    public GameObject carteVictoire;

    public float dureePartie = 60f;

    float tempsRestant;
    bool partieTerminee = false;

    void Awake()
    {
        instance = this;
        Time.timeScale = 1f;
    }

    void Start()
    {
        ecran.SetActive(false);
        carteDefaite.SetActive(false);
        carteVictoire.SetActive(false);

        tempsRestant = dureePartie;
        AfficherTemps();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            Rejouer();
            return;
        }

        if (partieTerminee)
        {
            return;
        }

        tempsRestant -= Time.deltaTime;

        if (tempsRestant <= 0f)
        {
            tempsRestant = 0f;
            Gagner();
        }

        AfficherTemps();
    }

    void AfficherTemps()
    {
        int secondes = Mathf.CeilToInt(tempsRestant);
        int minutes = secondes / 60;

        chronometre.text =
            $"{minutes:00}:{secondes % 60:00}";
    }

    public void Perdre()
    {
        if (partieTerminee)
        {
            return;
        }

        partieTerminee = true;

        ecran.SetActive(true);
        carteDefaite.SetActive(true);
        carteVictoire.SetActive(false);

        Time.timeScale = 0f;
    }

    public void Gagner()
    {
        if (partieTerminee)
        {
            return;
        }

        partieTerminee = true;

        ecran.SetActive(true);
        carteDefaite.SetActive(false);
        carteVictoire.SetActive(true);

        Time.timeScale = 0f;
    }

    public void Rejouer()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name
        );
    }
}