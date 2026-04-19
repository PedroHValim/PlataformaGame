using UnityEngine;

public class SpawnPlayer : MonoBehaviour
{
    public GameObject prefabPlayer1;
    public GameObject prefabPlayer2;
    public Transform pontoDeSpawn;
    public Sprite spritePlayer1;
    public Sprite spritePlayer2;
    public GameObject[] coracoes;

    void Start()
    {
        string escolha = PlayerPrefs.GetString("PersonagemEscolhido", "Player1");
        GameObject player;

        if (escolha == "Player1")
        {
            player = Instantiate(prefabPlayer1, pontoDeSpawn.position, Quaternion.identity);
            player.GetComponent<SpriteRenderer>().sprite = spritePlayer1;
        }
        else
        {
            player = Instantiate(prefabPlayer2, pontoDeSpawn.position, Quaternion.identity);
            player.GetComponent<SpriteRenderer>().sprite = spritePlayer2;
        }

        player.GetComponent<ScriptPlayer>().coracoes = coracoes;
        player.GetComponent<ScriptPlayer>().AtualizarVida();

        // parallax depois do player instanciado!
        ScriptParallax parallax = FindFirstObjectByType<ScriptParallax>();
        if (parallax != null)
            parallax.player = player.transform;
    }
}