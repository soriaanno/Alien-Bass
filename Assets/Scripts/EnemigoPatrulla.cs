using UnityEngine;

public class EnemigoPatrulla : MonoBehaviour
{
    [Header("Movimiento")]
    public float velocidad = 2f;

    [Header("Velocidad Random")]
    public float velocidadMin = 2f;
    public float velocidadMax = 6f;

    [Header("Límites")]
    public Transform limiteIzquierdo; // Punto que marca el límite izquierdo del movimiento
    public Transform limiteDerecho; // Punto que marca el límite derecho del movimiento

    private bool moviendoDerecha;

    void Start()
    {
        // DIRECCIÓN RANDOM INICIAL
        moviendoDerecha = Random.value > 0.5f;

        // VELOCIDAD RANDOM INICIAL
        velocidad = Random.Range(velocidadMin, velocidadMax);

        // Ajustar sprite inicial correctamente
        GirarSprite();
    }

    void Update()
    {
        // MOVIMIENTO
        // Si se mueve a la derecha
        if (moviendoDerecha)
        {
            transform.Translate(Vector2.right * velocidad * Time.deltaTime);

            if (transform.position.x >= limiteDerecho.position.x)
            {
                moviendoDerecha = false;

                velocidad = Random.Range(velocidadMin, velocidadMax);

                GirarSprite();
            }
        }
        // Si no se mueve a la derecha, pues todo a la izquierda
        else
        {
            transform.Translate(Vector2.left * velocidad * Time.deltaTime);

            if (transform.position.x <= limiteIzquierdo.position.x)
            {
                moviendoDerecha = true;

                velocidad = Random.Range(velocidadMin, velocidadMax);

                GirarSprite();
            }
        }
    }
    // Método para girar el sprite según la dirección de movimiento
    void GirarSprite()
    {
        Vector3 escala = transform.localScale;

        //el sprite d normal mira a la izquierda
        if (moviendoDerecha)
        {
            escala.x = -Mathf.Abs(escala.x); // derecha
        }
        else
        {
            escala.x = Mathf.Abs(escala.x);  // izquierda
        }

        transform.localScale = escala;
    }
    // Método para detectar colisiones con el jugador
    private void OnTriggerEnter2D(Collider2D other)
    {
        SaludJugador salud = other.GetComponent<SaludJugador>();

        if (salud != null)
        {
            salud.RecibirDanio(1);
        }
    }
}