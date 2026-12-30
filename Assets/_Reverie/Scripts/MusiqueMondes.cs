using UnityEngine;

public class MusiqueMondes : MonoBehaviour
{
    public GameObject mondeReve;
    public AudioClip musiqueReel;
    public AudioClip musiqueReve;
    public AudioClip sonBascule;
    public float volumeMusique = 0.4f;

    AudioSource sourceReel;
    AudioSource sourceReve;
    AudioSource sourceEffets;
    bool etaitDansLeReve = false;

    void Start()
    {
        sourceReel = CreerMusique(musiqueReel);
        sourceReve = CreerMusique(musiqueReve);
        sourceEffets = gameObject.AddComponent<AudioSource>();
    }

    void Update()
    {
        bool dansLeReve = mondeReve.activeSelf;

        if (dansLeReve != etaitDansLeReve)
        {
            if (sonBascule != null) sourceEffets.PlayOneShot(sonBascule);
            etaitDansLeReve = dansLeReve;
        }

        // Une musique monte pendant que l'autre descend
        float pas = Time.deltaTime * volumeMusique * 2f;
        sourceReel.volume = Mathf.MoveTowards(sourceReel.volume, dansLeReve ? 0f : volumeMusique, pas);
        sourceReve.volume = Mathf.MoveTowards(sourceReve.volume, dansLeReve ? volumeMusique : 0f, pas);
    }

    AudioSource CreerMusique(AudioClip clip)
    {
        AudioSource source = gameObject.AddComponent<AudioSource>();
        source.clip = clip;
        source.loop = true;
        source.volume = 0f;
        source.Play();
        return source;
    }
}