using UnityEngine;

public class ScriptTiro : MonoBehaviour
{
    void Start()
    {
        Destroy(gameObject, 3f); // some após 3 segundos
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // dano ao player (implementamos depois)
            Destroy(gameObject);
        }
        if (other.CompareTag("Chao"))
        {
            Destroy(gameObject);
        }
    }
}