using UnityEngine;
using TMPro;

public class ControlJugador : MonoBehaviour
{
    [Header("Movimiento")]
    public float velocidad = 7f;

    [Header("Salto")]
    public float fuerzaSalto = 14f;

    [Header("Suelo")]
    public Transform comprobadorSuelo; // Punto desde el que se comprobará si el jugador está tocando el suelo
    public float radioSuelo = 0.2f;
    public LayerMask capaSuelo; // Capa que representa el suelo

    [Header("HUD")]
    public TextMeshProUGUI textoAltura;
    public TextMeshProUGUI textoTiempo;

    private float alturaInicialDelNivel;
    private bool alturaBaseFijada = false; // Para asegurarnos de fijar la altura base solo una vez

    private float tiempoJuego = 0f;

    // guardamos aquí el tiempo final para usarlo en la escena d Ganar 
    public static float tiempoFinal;

    private Rigidbody2D rb;
    private Animator anim;
    private bool enSuelo;
    private float movimiento;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        // Movimiento horizontal
        movimiento = Input.GetAxisRaw("Horizontal");

        // Comprobar suelo
        enSuelo = Physics2D.OverlapCircle(
            comprobadorSuelo.position,
            radioSuelo,
            capaSuelo
        );

        anim.SetBool("enSuelo", enSuelo);

        // Salto
        if (Input.GetKeyDown(KeyCode.Space) && enSuelo)
        {
            rb.linearVelocity = new Vector2(
                rb.linearVelocity.x,
                fuerzaSalto
            );

            anim.SetTrigger("SaltoTrigger");
        }

        // Temporizador
        tiempoJuego += Time.deltaTime;

        if (textoTiempo != null)
        {
            textoTiempo.text = "TIEMPO: " + tiempoJuego.ToString("F1") + "s";
        }

        // Altura
        CalcularAlturaHUD();
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(
            movimiento * velocidad,
            rb.linearVelocity.y
        );
    }
    // Calcula la altura actual del jugador y la muestra en el HUD
    void CalcularAlturaHUD()
    {

        if (enSuelo && !alturaBaseFijada)
        {
            alturaInicialDelNivel = transform.position.y;
            alturaBaseFijada = true;
        }
        // Solo actualizamos el texto de altura si ya hemos fijado la altura base
        if (textoAltura != null && alturaBaseFijada)
        {
            float alturaActual = transform.position.y - alturaInicialDelNivel;

            if (alturaActual < 0)
                alturaActual = 0f;

            textoAltura.text = "ALTURA: " + alturaActual.ToString("F1") + "M";
        }
    }

    // Llamar cuando el jugador llegue al final
    public void GuardarTiempoFinal()
    {
        tiempoFinal = tiempoJuego;
    }
    //para visualizar el área de comprobación del suelo en el editor
    private void OnDrawGizmosSelected()
    {
        if (comprobadorSuelo != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(
                comprobadorSuelo.position,
                radioSuelo
            );
        }
    }
}