using UnityEngine;

public class ControlCamara : MonoBehaviour
{
    public Transform jugador;

    public float minX = -6.1f; // Limite izquierdo del nivel
    public float maxX = 6.1f; // Limite derecho del nivel

    public float minY = 0f; // Limite inferior del nivel
    public float maxY = 32f; // Limite superior del nivel

    public Vector3 offset = new Vector3(0, 1, -10); //dsplazamiento de la cámara respecto al jugador

    void LateUpdate()
    {
        if (jugador == null) return;
        // Limita la posición x de la cámara dentro de los límites definidos
        float x = Mathf.Clamp(jugador.position.x, minX, maxX); 
        float y = Mathf.Clamp(jugador.position.y, minY, maxY); 

        transform.position = new Vector3(
            x + offset.x,
            y + offset.y,
            offset.z
        );
    }
}