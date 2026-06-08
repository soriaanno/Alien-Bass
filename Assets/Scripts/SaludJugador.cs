using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SaludJugador : MonoBehaviour
{
    [Header("Vida")]
    public int vidaMaxima = 3;
    public float tiempoInvulnerable = 1f; // Tiempo que el jugador será invulnerable después de recibir daño

    [Header("HUD")]
    public HUDVidas hudVidas;

    private int vidaActual;
    private bool invulnerable;

    private SpriteRenderer spriteRenderer;
    private Color colorOriginal;

    void Start()
    {
        vidaActual = vidaMaxima;

        spriteRenderer = GetComponent<SpriteRenderer>();
        colorOriginal = spriteRenderer.color;

        if (hudVidas != null)
        {
            hudVidas.ActualizarVidas(vidaActual);
        }
    }
    // Método público para que otros scripts puedan llamar cuando el jugador reciba daño
    public void RecibirDanio(int cantidad)
    {
        if (invulnerable)
            return;

        vidaActual -= cantidad;

        Debug.Log("Vida: " + vidaActual);

        if (hudVidas != null)
        {
            hudVidas.ActualizarVidas(vidaActual);
        }

        if (vidaActual <= 0)
        {
            Morir();
        }
        else
        {
            StartCoroutine(Invulnerabilidad());
        }
    }
    // Corrutina para manejar la invulnerabilidad temporal del jugador
    IEnumerator Invulnerabilidad()
    {
        invulnerable = true;

        float tiempo = 0f;

        while (tiempo < tiempoInvulnerable)
        {
            // Parpadeo del sprite en color rojo para indicar invulnerabilidad
            spriteRenderer.color = Color.red;
            yield return new WaitForSeconds(0.1f);
            // Volver al color original
            spriteRenderer.color = colorOriginal;
            yield return new WaitForSeconds(0.1f);

            tiempo += 0.2f;
        }
        // Asegurarse de que el sprite vuelva a su color original al finalizar la invulnerabilidad
        spriteRenderer.color = colorOriginal;
        invulnerable = false;
    }

    void Morir()
    {
        Debug.Log("GAME OVER");

        SceneManager.LoadScene("GameOver");
    }

    public int ObtenerVidaActual()
    {
        return vidaActual;
    }
}