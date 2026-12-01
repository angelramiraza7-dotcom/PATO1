using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace patos_estructuras
{
    // HUD del GDD: nombre del lugar, corazones, plumas 3/5, 3 slots de inventario,
    // notificaciones y pantallas de pausa / game over / victoria.
    // Todos los campos son opcionales: asigna solo lo que ya tengas diseñado.
    public class HUDController : MonoBehaviour
    {
        [Header("Barra superior")]
        public TMP_Text textoUbicacion;
        public string nombreUbicacion = "Sótano";
        public TMP_Text textoPlumas;
        public TMP_Text textoTiempo;
        public Image[] corazones;

        [Header("Inventario")]
        public Image[] iconosSlots;            // los 3 cuadros (teclas 1, 2, 3)
        public GameObject panelInventario;     // ventana de la tecla I
        public TMP_Text textoItemNombre;
        public TMP_Text textoItemDescripcion;

        [Header("Notificaciones")]
        public GameObject panelNotificacion;
        public TMP_Text textoNotificacion;
        public float segundosNotificacion = 2.5f;

        [Header("Pantallas")]
        public GameObject panelPausa;
        public GameObject panelGameOver;
        public GameObject panelVictoria;
        public TMP_Text textoTiempoFinal;

        GameManager gm;
        Coroutine rutinaNotificacion;

        void Start()
        {
            gm = GameManager.Instance;
            if (gm != null)
            {
                gm.OnVidasCambiaron += ActualizarVidas;
                gm.OnPlumasCambiaron += ActualizarPlumas;
                gm.OnEstadoCambio += ActualizarPantallas;
                gm.OnNotificacion += MostrarNotificacion;
            }
            GestorInventario.OnCambio += ActualizarInventario;

            if (textoUbicacion != null) textoUbicacion.text = nombreUbicacion;
            if (panelNotificacion != null) panelNotificacion.SetActive(false);

            if (gm != null)
            {
                ActualizarVidas(gm.Vidas);
                ActualizarPlumas(gm.Plumas);
                ActualizarPantallas(gm.Estado);
            }
            ActualizarInventario();
        }

        void OnDestroy()
        {
            if (gm != null)
            {
                gm.OnVidasCambiaron -= ActualizarVidas;
                gm.OnPlumasCambiaron -= ActualizarPlumas;
                gm.OnEstadoCambio -= ActualizarPantallas;
                gm.OnNotificacion -= MostrarNotificacion;
            }
            GestorInventario.OnCambio -= ActualizarInventario;
        }

        void Update()
        {
            if (textoTiempo != null && gm != null)
            {
                int t = Mathf.FloorToInt(gm.Tiempo);
                textoTiempo.text = $"{t / 60:00}:{t % 60:00}";
            }
        }

        void ActualizarVidas(int vidas)
        {
            if (corazones == null) return;
            for (int i = 0; i < corazones.Length; i++)
                corazones[i].color = i < vidas ? Color.white : new Color(1f, 1f, 1f, 0.2f);
        }

        void ActualizarPlumas(int plumas)
        {
            if (textoPlumas != null && gm != null)
                textoPlumas.text = $"{plumas}/{gm.plumasPorNivel}";
        }

        void ActualizarInventario()
        {
            if (panelInventario != null) panelInventario.SetActive(GestorInventario.PanelAbierto);

            if (iconosSlots != null)
            {
                for (int i = 0; i < iconosSlots.Length; i++)
                {
                    ItemData item = GestorInventario.Obtener(i);
                    iconosSlots[i].sprite = item != null ? item.icono : null;
                    iconosSlots[i].enabled = item != null && item.icono != null;
                }
            }

            ItemData sel = GestorInventario.Seleccionado;
            if (textoItemNombre != null) textoItemNombre.text = sel != null ? sel.nombre : "Inventario vacío";
            if (textoItemDescripcion != null) textoItemDescripcion.text = sel != null ? sel.descripcion : "";
        }

        void ActualizarPantallas(EstadoJuego estado)
        {
            if (panelPausa != null) panelPausa.SetActive(estado == EstadoJuego.Pausa);
            if (panelGameOver != null) panelGameOver.SetActive(estado == EstadoJuego.GameOver);
            if (panelVictoria != null) panelVictoria.SetActive(estado == EstadoJuego.Victoria);

            if (estado == EstadoJuego.Victoria && textoTiempoFinal != null && gm != null)
            {
                int t = Mathf.FloorToInt(gm.Tiempo);
                textoTiempoFinal.text = $"Tiempo: {t / 60:00}:{t % 60:00}";
            }
        }

        void MostrarNotificacion(string texto)
        {
            if (panelNotificacion == null || !isActiveAndEnabled) return;
            if (rutinaNotificacion != null) StopCoroutine(rutinaNotificacion);
            rutinaNotificacion = StartCoroutine(RutinaNotificacion(texto));
        }

        IEnumerator RutinaNotificacion(string texto)
        {
            if (textoNotificacion != null) textoNotificacion.text = texto;
            panelNotificacion.SetActive(true);
            yield return new WaitForSecondsRealtime(segundosNotificacion);
            panelNotificacion.SetActive(false);
        }

        // ---------- Botones (conéctalos en el OnClick; usan Instance porque el
        // GameManager pasa de escena en escena) ----------
        public void BotonContinuar() { if (GameManager.Instance != null) GameManager.Instance.Continuar(); }
        public void BotonReintentar() { if (GameManager.Instance != null) GameManager.Instance.Reintentar(); }
        public void BotonMenuPrincipal() { if (GameManager.Instance != null) GameManager.Instance.VolverAlMenu(); }
    }
}
