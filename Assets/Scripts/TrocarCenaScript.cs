using UnityEngine;
using UnityEngine.SceneManagement;

public class TrocaCena : MonoBehaviour
{
    public void SelecionarPersonagem(string nomePersonagem)
    {
        PlayerPrefs.SetString("PersonagemEscolhido", nomePersonagem);
        SceneManager.LoadScene("Cena1");
    }

    public void RecarregarCena()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}