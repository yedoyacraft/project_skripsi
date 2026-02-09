using UnityEngine;
using UnityEngine.SceneManagement;

public class CharacterSelectManager : MonoBehaviour
{
    // Dipanggil dari tombol UI
    public void SelectCharacter(int characterIndex)
    {
        PlayerPrefs.SetInt("SelectedCharacter", characterIndex);
        PlayerPrefs.Save();

        // Ganti nama ini dengan nama scene game kamu
        SceneManager.LoadScene("start");
    }
}
