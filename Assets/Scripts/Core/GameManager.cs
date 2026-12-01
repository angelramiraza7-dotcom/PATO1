using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace patos_estructuras
{
    public enum EstadoJuego { Jugando, Pausa, GameOver, Victoria }
    public enum ModoJuego { Historia, Contrarreloj, InfiltracionPerfecta }

    // Cerebro del juego: vidas, plumas, niveles, pausa, game over y victoria.
    // Va en un objeto vacío en la escena del menú (y opcionalmente en cada nivel para
    // poder probarlos solos; los duplicados se destruyen solos).
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("Configuración")]
        public ModoJuego modo = ModoJuego.Historia;
        public int vidasMaximas = 4;
        public int plumasPorNivel = 5;
        public string escenaMenu = "MenuPrincipal";
        public string[] escenasNiveles = { "Nivel1_Sotano", "Nivel2_Cocina", "Nivel3_Sala" };

        public EstadoJuego Estado { get; private set; } = EstadoJuego.Jugando;
        public int Vidas { get; private set; }
        public int Plumas { get; private set; }
        public int NivelActual { get; private set; }
        public float Tiempo { get; private set; }
        public readonly ListaAcciones Acciones = new ListaAcciones();

        public event Action<int> OnVidasCambiaron;
        public event Action<int> OnPlumasCambiaron;
        public event Action<EstadoJuego> OnEstadoCambio;
        public event Action<string> OnNotificacion;

        // ---------- Atajos estáticos (para no repetir null-checks en otros scripts) ----------
        public static void Aviso(string texto) { if (Instance != null) Instance.Notificar(texto); }
        public static void Registrar(string accion) { if (Instance != null) Instance.RegistrarAccion(accion); }

        void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            // Si pruebas un nivel directamente, detecta en cuál estás.
            NivelActual = Mathf.Max(0, Array.IndexOf(escenasNiveles, SceneManager.GetActiveScene().name));
            NuevaPartida();
        }

        void Update()
        {
            if (Estado == EstadoJuego.Jugando) Tiempo += Time.deltaTime;

            if (Input.GetKeyDown(KeyCode.Escape) && SceneManager.GetActiveScene().name != escenaMenu)
            {
                if (Estado == EstadoJuego.Jugando) CambiarEstado(EstadoJuego.Pausa);
                else if (Estado == EstadoJuego.Pausa) CambiarEstado(EstadoJuego.Jugando);
            }
        }

        // ---------- Inicio de partida (se conectan a botones del menú) ----------
        public void IniciarHistoria() => IniciarJuego(ModoJuego.Historia);
        public void IniciarContrarreloj() => IniciarJuego(ModoJuego.Contrarreloj);
        public void IniciarInfiltracion() => IniciarJuego(ModoJuego.InfiltracionPerfecta);

        public void IniciarJuego(ModoJuego nuevoModo)
        {
            modo = nuevoModo;
            NuevaPartida();
            CargarNivel(0);
        }

        void NuevaPartida()
        {
            Vidas = vidasMaximas;
            Plumas = 0;
            Tiempo = 0f;
            Acciones.Limpiar();
            GestorInventario.Reiniciar();
            GestorInventario.GuardarCheckpoint();
            OnVidasCambiaron?.Invoke(Vidas);
            OnPlumasCambiaron?.Invoke(Plumas);
            CambiarEstado(EstadoJuego.Jugando);
        }

        // ---------- Eventos de juego ----------
        public void AgregarPluma()
        {
            Plumas++;
            OnPlumasCambiaron?.Invoke(Plumas);
        }

        // Trampas: duele, pero el pato sigue en el nivel.
        public void QuitarVida(int cantidad = 1)
        {
            if (Estado != EstadoJuego.Jugando) return;
            Vidas = Mathf.Max(0, Vidas - cantidad);
            OnVidasCambiaron?.Invoke(Vidas);
            if (Vidas == 0) TerminarJuego(false);
        }

        // Un cazador vio al pato (pasó a Alerta). Solo importa en Infiltración Perfecta.
        public void JugadorDetectado()
        {
            if (Estado != EstadoJuego.Jugando || modo != ModoJuego.InfiltracionPerfecta) return;
            NuevaPartida();
            CargarNivel(0);
        }

        // Un cazador alcanzó al pato: pierde una vida y el nivel se reinicia.
        public void JugadorAtrapado()
        {
            if (Estado != EstadoJuego.Jugando) return;
            QuitarVida(1);
            if (Vidas > 0) ReiniciarNivel();
        }

        public void CompletarNivel()
        {
            if (Estado != EstadoJuego.Jugando) return;
            RegistrarAccion($"Nivel {NivelActual + 1} completado");
            if (NivelActual + 1 >= escenasNiveles.Length) TerminarJuego(true);
            else CargarNivel(NivelActual + 1);
        }

        // ---------- Escenas ----------
        void CargarNivel(int indice)
        {
            NivelActual = Mathf.Clamp(indice, 0, escenasNiveles.Length - 1);
            Plumas = 0;
            OnPlumasCambiaron?.Invoke(Plumas);
            GestorInventario.GuardarCheckpoint();
            CambiarEstado(EstadoJuego.Jugando);
            SceneManager.LoadScene(escenasNiveles[NivelActual]);
        }

        public void ReiniciarNivel()
        {
            GestorInventario.RestaurarCheckpoint();
            Plumas = 0;
            OnPlumasCambiaron?.Invoke(Plumas);
            CambiarEstado(EstadoJuego.Jugando);
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        // Después de un Game Over: mismo nivel, vidas completas.
        public void Reintentar()
        {
            Vidas = vidasMaximas;
            OnVidasCambiaron?.Invoke(Vidas);
            ReiniciarNivel();
        }

        public void VolverAlMenu()
        {
            CambiarEstado(EstadoJuego.Jugando);
            SceneManager.LoadScene(escenaMenu);
        }

        public void Pausar() { if (Estado == EstadoJuego.Jugando) CambiarEstado(EstadoJuego.Pausa); }
        public void Continuar() { if (Estado == EstadoJuego.Pausa) CambiarEstado(EstadoJuego.Jugando); }

        // ---------- Utilidades ----------
        public void Notificar(string texto) => OnNotificacion?.Invoke(texto);

        public void RegistrarAccion(string accion)
        {
            if (!Acciones.BuscarAccion(accion)) Acciones.AgregarAccion(accion);
        }

        void TerminarJuego(bool victoria)
        {
            CambiarEstado(victoria ? EstadoJuego.Victoria : EstadoJuego.GameOver);
        }

        void CambiarEstado(EstadoJuego nuevo)
        {
            Estado = nuevo;
            Time.timeScale = nuevo == EstadoJuego.Jugando ? 1f : 0f;
            OnEstadoCambio?.Invoke(nuevo);
        }
    }
}
