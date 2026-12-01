using UnityEngine;

namespace patos_estructuras
{
    // Base de todo lo que el pato puede usar con la tecla E
    // (puertas, escaleras, escondites, trampas para cazadores...).
    // El objeto necesita un Collider2D (puede ser Trigger).
    public abstract class Interactable : MonoBehaviour
    {
        public abstract void Interactuar(PlayerController jugador);
    }
}
