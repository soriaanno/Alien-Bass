using UnityEngine;
using TMPro;

public class MostrarTiempoFinal : MonoBehaviour
{
    public TextMeshProUGUI textoTiempo;
    // En el método Start, obtenemos el tiempo final guardado en ControlJugador y lo mostramos en el texto del HUD
    void Start()
    {
        textoTiempo.text =
            "TIEMPO FINAL: " +
            ControlJugador.tiempoFinal.ToString("F1") +
            "s";
    }
}