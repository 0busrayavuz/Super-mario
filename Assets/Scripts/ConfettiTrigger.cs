using UnityEngine;

public class ConfettiTrigger : MonoBehaviour
{
    public ParticleSystem confetti; // Unity'de bu kutuya konfeti objesini sürükle

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Eğer giren şey "Player" etiketine sahipse
        if (other.CompareTag("Player"))
        {
            // Konfetiyi patlat!
            if (confetti != null) {
                confetti.Play();
            }
        }
    }
}