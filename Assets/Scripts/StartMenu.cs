using UnityEngine;

public class StartMenu : MonoBehaviour
{
    public GameObject startPanel; // Gizleyip açacağımız menü paneli

    private void Start()
    {
        // Oyun başladığında zamanı durdur (Mario hareket edemez, Goomba'lar durur)
        Time.timeScale = 0f; 
        startPanel.SetActive(true); // Menüyü görünür yap
    }

    // Butona basıldığında çalışacak fonksiyon
    public void StartGame()
    {
        Time.timeScale = 1f; // Zamanı tekrar normal hızına (1) getir
        startPanel.SetActive(false); // Menüyü kapat
    }
}