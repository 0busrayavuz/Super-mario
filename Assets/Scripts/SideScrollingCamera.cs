using UnityEngine;

[RequireComponent(typeof(Camera))]
public class SideScrollingCamera : MonoBehaviour
{
    public Transform trackedObject;
    public float height = 6.5f;
    public float undergroundHeight = -9.5f;
    public float undergroundThreshold = 0f;

    // Kameranın haritanın dışına (en sola) çıkmasını engellemek için bir sınır belirliyoruz
    private float minX; 

    private void Awake()
    {
        // Oyun ilk başladığında kameranın olduğu yeri "en sol sınır" olarak hafızaya alıyoruz
        minX = transform.position.x;
    }

    private void LateUpdate()
    {
        // Eğer takip edilecek obje (Mario) yoksa hata vermemesi için güvenli çıkış
        if (trackedObject == null) return;

        Vector3 cameraPosition = transform.position;
        
        // ARTIL KAMERA ÖZGÜR!
        // Kendi eski pozisyonuyla değil, haritanın başlangıç sınırı (minX) ile kıyaslıyoruz.
        // Bu sayede Mario sağa sola istediği gibi koşarken kamera onu takip edecek.
        cameraPosition.x = Mathf.Max(minX, trackedObject.position.x);
        
        transform.position = cameraPosition;
    }

    public void SetUnderground(bool underground)
    {
        Vector3 cameraPosition = transform.position;
        cameraPosition.y = underground ? undergroundHeight : height;
        transform.position = cameraPosition;
    }
}