using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ScriptPorta : MonoBehaviour
{
    public GameObject textoPorta;
    public string nomeCenaProxima;
    private Animator animator;
    private bool playerProximo = false;
    private bool abrindo = false;

    void Start()
    {
        animator = GetComponent<Animator>();
        textoPorta.SetActive(false);
    }

    void Update()
    {
        if (playerProximo && !abrindo && Input.GetKeyDown(KeyCode.E))
        {
            abrindo = true;
            textoPorta.SetActive(false);
            animator.SetBool("abrindo", true);
            StartCoroutine(IrParaProximaFase());
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerProximo = true;
            textoPorta.SetActive(true);
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerProximo = false;
            textoPorta.SetActive(false);
        }
    }

    IEnumerator IrParaProximaFase()
    {
        yield return new WaitForSeconds(2f); // espera animação terminar
        SceneManager.LoadScene(nomeCenaProxima);
    }
}