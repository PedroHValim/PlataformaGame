using UnityEngine;

public class ScriptParallax : MonoBehaviour
{
    public Transform player;
    public float velocidadeParallax = 0.3f;

    private Vector3 posicaoAnterior;

    void Update()
    {
        if (player == null) return; // aguarda o player ser spawado!

        if (posicaoAnterior == Vector3.zero)
            posicaoAnterior = player.position;

        Vector3 diferenca = player.position - posicaoAnterior;
        transform.position += new Vector3(diferenca.x * velocidadeParallax, 0, 0);
        posicaoAnterior = player.position;
    }
}