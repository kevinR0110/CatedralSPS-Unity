using UnityEngine;

public class ControlBrilloFondo : MonoBehaviour
{
    // Arrastra aquí el objeto padre "Afueras" o se detectarán solos los sprites hijos
    private SpriteRenderer[] spritesFondos;

    void Start()
    {
        // Busca automáticamente todos los SpriteRenderers dentro de los hijos de "Afueras"
        spritesFondos = GetComponentsInChildren<SpriteRenderer>();
    }

    // Llama a este método cuando llegue la noche
    public void PonerModoNoche()
    {
        foreach (SpriteRenderer sr in spritesFondos)
        {
            if (sr != null)
            {
                // Baja la intensidad a un gris oscuro para simular la noche
                sr.color = new Color(0.35f, 0.35f, 0.45f, 1f); 
            }
        }
    }

    // Llama a este método cuando sea de día
    public void PonerModoDia()
    {
        foreach (SpriteRenderer sr in spritesFondos)
        {
            if (sr != null)
            {
                // Restaura el brillo original de los sprites
                sr.color = Color.white; 
            }
        }
    }
}