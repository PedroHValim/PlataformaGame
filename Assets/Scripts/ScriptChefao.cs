using System.Collections;
using UnityEngine;

public class ScriptChefao : MonoBehaviour
{
    [Header("Vida")]
    public int vida = 5;

    [Header("Movimento")]
    public float velocidade = 2f;
    public float distanciaPatrulha = 3f;

    [Header("Tiro")]
    public GameObject prefabTiro;
    public float velocidadeTiro = 5f;
    public float intervaloTiro = 2f;

    [Header("Teleporte")]
    public Transform[] pontosTeleporte;
    public float intervaloTeleporte = 10f;
    public float intervaloTeleporteFuria = 5f;

    [Header("Furia")]
    public float velocidadeTiroFuria = 9f;
    public float intervaloTiroFuria = 0.8f;
    public float velocidadeFuria = 4f;

    [Header("UI")]
    public GameObject textoFuria;

    [Header("Joia")]
    public GameObject prefabJoia;

    private Vector2 pontoInicial;
    private bool movendoDireita = true;
    private float timerTiro;
    private float timerTeleporte;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private bool tomandoDano = false;
    private bool emFuria = false;
    private bool ativado = false; // começa parado!
    private bool podeTelaportar = false; // teleporte bloqueado no início

    void Start()
    {
        pontoInicial = transform.position;
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        timerTiro = intervaloTiro;
        timerTeleporte = intervaloTeleporte;
    }

    void Update()
    {
        if (!ativado) return; // parado até levar primeiro hit

        Mover();

        timerTiro -= Time.deltaTime;
        if (timerTiro <= 0)
        {
            AtirarTresDirecoes(); // sempre atira para todos os lados!
            timerTiro = emFuria ? intervaloTiroFuria : intervaloTiro;
        }

        // Timer do teleporte
        if (podeTelaportar)
        {
            timerTeleporte -= Time.deltaTime;
            if (timerTeleporte <= 0)
            {
                StartCoroutine(Teleportar());
                timerTeleporte = emFuria ? intervaloTeleporteFuria : intervaloTeleporte;
            }
        }
    }

    void Mover()
    {
        float vel = emFuria ? velocidadeFuria : velocidade;

        if (movendoDireita)
        {
            transform.Translate(Vector2.right * vel * Time.deltaTime);
            if (transform.position.x >= pontoInicial.x + distanciaPatrulha)
                movendoDireita = false;
        }
        else
        {
            transform.Translate(Vector2.left * vel * Time.deltaTime);
            if (transform.position.x <= pontoInicial.x - distanciaPatrulha)
                movendoDireita = true;
        }

        transform.localScale = new Vector3(movendoDireita ? 1 : -1, 1, 1);
    }

    void Atirar()
    {
        SpawnarTiro(new Vector2(movendoDireita ? 1 : -1, 0));
    }
    void AtirarTresDirecoes()
    {
        SpawnarTiro(new Vector2(1, 0));      // direita
        SpawnarTiro(new Vector2(-1, 0));     // esquerda
        SpawnarTiro(new Vector2(0, 1));      // cima
        SpawnarTiro(new Vector2(0, -1));     // baixo
    }

    void SpawnarTiro(Vector2 direcao)
    {
        if (prefabTiro == null) return;
        GameObject tiro = Instantiate(prefabTiro, transform.position, Quaternion.identity);
        float vel = emFuria ? velocidadeTiroFuria : velocidadeTiro;
        tiro.GetComponent<Rigidbody2D>().linearVelocity = direcao * vel;
        Physics2D.IgnoreCollision(tiro.GetComponent<Collider2D>(), GetComponent<Collider2D>());
    }

    public void TomarDano()
    {
        if (tomandoDano) return;
        tomandoDano = true;
        vida--;

        // Primeiro hit — ativa o chefão!
        if (!ativado)
        {
            ativado = true;
            podeTelaportar = true;
        }

        if (vida <= 0)
        {
            Morrer();
            return;
        }

        // Ativa furia abaixo de 3 vidas
        if (vida <= 2 && !emFuria)
        {
            emFuria = true;
            StartCoroutine(MostrarTextoFuria());
        }

        StartCoroutine(PiscarVermelho());
    }

    IEnumerator PiscarVermelho()
    {
        for (int i = 0; i < 3; i++)
        {
            spriteRenderer.color = Color.red;
            yield return new WaitForSeconds(0.15f);
            spriteRenderer.color = Color.white;
            yield return new WaitForSeconds(0.15f);
        }
        tomandoDano = false;
    }

    IEnumerator Teleportar()
    {
        // Pisca antes de teleportar
        for (int i = 0; i < 2; i++)
        {
            spriteRenderer.color = new Color(1, 1, 1, 0.2f);
            yield return new WaitForSeconds(0.2f);
            spriteRenderer.color = Color.white;
            yield return new WaitForSeconds(0.2f);
        }

        // Teleporta
        if (pontosTeleporte.Length > 0)
        {
            int index = Random.Range(0, pontosTeleporte.Length);
            transform.position = pontosTeleporte[index].position;
            pontoInicial = transform.position;
        }
    }

    void Morrer()
    {
        if (prefabJoia != null)
            Instantiate(prefabJoia, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }

    void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Player"))
            other.gameObject.GetComponent<ScriptPlayer>().TomarDano();
    }
    IEnumerator MostrarTextoFuria()
    {
        textoFuria.SetActive(true);
        yield return new WaitForSeconds(3f);
        textoFuria.SetActive(false);
    }
}