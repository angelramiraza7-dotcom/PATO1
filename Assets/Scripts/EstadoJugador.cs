using System;
using UnityEngine;

public class EstadoJugador : MonoBehaviour
{
    public static EstadoJugador Instancia { get; private set; }

    public event Action<int, int> OnVidasCambiadas;
    public event Action OnJugadorMurio;

    public bool tieneLlave = false;
    public int puntaje = 0;

    [Header("Salud (Corazones)")]
    public int vidasMaximas = 5;
    public int vidasActuales = 5;

    public bool EstaMuerto => vidasActuales <= 0;

    private void Awake()
    {
        if (Instancia != null && Instancia != this)
        {
            Destroy(gameObject);
            return;
        }

        Instancia = this;
        vidasActuales = Mathf.Clamp(vidasActuales, 0, vidasMaximas);
        DontDestroyOnLoad(gameObject);
    }

    public void RecogerLlave()
    {
        tieneLlave = true;
        Debug.Log("Llave recogida.");
    }

    public void SumarPuntos(int cantidad)
    {
        if (cantidad <= 0) return;

        puntaje += cantidad;
        Debug.Log("Pan recogido: +" + cantidad + " pts | Puntaje total: " + puntaje);
    }

    public void PerderCorazon(int cantidad = 1)
    {
        if (cantidad <= 0 || EstaMuerto) return;

        vidasActuales = Mathf.Max(0, vidasActuales - cantidad);
        Debug.Log("Pato perdió " + cantidad + " corazón(es). Corazones restantes: " + vidasActuales + "/" + vidasMaximas);

        OnVidasCambiadas?.Invoke(vidasActuales, vidasMaximas);

        if (vidasActuales <= 0)
        {
            Debug.Log("GAME OVER: Pato se quedó sin corazones.");
            OnJugadorMurio?.Invoke();
        }
    }

    public void RestaurarCorazones()
    {
        vidasActuales = vidasMaximas;
        OnVidasCambiadas?.Invoke(vidasActuales, vidasMaximas);
    }
}