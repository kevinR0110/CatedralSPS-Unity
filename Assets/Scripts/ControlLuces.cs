using UnityEngine;

// L: enciende o apaga las luces interiores.  K: activa o desactiva las sombras del sol.
public class ControlLuces : MonoBehaviour
{
    public GameObject[] gruposLucesInteriores;   // LucesNave, LucesLaterales y LucesAltar
    public Light sol;

    private bool lucesEncendidas = true;
    private bool sombrasActivas = true;

    void Update()
    {
        if (Time.timeScale == 0f) return;        // no responde durante la pausa

        if (Input.GetKeyDown(KeyCode.L))
        {
            lucesEncendidas = !lucesEncendidas;
            foreach (GameObject grupo in gruposLucesInteriores)
                grupo.SetActive(lucesEncendidas);
        }

        if (Input.GetKeyDown(KeyCode.K) && sol != null)
        {
            sombrasActivas = !sombrasActivas;
            sol.shadows = sombrasActivas ? LightShadows.Soft : LightShadows.None;
        }
    }
}