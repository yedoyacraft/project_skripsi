using System.Collections;
using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(VideoPlayer))]
public class IntroVideoPlayer : MonoBehaviour
{
    [Header("Scene berikutnya")]
    public string nextScene = "Play";

    [Header("Fade hitam")]
    public CanvasGroup fadeGroup;   // drag CanvasGroup hitam penuh layar
    public float fadeTime = 1f;     // durasi fade (detik)

    private VideoPlayer vp;
    private bool isLoading;

    void Awake()
    {
        vp = GetComponent<VideoPlayer>();
        vp.loopPointReached += _ => LoadNextScene();

        if (fadeGroup) fadeGroup.alpha = 1f;  // mulai gelap
    }

    IEnumerator Start()
    {
        if (!vp.isPlaying) vp.Play();
        yield return Fade(2f,0f);            // fade‑in ke video
    }

    void Update()
    {
        if (isLoading) return;
        if (Input.anyKeyDown || Input.touchCount > 0)
            LoadNextScene();
    }

    void LoadNextScene()
    {
        if (isLoading) return;
        isLoading = true;
        StartCoroutine(FadeAndLoad());
    }

    // ――――――――――――――――――――――― helper ――――――――――――――――――――――
    IEnumerator FadeAndLoad()
    {
        yield return Fade(0f, 1f);                                 // fade‑out
        yield return SceneManager.LoadSceneAsync(nextScene);       // load scene
    }

    IEnumerator Fade(float from, float to)
    {
        if (!fadeGroup) yield break;
        float t = 0f;
        while (t < 1f)
        {
            t += Time.unscaledDeltaTime / fadeTime;
            fadeGroup.alpha = Mathf.Lerp(from, to, t);
            yield return null;
        }
        fadeGroup.alpha = to;
    }
}
