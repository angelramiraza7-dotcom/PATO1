using UnityEngine;

namespace patos_estructuras
{
    // Escaleras / cambio de plano: pon una en cada extremo y apunta "destino"
    // al Transform de la otra.
    public class Ladder : Interactable
    {
        public Transform destino;

        public override void Interactuar(PlayerController jugador)
        {
            if (destino == null) return;
            jugador.Teletransportar(destino.position);
        }
    }
}
