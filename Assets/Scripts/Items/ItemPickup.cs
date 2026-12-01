using UnityEngine;

namespace patos_estructuras
{
    // Reemplaza los 'P' y 'L' de Panesyllaves.cs: un objeto en el mapa que el pato
    // recoge al tocarlo. Necesita un Collider2D (se pone en Is Trigger solo).
    [RequireComponent(typeof(Collider2D))]
    public class ItemPickup : MonoBehaviour
    {
        public ItemData item;
        [Tooltip("Márcalo para las plumas coleccionables del HUD (3/5). No van al inventario.")]
        public bool esPlumaColeccionable;

        bool recogido;

        void Reset()
        {
            GetComponent<Collider2D>().isTrigger = true;
        }

        void OnTriggerEnter2D(Collider2D otro)
        {
            if (recogido || otro.GetComponentInParent<PlayerController>() == null) return;
            recogido = true;

            if (esPlumaColeccionable)
            {
                if (GameManager.Instance != null) GameManager.Instance.AgregarPluma();
                GameManager.Aviso("Has encontrado una pista.");
            }
            else if (item != null)
            {
                GestorInventario.AgregarItem(item);
                GameManager.Aviso($"Recogiste: {item.nombre}");

                if (EsLlave())
                {
                    EstadoJugador.Instancia?.RecogerLlave();
                }
            }
            else if (EsLlave())
            {
                EstadoJugador.Instancia?.RecogerLlave();
            }

            GameManager.Registrar("Recoger objetos");
            Destroy(gameObject);
        }

        bool EsLlave()
        {
            if (gameObject.name.ToLower().Contains("llave")) return true;
            if (item != null)
            {
                if (item.name.ToLower().Contains("llave")) return true;
                if (!string.IsNullOrEmpty(item.nombre) && item.nombre.ToLower().Contains("llave")) return true;
            }
            return false;
        }
    }
}