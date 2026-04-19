using UnityEngine;

public class ScriptJoia : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            ScriptPortaSala porta = FindFirstObjectByType<ScriptPortaSala>();
            if (porta != null)
                porta.DesbloquearPorta();
            
            Destroy(gameObject);
        }
    }
}