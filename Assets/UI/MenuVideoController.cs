using UnityEngine;
using UnityEngine.Video;

[RequireComponent(typeof(VideoPlayer))]
public class MenuVideoController : MonoBehaviour
{
    [Header("Videos")]
    public VideoClip introVideo;
    public VideoClip loopVideo;

    [Header("Canvases")]
    public Canvas backgroundCanvas;
    public CanvasGroup uiCanvasGroup;

    private VideoPlayer videoPlayer;
    private bool introFinished = false;

    void Awake()
    {
        videoPlayer = GetComponent<VideoPlayer>();

        // HARD RESET — do not trust Inspector state
        videoPlayer.playOnAwake = false;
        videoPlayer.isLooping = false;
        videoPlayer.clip = null;

        videoPlayer.loopPointReached += OnIntroFinished;

        // INTRO STATE
        backgroundCanvas.sortingOrder = 20;   // ABOVE UI
        uiCanvasGroup.interactable = false;
        uiCanvasGroup.blocksRaycasts = false;
        uiCanvasGroup.alpha = 1f; // visible but locked
    }

    void Start()
    {
        PlayIntro();
    }

    void PlayIntro()
    {
        introFinished = false;

        videoPlayer.clip = introVideo;
        videoPlayer.isLooping = false;

        videoPlayer.Prepare();
        videoPlayer.prepareCompleted += OnPreparedIntro;
    }

    void OnPreparedIntro(VideoPlayer vp)
    {
        vp.prepareCompleted -= OnPreparedIntro;
        vp.Play();
    }

    void OnIntroFinished(VideoPlayer vp)
    {
        if (introFinished)
            return;

        introFinished = true;

        // SWITCH TO LOOP
        vp.loopPointReached -= OnIntroFinished;

        vp.Stop();
        vp.clip = loopVideo;
        vp.isLooping = true;
        vp.Play();

        // MOVE VIDEO BEHIND UI
        backgroundCanvas.sortingOrder = 0;

        // ENABLE UI
        uiCanvasGroup.interactable = true;
        uiCanvasGroup.blocksRaycasts = true;
    }
}
