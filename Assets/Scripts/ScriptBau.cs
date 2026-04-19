using UnityEngine;
using System.Collections;
using TMPro;

public class ScriptBau : MonoBehaviour
{
    public GameObject textoInteragir;
    public TextMeshProUGUI textoVida;
    public int vidaGanha = 2;
    private bool playerProximo = false;
    private bool usado = false;

    void Start()
    {
        textoInteragir.SetActive(false);
        textoVida.gameObject.SetActive(false);
    }

    void Update()
    {
        if (playerProximo && !usado && Input.GetKeyDown(KeyCode.E))
        {
            usado = true;
            textoInteragir.SetActive(false);
            AdicionarVida();
            StartCoroutine(MostrarTextoVida());
        }
    }

    void AdicionarVida()
    {
        ScriptPlayer player = FindFirstObjectByType<ScriptPlayer>();
        if (player != null)
        {
            player.vida = Mathf.Min(player.vida + vidaGanha, player.coracoes.Length);
            player.AtualizarVida();
        }
    }

    IEnumerator MostrarTextoVida()
    {
        textoVida.gameObject.SetActive(true);
        textoVida.text = $"+{vidaGanha} vidas!";
        yield return new WaitForSeconds(2f);
        textoVida.gameObject.SetActive(false);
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
        if (other.CompareTag("Player"))
        {
            playerProximo = false;
            textoInteragir.SetActive(false);
        }
    }
}