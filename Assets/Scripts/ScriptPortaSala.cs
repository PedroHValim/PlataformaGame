using System.Collections;
using UnityEngine;

public class ScriptPortaSala : MonoBehaviour
{
    public GameObject textoInteragir;
    public GameObject textoBloqueada;
    public bool portaBloqueada = true;
    private Animator animator;
    private bool playerProximo = false;
    private bool abrindo = false;

    void Start()
    {
        animator = GetComponent<Animator>();
        textoInteragir.SetActive(false);
        textoBloqueada.SetActive(false);
    }

    void Update()
    {
        if (playerProximo && !abrindo && Input.GetKeyDown(KeyCode.E))
        {
            if (!portaBloqueada)
            {
                abrindo = true;
                textoInteragir.SetActive(false);
                animator.SetBool("abrindo", true);
                StartCoroutine(AbrirPorta());
            }
            else
            {
                StartCoroutine(MostrarTextoBloqueada());
            }
        }
    }

    IEnumerator AbrirPorta()
    {
        yield return new WaitForSeconds(1f);
        // desativa todos os colliders
        foreach (Collider2D col in GetComponents<Collider2D>())
        {
            col.enabled = false;
        }
    }

    IEnumerator MostrarTextoBloqueada()
    {
        textoBloqueada.SetActive(true);
        yield return new WaitForSeconds(2f);
        textoBloqueada.SetActive(false);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerProximo = true;
            if (!portaBloqueada)
                textoInteragir.SetActive(true);
        }   else
                textoBloqueada.SetActive(true);
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerProximo = false;
            textoInteragir.SetActive(false);
            textoBloqueada.SetActive(false);
        }
    }

    public void DesbloquearPorta()
    {
        portaBloqueada = false;
    }
}