using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ScriptPlayer : MonoBehaviour
{
    [Header("Movimento")]
    public float velocidade = 5f;

    [Header("Pulo")]
    public float forcaPulo = 10f;

    [Header("Chão")]
    public Transform groundCheck;
    [Header("Vida")]
    public int vida = 3;
    [Header("Tiro")]
    public GameObject prefabTiro;
    public float velocidadeTiro = 8f;
    public float intervaloTiro = 0.5f; 
    private float timerTiro = 0f;  
    [Header("UI")]
    public GameObject[] coracoes;
    private bool tomandoDano = false;
    public float raioCheck = 0.2f;
    public LayerMask layerChao;

    private Rigidbody2D rb;
    private float movimento;
    private bool estaNoChao;
    private Animator animator;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        movimento = Input.GetAxis("Horizontal");
        animator.SetFloat("velocidadeX", rb.linearVelocity.x);

        // Verifica se está no chão
        estaNoChao = Physics2D.OverlapCircle(groundCheck.position, raioCheck, layerChao);

        // Pulo
        if (Input.GetButtonDown("Jump") && estaNoChao)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, forcaPulo);
        }

        // Virar personagem
        if (movimento > 0)
            transform.localScale = new Vector3(1, 1, 1);
        else if (movimento < 0)
            transform.localScale = new Vector3(-1, 1, 1);

        // Tiro com intervalo
        timerTiro -= Time.deltaTime;
        if (Input.GetButtonDown("Fire1") && timerTiro <= 0)
        {
            Atirar();
            timerTiro = intervaloTiro;
        }
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(movimento * velocidade, rb.linearVelocity.y);
    }

    public void TomarDano()
    {
        if (tomandoDano) return;
        vida--;
        AtualizarVida();
        tomandoDano = true;
        StartCoroutine(InvencibilidadeTemporaria());
        if (vida <= 0)
            Morrer();
    }

    void Morrer()
    {
        animator.SetBool("morreu", true);
        StartCoroutine(EsperarMorte());
    }
    IEnumerator EsperarMorte()
    {
        yield return new WaitForSeconds(1f);
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
    }

    IEnumerator InvencibilidadeTemporaria()
    {
        // pisca vermelho
        GetComponent<SpriteRenderer>().color = Color.red;
        yield return new WaitForSeconds(0.2f);
        GetComponent<SpriteRenderer>().color = Color.white;
        yield return new WaitForSeconds(0.8f);
        tomandoDano = false;
    }

    void Atirar()
    {
        GameObject tiro = Instantiate(prefabTiro, transform.position, Quaternion.identity);
        float direcao = transform.localScale.x > 0 ? 1 : -1;
        tiro.GetComponent<Rigidbody2D>().linearVelocity = 
            new Vector2(direcao * velocidadeTiro, 0);

        // ignora colisão entre o tiro e o próprio player
        Physics2D.IgnoreCollision(tiro.GetComponent<Collider2D>(), 
            GetComponent<Collider2D>());
    }

    public void AtualizarVida()
    {
        for (int i = 0; i < coracoes.Length; i++)
        {
            coracoes[i].SetActive(i < vida);
        }
    }
}
