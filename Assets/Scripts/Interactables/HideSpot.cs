namespace patos_estructuras
{
    // Escondite (detrás de objetos, dentro del sombrero...). E para entrar y E para salir.
    // Mientras está escondido, los cazadores no lo ven ni lo pueden atrapar.
    public class HideSpot : Interactable
    {
        public override void Interactuar(PlayerController jugador)
        {
            jugador.AlternarEsconder(this);
        }
    }
}
