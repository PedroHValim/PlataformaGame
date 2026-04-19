using UnityEngine;

public class ScriptTiro : MonoBehaviour
{
    public bool tiroDoInimigo = false;
    void Start()
    {
        Destroy(gameObject, 3f); // some após 3 segundos
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (tiroDoInimigo)
        {
            if (other.CompareTag("Player"))
            {
                other.GetComponent<ScriptPlayer>().TomarDano();
                Destroy(gameObject);
            }
        }
        else
        {
            if (other.CompareTag("Inimigo"))
            {
                other.GetComponent<ScriptInimigo>().TomarDano();
                Destroy(gameObject);
            }
        }

        if (other.CompareTag("Chao"))
        {
            Destroy(gameObject);
        }

        if (other.CompareTag("Chefao"))
        {
            ScriptChefao chefao = other.GetComponent<ScriptChefao>();
            if (chefao != null)
            {
                chefao.TomarDano();
                Destroy(gameObject);
            }
        }
    }
}