using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuPrincipal : MonoBehaviour
{
    public void Jogar()
    {
        SceneManager.LoadScene("GameplayScene");
    }

    public void Sair()
    {
        Application.Quit();
    }
}
