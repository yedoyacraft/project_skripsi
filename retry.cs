using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Retry : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI text;   // drag di Inspector

    private void Awake()
    {
        // Jika lupa drag, coba cari otomatis di anak
        if (text == null)
            text = GetComponentInChildren<TextMeshProUGUI>();
    }

    private void Start()
    {
        string sc = PlayerPrefs.GetFloat("score", 0f).ToString("F2");

        if (text != null)
            text.SetText(sc);
        else
            Debug.LogWarning("Text belum di‑assign di Retry.cs, isi dari Inspector!");
    }

    public void SwitchTo(string sceneName) => SceneManager.LoadScene(sceneName);

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
            Application.Quit();
    }
}
