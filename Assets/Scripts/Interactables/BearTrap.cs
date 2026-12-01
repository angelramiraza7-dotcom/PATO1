using UnityEngine;
using UnityEngine.Events;

namespace patos_estructuras
{
    // Trampa para osos (Nivel 1): quita vida y hace ruido fuerte (puede despertar a Brandon).
    [RequireComponent(typeof(Collider2D))]
    public class BearTrap : MonoBehaviour
    {
        public int dano = 1;
        public float radioRuido = 8f;
        public UnityEvent alActivar;   // animación de la trampa cerrándose

        bool activa = true;

        void Reset()
        {
            GetComponent<Collider2D>().isTrigger = true;
        }

        void OnTriggerEnter2D(Collider2D otro)
        {
            if (!activa || otro.GetComponentInParent<PlayerController>() == null) return;
            activa = false;

            NoiseSystem.Emit(transform.position, radioRuido);
            if (GameManager.Instance != null) GameManager.Instance.QuitarVida(dano);
            GameManager.Aviso("¡Una trampa para osos!");
            alActivar?.Invoke();
        }
    }
}
