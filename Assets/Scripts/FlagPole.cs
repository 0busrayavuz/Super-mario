using System.Collections;
using UnityEngine;

public class FlagPole : MonoBehaviour
{
    public Transform flag;
    public Transform poleBottom;
    public Transform castle;
    public float speed = 6f;
    // nextWorld ve nextStage değişkenlerini sildik çünkü artık Restart butonumuz var!

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && other.TryGetComponent(out Player player))
        {
            StartCoroutine(MoveTo(flag, poleBottom.position));
            StartCoroutine(LevelCompleteSequence(player));
        }
    }

    private IEnumerator LevelCompleteSequence(Player player)
    {
        player.movement.enabled = false;

        // 1. Mario direkten aşağı kayıyor
        yield return MoveTo(player.transform, poleBottom.position);
        
        // 2. Direkten inip sağa yürüyor
        yield return MoveTo(player.transform, player.transform.position + Vector3.right);
        
        // 3. Kaleye doğru yöneliyor
        yield return MoveTo(player.transform, player.transform.position + Vector3.right + Vector3.down);
        
        // 4. Kaleye giriyor
        yield return MoveTo(player.transform, castle.position);

        // 5. Mario kalede kayboluyor
        player.gameObject.SetActive(false);

        // ÇÖZÜM BURASI: Gizli başa sarma komutunu sildik, yerine bizim jilet gibi zafer metodunu çağırdık!
        GameManager.Instance.LevelComplete();
    }

    private IEnumerator MoveTo(Transform subject, Vector3 position)
    {
        while (Vector3.Distance(subject.position, position) > 0.125f)
        {
            subject.position = Vector3.MoveTowards(subject.position, position, speed * Time.deltaTime);
            yield return null;
        }

        subject.position = position;
    }
}