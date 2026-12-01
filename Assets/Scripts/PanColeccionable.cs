using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class PanColeccionable : MonoBehaviour
{
    [SerializeField] private int puntos = 10;
    private bool recogido = false;

    private void Reset()
    {
        Collider2D col = GetComponent<Collider2D>();
        col.isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (recogido) return;

        if (other.CompareTag("Player") || other.gameObject.name == "Pato" || other.GetComponentInParent<EstadoJugador>() != null)
        {
            recogido = true;

            if (EstadoJugador.Instancia != null)
            {
                EstadoJugador.Instancia.SumarPuntos(puntos);
            }
            else
            {
                Debug.LogWarning("No hay EstadoJugador.Instancia en la escena.");
            }

            Destroy(gameObject);
        }
    }
}