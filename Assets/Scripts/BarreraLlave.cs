using UnityEngine;

public class BarreraLlave : MonoBehaviour
{
    private Collider2D col;

    private void Awake()
    {
        col = GetComponent<Collider2D>();
    }

    private void Update()
    {
        bool tieneLlave = EstadoJugador.Instancia != null && EstadoJugador.Instancia.tieneLlave;

        if (col != null)
        {
            col.enabled = !tieneLlave;
        }
    }
}