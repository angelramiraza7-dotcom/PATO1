using UnityEngine;

namespace patos_estructuras
{
    // Pon este script en la escena del menú y conecta los botones (JUGAR, EXTRAS...).
    // La escena del menú debe tener un objeto con GameManager.
    public class MenuPrincipal : MonoBehaviour
    {
        public void Jugar() { if (GameManager.Instance != null) GameManager.Instance.IniciarHistoria(); }
        public void ModoContrarreloj() { if (GameManager.Instance != null) GameManager.Instance.IniciarContrarreloj(); }
        public void ModoInfiltracion() { if (GameManager.Instance != null) GameManager.Instance.IniciarInfiltracion(); }

        public void Salir()
        {
            Application.Quit();
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#endif
        }
    }
}
