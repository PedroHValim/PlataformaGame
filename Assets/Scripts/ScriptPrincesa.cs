using UnityEngine;
using UnityEngine.SceneManagement;

public class ScriptPrincesa : MonoBehaviour
{
    public GameObject textoInteragir;
    public GameObject telaVitoria;
    private bool playerProximo = false;

    void Start()
    {
        textoInteragir.SetActive(false);
        telaVitoria.SetActive(false);
    }

    void Update()
    {
        if (playerProximo && Input.GetKeyDown(KeyCode.E))
        {
            telaVitoria.SetActive(true);
            Time.timeScale = 0f; // pausa o jogo
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerProximo = true;
            textoInteragir.SetActive(true);
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other == null) return;
        if (other.CompareTag("Player"))
        {
            playerProximo = false;
            if (textoInteragir != null)
                textoInteragir.SetActive(false);
        }
}
}