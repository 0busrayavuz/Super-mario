using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class DeathBarrier : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // Mario'yu görünmez yapmak yerine kendi ölüm fonksiyonunu tetikliyoruz
            if (other.TryGetComponent(out Player player)) {
                player.Hit(); 
            }
        }
        else
        {
            // Düşen diğer her şeyi (Goomba, kabuk vb.) yok et
            Destroy(other.gameObject);
        }
    }
}