using UnityEngine;
using UnityEngine.SceneManagement;

public class CambioEscena : MonoBehaviour
{
    [Header("Nombre exacto de la escena destino")]
    [SerializeField] private string nombreEscenaDestino;

    [Header("¿Requiere llave para pasar?")]
    [SerializeField] private bool requiereLlave = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") || other.gameObject.name == "Pato")
        {
            if (requiereLlave && (EstadoJugador.Instancia == null || !EstadoJugador.Instancia.tieneLlave))
            {
                Rigidbody2D rb = other.GetComponentInParent<Rigidbody2D>();
                if (rb != null)
                {
                    rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
                }

                Debug.Log("Necesitas la llave para avanzar.");
                return;
            }

            if (!string.IsNullOrEmpty(nombreEscenaDestino))
            {
                SceneManager.LoadScene(nombreEscenaDestino);
            }
            else
            {
                Debug.LogWarning("Falta asignar nombreEscenaDestino en " + gameObject.name);
            }
        }
    }
}