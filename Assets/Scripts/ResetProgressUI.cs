
using UnityEngine;

public class ResetProgressUI : MonoBehaviour
{
    public GameObject panelResetConfirm;

    // Membuka panel konfirmasi
    public void ShowResetPanel()
    {
        panelResetConfirm.SetActive(true);
    }

    // Menutup panel tanpa menghapus progres
    public void CancelReset()
    {
        panelResetConfirm.SetActive(false);
    }

    // Menghapus progres level
    public void ConfirmReset()
    {
        LevelProgression.ResetProgress();
        panelResetConfirm.SetActive(false);

        Debug.Log("Progres level berhasil di-reset!");
    }
}

