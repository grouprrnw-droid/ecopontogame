using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuInformativo : MonoBehaviour
{

    public string nomeDoMenuPrincipal;

    public void VoltarParaMenu()
    {
        Time.timeScale = 1f; 
        SceneManager.LoadScene(nomeDoMenuPrincipal);
    }
}
