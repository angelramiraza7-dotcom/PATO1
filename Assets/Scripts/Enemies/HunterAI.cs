using System.Collections;
using UnityEngine;

public class HunterAI : MonoBehaviour
{
    public enum EstadoCazador
    {
        Patrullando,
        Sospechoso,
        Alerta,
        Dormido,
        Distraido
    }

    [Header("Estado")]
    public EstadoCazador estadoInicial = EstadoCazador.Patrullando;
    [SerializeField] private EstadoCazador estadoActual;

    [Header("Movimiento")]
    public float velocidadPatrulla = 1.5f;
    public float velocidadPersecucion = 3.2f;
    public Transform[] puntosPatrulla;
    public float tiempoEspera = 1.5f;
    public SpriteRenderer sprite;
    public bool empiezaMirandoDerecha = true;

    [Header("Visión")]
    public Transform ojos;
    public float distanciaVision = 5f;
    [Range(10f, 170f)] public float anguloVision = 55f;
    public float alturaVision = 1.5f;
    public LayerMask obstaculos;
    public float tiempoParaDetectar = 0.3f;
    public float tiempoPerderJugador = 2.5f;

    [Header("Oído")]
    public float umbralDespertar = 6f;
    public float tiempoSospecha = 2.5f;
    public float tiempoCebo = 4f;

    [Header("Captura")]
    public float distanciaCaptura = 0.9f;
    public float cooldownCaptura = 1.2f;

    [Header("Indicadores Opcionales")]
    public GameObject iconoSospecha;
    public GameObject iconoAlerta;

    private Transform jugador;
    private int indicePatrulla = 0;
    private float temporizadorEspera = 0f;
    private float temporizadorDeteccion = 0f;
    private float temporizadorPerdida = 0f;
    private float temporizadorEstado = 0f;
    private float temporizadorCooldownCaptura = 0f;
    private Vector2 posicionObjetivo;
    private int direccionMirada = 1;

    private bool estaVivo = true;
    public bool EstaVivo => estaVivo;

    private void Start()
    {
        if (sprite == null)
        {
            sprite = GetComponentInChildren<SpriteRenderer>();
        }

        direccionMirada = empiezaMirandoDerecha ? 1 : -1;
        AplicarDireccionVisual();

        GameObject objJugador = GameObject.FindGameObjectWithTag("Player");
        if (objJugador == null)
        {
            objJugador = GameObject.Find("Pato");
        }

        if (objJugador != null)
        {
            jugador = objJugador.transform;
        }

        CambiarEstado(estadoInicial);
    }

    private void Update()
    {
        if (!estaVivo) return;

        if (temporizadorCooldownCaptura > 0f)
        {
            temporizadorCooldownCaptura -= Time.deltaTime;
        }

        switch (estadoActual)
        {
            case EstadoCazador.Patrullando:
                ActualizarPatrulla();
                RevisarVision();
                break;

            case EstadoCazador.Sospechoso:
                ActualizarSospechoso();
                RevisarVision();
                break;

            case EstadoCazador.Alerta:
                ActualizarPersecucion();
                break;

            case EstadoCazador.Dormido:
                // Espera a escuchar un ruido fuerte
                break;

            case EstadoCazador.Distraido:
                ActualizarDistraido();
                break;
        }

        ActualizarIconos();
    }

    // ---------- API pública (usada por otros scripts) ----------

    // Lo usa TrampaCazador
    public void Eliminar()
    {
        if (!estaVivo) return;
        estaVivo = false;
        gameObject.SetActive(false);
    }

    // Lo usa la pluma en PlayerController: distrae al cazador X segundos.
    // Devuelve true si lo logró.
    public bool Distraer(float segundos)
    {
        if (!estaVivo) return false;
        if (estadoActual == EstadoCazador.Alerta) return false;

        posicionObjetivo = transform.position;
        CambiarEstado(EstadoCazador.Distraido);
        temporizadorEstado = segundos;
        return true;
    }

    public void EscucharRuido(Vector2 origenRuido, float intensidad, bool esCebo = false)
    {
        if (!estaVivo) return;

        if (estadoActual == EstadoCazador.Dormido)
        {
            if (intensidad >= umbralDespertar)
            {
                posicionObjetivo = origenRuido;
                CambiarEstado(EstadoCazador.Sospechoso);
                temporizadorEstado = tiempoSospecha;
            }
            return;
        }

        if (estadoActual == EstadoCazador.Alerta) return;

        posicionObjetivo = origenRuido;

        if (esCebo)
        {
            CambiarEstado(EstadoCazador.Distraido);
            temporizadorEstado = tiempoCebo;
        }
        else
        {
            CambiarEstado(EstadoCazador.Sospechoso);
            temporizadorEstado = tiempoSospecha;
        }
    }

    // ---------- Comportamientos ----------

    private void ActualizarPatrulla()
    {
        if (puntosPatrulla == null || puntosPatrulla.Length == 0)
        {
            return;
        }

        Transform destino = puntosPatrulla[indicePatrulla];
        if (destino == null) return;

        Vector2 objetivo = new Vector2(destino.position.x, transform.position.y);
        float distancia = Vector2.Distance(transform.position, objetivo);

        if (distancia > 0.1f)
        {
            MoverHacia(objetivo, velocidadPatrulla);
            temporizadorEspera = 0f;
        }
        else
        {
            temporizadorEspera += Time.deltaTime;
            if (temporizadorEspera >= tiempoEspera)
            {
                temporizadorEspera = 0f;
                indicePatrulla = (indicePatrulla + 1) % puntosPatrulla.Length;
            }
        }
    }

    private void ActualizarSospechoso()
    {
        MoverHacia(new Vector2(posicionObjetivo.x, transform.position.y), velocidadPatrulla * 1.1f);

        temporizadorEstado -= Time.deltaTime;
        if (temporizadorEstado <= 0f)
        {
            CambiarEstado(EstadoCazador.Patrullando);
        }
    }

    private void ActualizarPersecucion()
    {
        if (jugador == null)
        {
            CambiarEstado(EstadoCazador.Patrullando);
            return;
        }

        float distanciaAlJugador = Vector2.Distance(transform.position, jugador.position);

        if (distanciaAlJugador <= distanciaCaptura)
        {
            CapturarJugador();
            return;
        }

        if (VeAlJugador())
        {
            temporizadorPerdida = 0f;
            posicionObjetivo = jugador.position;
            MoverHacia(new Vector2(jugador.position.x, transform.position.y), velocidadPersecucion);
        }
        else
        {
            MoverHacia(new Vector2(posicionObjetivo.x, transform.position.y), velocidadPersecucion * 0.85f);
            temporizadorPerdida += Time.deltaTime;

            if (temporizadorPerdida >= tiempoPerderJugador)
            {
                temporizadorPerdida = 0f;
                CambiarEstado(EstadoCazador.Patrullando);
            }
        }
    }

    private void ActualizarDistraido()
    {
        MoverHacia(new Vector2(posicionObjetivo.x, transform.position.y), velocidadPatrulla);

        temporizadorEstado -= Time.deltaTime;
        if (temporizadorEstado <= 0f)
        {
            CambiarEstado(EstadoCazador.Patrullando);
        }
    }

    private void RevisarVision()
    {
        if (VeAlJugador())
        {
            temporizadorDeteccion += Time.deltaTime;
            if (temporizadorDeteccion >= tiempoParaDetectar)
            {
                temporizadorDeteccion = 0f;
                posicionObjetivo = jugador.position;
                CambiarEstado(EstadoCazador.Alerta);
            }
        }
        else
        {
            temporizadorDeteccion = Mathf.Max(0f, temporizadorDeteccion - Time.deltaTime);
        }
    }

    private bool VeAlJugador()
    {
        if (jugador == null) return false;

        Vector2 origen = ObtenerOrigenOjos();
        Vector2 objetivo = (Vector2)jugador.position + Vector2.up * 0.4f;
        Vector2 haciaJugador = objetivo - origen;
        float distancia = haciaJugador.magnitude;

        if (distancia > distanciaVision) return false;

        if (Mathf.Abs(objetivo.y - origen.y) > alturaVision) return false;

        Vector2 direccionFrente = new Vector2(direccionMirada, 0f);
        float angulo = Vector2.Angle(direccionFrente, haciaJugador.normalized);
        if (angulo > anguloVision * 0.5f) return false;

        RaycastHit2D hit = Physics2D.Raycast(origen, haciaJugador.normalized, distancia, obstaculos);
        return hit.collider == null;
    }

    private void CapturarJugador()
    {
        if (temporizadorCooldownCaptura > 0f) return;

        temporizadorCooldownCaptura = cooldownCaptura;

        if (EstadoJugador.Instancia != null)
        {
            EstadoJugador.Instancia.PerderCorazon(1);
        }
        else
        {
            Debug.LogWarning("No se encontró EstadoJugador.Instancia en la escena.");
        }
    }

    // ---------- Utilidades ----------

    private void MoverHacia(Vector2 destino, float velocidad)
    {
        float dx = destino.x - transform.position.x;
        if (Mathf.Abs(dx) > 0.05f)
        {
            direccionMirada = dx > 0f ? 1 : -1;
            AplicarDireccionVisual();
        }

        transform.position = Vector2.MoveTowards(transform.position, destino, velocidad * Time.deltaTime);
    }

    private void AplicarDireccionVisual()
    {
        if (sprite != null)
        {
            sprite.flipX = direccionMirada < 0;
        }
    }

    private void CambiarEstado(EstadoCazador nuevoEstado)
    {
        estadoActual = nuevoEstado;
        temporizadorDeteccion = 0f;
        temporizadorPerdida = 0f;
    }

    private void ActualizarIconos()
    {
        if (iconoSospecha != null)
        {
            iconoSospecha.SetActive(estadoActual == EstadoCazador.Sospechoso || estadoActual == EstadoCazador.Distraido);
        }

        if (iconoAlerta != null)
        {
            iconoAlerta.SetActive(estadoActual == EstadoCazador.Alerta);
        }
    }

    private Vector2 ObtenerOrigenOjos()
    {
        return ojos != null ? (Vector2)ojos.position : (Vector2)transform.position + Vector2.up * 0.4f;
    }

    private void OnDrawGizmosSelected()
    {
        Vector2 origen = ojos != null ? (Vector2)ojos.position : (Vector2)transform.position + Vector2.up * 0.4f;
        int dir = Application.isPlaying ? direccionMirada : (empiezaMirandoDerecha ? 1 : -1);

        // Rango de captura (rojo)
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, distanciaCaptura);

        // Cono de visión (amarillo)
        Gizmos.color = Color.yellow;
        float mitadAngulo = anguloVision * 0.5f;
        Vector2 dirBase = new Vector2(dir, 0f);

        Vector2 limiteSup = Quaternion.Euler(0f, 0f, mitadAngulo) * dirBase;
        Vector2 limiteInf = Quaternion.Euler(0f, 0f, -mitadAngulo) * dirBase;

        Gizmos.DrawLine(origen, origen + limiteSup * distanciaVision);
        Gizmos.DrawLine(origen, origen + limiteInf * distanciaVision);
    }
}