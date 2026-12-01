using System;
using System.Collections.Generic;

namespace patos_estructuras
{
    // Versión Unity del GestorInventario (Inventario.cs de Santiago).
    // Sigue siendo estático para que el inventario sobreviva al cambiar de nivel,
    // pero ya no usa Console: avisa a la UI con el evento OnCambio.
    public static class GestorInventario
    {
        public static readonly List<ItemData> InventarioJugador = new List<ItemData>();
        static readonly List<ItemData> checkpoint = new List<ItemData>();

        public static int IndiceSeleccionado { get; private set; }
        public static bool PanelAbierto { get; private set; }
        public static event Action OnCambio;

        public static ItemData Seleccionado => Obtener(IndiceSeleccionado);

        public static ItemData Obtener(int indice) =>
            indice >= 0 && indice < InventarioJugador.Count ? InventarioJugador[indice] : null;

        public static void AgregarItem(ItemData item)
        {
            if (item == null) return;
            InventarioJugador.Add(item);
            OnCambio?.Invoke();
        }

        public static bool Tiene(ItemType tipo) => InventarioJugador.Exists(i => i.tipo == tipo);

        public static bool QuitarItem(ItemData item)
        {
            bool ok = InventarioJugador.Remove(item);
            if (ok) { Reajustar(); OnCambio?.Invoke(); }
            return ok;
        }

        public static bool QuitarPorTipo(ItemType tipo)
        {
            int idx = InventarioJugador.FindIndex(i => i.tipo == tipo);
            if (idx < 0) return false;
            InventarioJugador.RemoveAt(idx);
            Reajustar();
            OnCambio?.Invoke();
            return true;
        }

        public static void Seleccionar(int indice)
        {
            IndiceSeleccionado = indice;
            Reajustar();
            OnCambio?.Invoke();
        }

        public static void AlternarPanel()
        {
            PanelAbierto = !PanelAbierto;
            OnCambio?.Invoke();
        }

        // Al empezar un nivel se guarda lo que traes; si te atrapan y el nivel se reinicia,
        // se restaura (así no se duplican los objetos que vuelven a aparecer en el mapa).
        public static void GuardarCheckpoint()
        {
            checkpoint.Clear();
            checkpoint.AddRange(InventarioJugador);
        }

        public static void RestaurarCheckpoint()
        {
            InventarioJugador.Clear();
            InventarioJugador.AddRange(checkpoint);
            PanelAbierto = false;
            Reajustar();
            OnCambio?.Invoke();
        }

        public static void Reiniciar()
        {
            InventarioJugador.Clear();
            checkpoint.Clear();
            IndiceSeleccionado = 0;
            PanelAbierto = false;
            OnCambio?.Invoke();
        }

        static void Reajustar()
        {
            int max = Math.Max(0, InventarioJugador.Count - 1);
            if (IndiceSeleccionado > max) IndiceSeleccionado = max;
            if (IndiceSeleccionado < 0) IndiceSeleccionado = 0;
        }
    }
}
