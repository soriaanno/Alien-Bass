using UnityEngine;
using UnityEngine.SceneManagement;

public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance;

    public AudioClip musicaMenu;
    public AudioClip musicaGameplay;
    public AudioClip musicaGameOver;
    public AudioClip musicaGanar;

    private AudioSource audioSource;

    void Awake()
    {
        // Singleton para que solo haya un MusicManager en toda la aplicación
        if (Instance == null)
        {
            // Si no existe un MusicManager, asignar este como el único y no destruirlo al cargar nuevas escenas
            Instance = this;
            DontDestroyOnLoad(gameObject);

            audioSource = GetComponent<AudioSource>();

            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        else
        {
            // Si ya existe un MusicManager, destruir el duplicado
            Destroy(gameObject);
        }
    }

    void Start()
    {
        audioSource.clip = musicaMenu;
        audioSource.Play();
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        AudioClip nuevaMusica = null;
        // Cambia la música según el nombre de la escena
        switch (scene.name)
        {
            // Las escenas "Menu" y "Sinopsis" comparten la misma música
            case "Menu":
            case "Sinopsis":

                nuevaMusica = musicaMenu;
                break;

            case "Gameplay":
                nuevaMusica = musicaGameplay;
                break;

            case "GameOver":
                nuevaMusica = musicaGameOver;
                break;

            case "Ganar":
                nuevaMusica = musicaGanar;
                break;
        }
        // Si la música es diferente a la actual, cámbiala
        if (nuevaMusica != null && audioSource.clip != nuevaMusica)
        {
            audioSource.clip = nuevaMusica;
            audioSource.Play();
        }
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
}