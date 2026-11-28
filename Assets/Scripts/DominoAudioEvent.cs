using Photon.Pun;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class DominoAudioEvents : MonoBehaviour
{
    [Header("Sonido de ficha")]
    [SerializeField] private AudioClip tilePlacedSound;
    [Header("Música de fondo")]
    [SerializeField] private AudioSource backgroundMusicSource;

    [Header("Música de resultado")]
    [SerializeField] private AudioClip winMusic;
    [SerializeField] private AudioClip loseMusic;

    [Header("Configuración")]
    [SerializeField] private DominoGameManager gameManager;

    [Header("Audio Sources")]
    [SerializeField] private AudioSource soundSource;
    [SerializeField] private AudioSource musicSource;

    private void Awake()
    {
        if (soundSource == null)
            soundSource = GetComponent<AudioSource>();

        if (musicSource == null)
        {
            AudioSource[] sources = GetComponents<AudioSource>();

            if (sources.Length > 1)
                musicSource = sources[1];
            else
                musicSource = gameObject.AddComponent<AudioSource>();
        }

        musicSource.playOnAwake = false;
        musicSource.spatialBlend = 0f;
    }

    private void OnEnable()
    {
        if (gameManager == null)
            return;

        gameManager.OnGameFinished += PlayResultMusic;
    }

    private void OnDisable()
    {
        if (gameManager == null)
            return;

        gameManager.OnGameFinished -= PlayResultMusic;
    }

    // Este método será llamado por Photon.
    public void PlayTilePlacedSound()
    {
        if (tilePlacedSound == null)
            return;

        if (soundSource != null)
            soundSource.PlayOneShot(tilePlacedSound);
    }

    private void PlayResultMusic(
    DominoPlayer winner,
    DominoPlayer loser)
{
    if (!PhotonNetwork.InRoom)
        return;

    if (PhotonNetwork.LocalPlayer == null)
        return;

    if (backgroundMusicSource != null)
    {
        backgroundMusicSource.Stop();
    }

    int localActor =
        PhotonNetwork.LocalPlayer.ActorNumber;

    bool localPlayerWon =
        winner != null &&
        winner.ActorNumber == localActor;

    if (localPlayerWon)
        PlayMusic(winMusic);
    else
        PlayMusic(loseMusic);
}

    private void PlayMusic(AudioClip clip)
    {
        if (clip == null)
            return;

        if (musicSource == null)
        {
            Debug.LogWarning(
                "DominoAudioEvents: No hay AudioSource para música."
            );

            return;
        }

        musicSource.Stop();
        musicSource.clip = clip;
        musicSource.loop = true;
        musicSource.Play();
    }

    public void StopResultMusic()
    {
        if (musicSource != null)
        {
            musicSource.Stop();
            musicSource.clip = null;
        }
    }
}