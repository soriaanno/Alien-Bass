using UnityEngine;
using UnityEngine.SceneManagement;

public class ZonaGanar : MonoBehaviour
{
    public string escenaFinal = "Final";

    private Collider2D colliderPuerta;

    void Start()
    // Obtener el collider de la puerta para usarlo en las comprobaciones
    {
        colliderPuerta = GetComponent<Collider2D>();
    }
    // Comprobar si el jugador está completamente dentro de la zona de ganar
    private void OnTriggerStay2D(Collider2D other)
    {// Solo reaccionar si el objeto que entra es el jugador
        if (!other.CompareTag("Player"))
            return;

        // Comprobar que todo el jugador está dentro
        if (colliderPuerta.bounds.Contains(other.bounds.min) &&
            colliderPuerta.bounds.Contains(other.bounds.max))
        {// Obtener el componente ControlJugador para guardar el tiempo final antes de cargar la escena
            ControlJugador jugador =
                other.GetComponent<ControlJugador>();
            // Guardar el tiempo final del jugador antes de cargar la escena final
            if (jugador != null)
            {
                jugador.GuardarTiempoFinal();
            }

            // Cargar la escena final
            SceneManager.LoadScene(escenaFinal);
        }
    }
}