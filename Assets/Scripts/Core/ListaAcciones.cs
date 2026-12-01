using System;
using System.Collections.Generic;
using UnityEngine;

namespace patos_estructuras
{
    // Versión Unity de ListaAcciones.cs (Kelian). Mismas operaciones (agregar, mostrar,
    // buscar, eliminar) pero ahora funciona como registro de lo que hace el pato:
    // sirve para logros, estadísticas del modo Contrarreloj y la galería de coleccionables.
    public class ListaAcciones
    {
        private readonly List<string> acciones = new List<string>();

        public IReadOnlyList<string> Acciones => acciones;
        public event Action<string> OnAccionAgregada;

        // INSERTAR
        public void AgregarAccion(string accion)
        {
            acciones.Add(accion);
            OnAccionAgregada?.Invoke(accion);
        }

        // MOSTRAR (en la consola de Unity)
        public void MostrarAcciones()
        {
            Debug.Log("=== ACCIONES DEL PATO ===\n- " + string.Join("\n- ", acciones));
        }

        // BUSCAR
        public bool BuscarAccion(string accion) => acciones.Contains(accion);

        // ELIMINAR
        public void EliminarAccion(string accion) => acciones.Remove(accion);

        public void Limpiar() => acciones.Clear();
    }
}
