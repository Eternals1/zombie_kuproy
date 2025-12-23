using UnityEngine;

public class HideCursor : MonoBehaviour
{
    void Start()
    {
        // Sembunyikan cursor
        Cursor.visible = false;

        // Opsional: kunci cursor di dalam jendela game
        // CursorLockMode.Locked = disembunyi + dikunci di tengah
        // CursorLockMode.Confined = tetap di dalam window saja
        Cursor.lockState = CursorLockMode.Confined;
    }

    void OnDisable()
    {
        // Saat script mati (misal pindah scene / stop game),
        // balikin cursor seperti semula.
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }
}
