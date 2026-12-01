using UnityEngine;
using UnityEngine.Events;

namespace patos_estructuras
{
    // Las formas "graciosas" de vengarse (cuchillos, licuadora, sartén...).
    // Pon el objeto donde pasa/cocina el cazador. Si el pato lo activa con E y el cazador
    // está dentro del alcance, lo elimina y aparece la recompensa (p. ej. la llave).
    public class TrampaCazador : Interactable
    {
        public HunterAI objetivo;
        public float alcance = 1.5f;

        [Header("Requisito opcional")]
        public bool requiereItem;
        public ItemType itemRequerido = ItemType.Pan;

        [Header("Resultado")]
        [Tooltip("Objeto desactivado al inicio (ej. un ItemPickup de la llave). Aparece donde cae el cazador.")]
        public GameObject recompensa;
        public UnityEvent alActivar;   // animación / sonido de la trampa

        bool usada;

        public override void Interactuar(PlayerController jugador)
        {
            if (usada) return;

            if (requiereItem && !GestorInventario.Tiene(itemRequerido))
            {
                GameManager.Aviso($"Necesitas: {itemRequerido}");
                return;
            }

            bool cazadorEnRango = objetivo != null && objetivo.EstaVivo &&
                Vector2.Distance(transform.position, objetivo.transform.position) <= alcance;

            if (!cazadorEnRango)
            {
                GameManager.Aviso("Todavía no es el momento...");
                return;
            }

            usada = true;
            alActivar?.Invoke();
            objetivo.Eliminar();

            if (recompensa != null)
            {
                recompensa.transform.position = objetivo.transform.position;
                recompensa.SetActive(true);
            }
            GameManager.Registrar($"Eliminar a {objetivo.name}");
        }
    }
}
