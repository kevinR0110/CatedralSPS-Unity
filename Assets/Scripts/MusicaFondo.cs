using UnityEngine;

// Musica de fondo en bucle. Usa el AudioSource que ya esta en este objeto.
public class MusicaFondo : MonoBehaviour
{
    public AudioClip musica;
    [Range(0f, 1f)] public float volumen = 0.25f;

    void Start()
    {
        AudioSource fuente = GetComponent<AudioSource>();
        if (fuente == null) fuente = gameObject.AddComponent<AudioSource>();

        fuente.clip = musica;
        fuente.loop = true;
        fuente.spatialBlend = 0f;      // 2D: suena igual en todas partes
        fuente.volume = volumen;
        fuente.Play();
    }
}