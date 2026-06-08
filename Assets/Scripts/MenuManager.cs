using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    // Ir a la escena de juego
    public void Jugar()
    {
        SceneManager.LoadScene("Gameplay");
    }

    // Ir a la sinopsis
    public void Sinopsis()
    {
        SceneManager.LoadScene("Sinopsis");
    }

    // Volver al menú principal
    public void Menu()
    {
        SceneManager.LoadScene("Menu");
    }

    // Salir del juego
    public void Salir()
    {
        Application.Quit();

        // En el editor de Unity, Application.Quit() no detiene el juego, así que también detenemos la reproducción en el editor
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}