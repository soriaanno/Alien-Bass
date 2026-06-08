using UnityEngine;
using UnityEngine.UI;

public class HUDVidas : MonoBehaviour
{
    public Image[] corazones;

    public Sprite corazonLleno;
    public Sprite corazonVacio;

    // Método público para actualizar el HUD de vidas, que será llamado desde SaludJugador
    public void ActualizarVidas(int vidasActuales)
    {
        // Recorre cada corazón en el HUD y actualiza su sprite según el número de vidas actuales
        for (int i = 0; i < corazones.Length; i++)
        {
            // Si el índice del corazón es menor que las vidas actuales, muestra un corazón lleno, de lo contrario, muestra un corazón vacío
            if (i < vidasActuales)
            {
                // Mostrar un corazón lleno
                corazones[i].sprite = corazonLleno;
            }
            else // Mostrar un corazón vacío
            {
                corazones[i].sprite = corazonVacio;
            }
        }
    }
}