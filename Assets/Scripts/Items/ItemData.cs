using UnityEngine;

namespace patos_estructuras
{
    public enum ItemType { Pan, Pluma, Sombrero, Llave, Farol, Nota }

    // Versión Unity de la clase Item de Inventario.cs.
    // Se crea desde el menú: Assets > Create > DuckScape > Item
    [CreateAssetMenu(menuName = "DuckScape/Item", fileName = "NuevoItem")]
    public class ItemData : ScriptableObject
    {
        public ItemType tipo;
        public string nombre;
        [TextArea] public string descripcion;
        public Sprite icono;
        [Tooltip("Si es true, se gasta al usarlo (ej. el pan). La pluma y el sombrero normalmente no.")]
        public bool consumible = true;
    }
}
