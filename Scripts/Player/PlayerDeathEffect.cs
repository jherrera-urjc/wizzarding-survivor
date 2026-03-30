using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerDeathEffect : MonoBehaviour
{
    public GameObject deathParticlesPrefab;
    public float delayBeforeGameOver = 2f;

    private bool isDead = false;

    public void Die()
    {
        if (isDead) return;
        isDead = true;

        // Desactivar control y f�sicas del jugador
        var controller = GetComponent<PlayerMovement>();
        if (controller != null) controller.enabled = false;

        var rb = GetComponent<Rigidbody2D>();
        if (rb != null) rb.linearVelocity = Vector2.zero;

        // Ocultar sprite
        var sr = GetComponent<SpriteRenderer>();
        if (sr != null) sr.enabled = false;

        // Instanciar part�culas en la posici�n actual
        if (deathParticlesPrefab != null)
        {
            Instantiate(deathParticlesPrefab, transform.position, Quaternion.identity);
        }

        // Iniciar secuencia de transici�n
        StartCoroutine(DeathSequence());
    }

    private System.Collections.IEnumerator DeathSequence()
    {
        yield return new WaitForSeconds(delayBeforeGameOver);
        SceneManager.LoadScene("GameOverScene");
    }
}
