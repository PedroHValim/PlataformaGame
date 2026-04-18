using UnityEngine;

public class ScriptInimigo : MonoBehaviour
{
    [Header("Movimento")]
    public float velocidade = 2f;
    public float distanciaPatrulha = 3f;

    [Header("Tiro")]
    public float velocidadeTiro = 5f;
    public float intervalotiro = 2f;
    public GameObject prefabTiro;

    private Vector2 pontoInicial;
    private bool movendoDireita = true;
    private float timerTiro;
    private Animator animator;

    void Start()
    {
        pontoInicial = transform.position;
        animator = GetComponent<Animator>();
        timerTiro = intervalotiro;
    }

    void Update()
    {
        Mover();
        timerTiro -= Time.deltaTime;
        if (timerTiro <= 0)
        {
            Atirar();
            timerTiro = intervalotiro;
        }
    }

    void Mover()
    {
        if (movendoDireita)
        {
            transform.Translate(Vector2.right * velocidade * Time.deltaTime);
            if (transform.position.x >= pontoInicial.x + distanciaPatrulha)
                movendoDireita = false;
        }
        else
        {
            transform.Translate(Vector2.left * velocidade * Time.deltaTime);
            if (transform.position.x <= pontoInicial.x - distanciaPatrulha)
                movendoDireita = true;
        }

        // Virar sprite
        transform.localScale = new Vector3(
            movendoDireita ? 1 : -1, 1, 1);
        
        // Animação
        animator.SetFloat("velocidadeX", movendoDireita ? 1 : -1);
    }

    void Atirar()
    {
        if (prefabTiro != null)
        {
            GameObject tiro = Instantiate(prefabTiro, 
                transform.position, Quaternion.identity);
            tiro.GetComponent<Rigidbody2D>().linearVelocity = 
                new Vector2(movendoDireita ? velocidadeTiro : -velocidadeTiro, 0);
        }
    }
}