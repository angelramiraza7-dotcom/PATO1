using UnityEngine;
using UnityEngine.SceneManagement;

public class BotonJugar : MonoBehaviour
{
    public void IrAHistoria()
    {
        SceneManager.LoadScene("Historia");
    }

      public void IrASotano()
    {
        SceneManager.LoadScene("01_Sotano");
    }
}