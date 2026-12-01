using UnityEngine;
using UnityEngine.Events;

namespace patos_estructuras
{
    // Sirve para: puertas con llave, jaulas/cerraduras que se fuerzan con la pluma
    // y la salida de cada nivel (marca "Es Salida Del Nivel").
    public class Door : Interactable
    {
        [Header("Requisito")]
        public bool requiereItem;
        public ItemType itemRequerido = ItemType.Llave;
        public bool consumirItem = true;

        [Header("Comportamiento")]
        public bool esSalidaDelNivel;
        [Tooltip("Objeto con el collider que bloquea el paso; se desactiva al abrir.")]
        public GameObject bloqueo;
        public float radioRuidoAlAbrir = 3f;
        public UnityEvent alAbrir;   // aquí conectas animación / sonido

        public bool Abierta { get; private set; }

        public override void Interactuar(PlayerController jugador)
        {
            if (!Abierta)
            {
                if (requiereItem)
                {
                    if (!GestorInventario.Tiene(itemRequerido))
                    {
                        GameManager.Aviso($"Necesitas: {itemRequerido}");
                        return;
                    }
                    if (consumirItem) GestorInventario.QuitarPorTipo(itemRequerido);
                }

                Abierta = true;
                if (bloqueo != null) bloqueo.SetActive(false);
                if (radioRuidoAlAbrir > 0f) NoiseSystem.Emit(transform.position, radioRuidoAlAbrir);

                GameManager.Registrar("Desbloquear puertas");
                alAbrir?.Invoke();
            }

            if (esSalidaDelNivel && GameManager.Instance != null)
                GameManager.Instance.CompletarNivel();
        }
    }
}
