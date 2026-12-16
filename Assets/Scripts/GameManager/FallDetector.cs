using UnityEngine;
using System.Collections;

public class FallDetector : MonoBehaviour
{
    public PauseManager pauseManager;
    public FadeController fadeController;

    private bool restarting;

    // Detectar si el jugador cae del escenario
    void OnTriggerEnter(Collider other)
    {
        if (restarting)
            return;

        if (other.GetComponentInParent<PlayerMovement>() != null)
        {
            restarting = true;

            AudioManager.Instance?.PlaySFX(
                AudioManager.Instance.gameOverSound
            );

            StartCoroutine(RestartWithFade());
        }
    }

    IEnumerator RestartWithFade()
    {
        // Oscurecer pantalla
        yield return fadeController.FadeTo(1f, 0.4f);

        // Reiniciar jugador
        pauseManager.RestartLevel();

        // Pequeña pausa con pantalla negra
        yield return new WaitForSecondsRealtime(0.25f);

        // Recuperar imagen
        yield return fadeController.FadeTo(0f, 0.4f);

        restarting = false;
    }
}