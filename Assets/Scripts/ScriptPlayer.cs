using UnityEngine;

public class ScriptPlayer : MonoBehaviour
{
    [Header("Movimento")]
    public float velocidade = 5f;

    [Header("Pulo")]
    public float forcaPulo = 10f;

    [Header("Chão")]
    public Transform groundCheck;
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
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(movimento * velocidade, rb.linearVelocity.y);
    }
}
