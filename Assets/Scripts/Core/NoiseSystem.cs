using System;
using UnityEngine;

namespace patos_estructuras
{
    // Canal de ruido: cualquiera emite, los cazadores escuchan.
    // Brandon (dormido) solo despierta con ruidos fuertes; el pan es un "cebo".
    public static class NoiseSystem
    {
        // posición, radio del ruido, esCebo
        public static event Action<Vector2, float, bool> OnNoise;

        public static void Emit(Vector2 posicion, float radio, bool esCebo = false)
        {
            OnNoise?.Invoke(posicion, radio, esCebo);
        }
    }
}
