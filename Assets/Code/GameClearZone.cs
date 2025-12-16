using UnityEngine;

public class GameClearZone : MonoBehaviour
{
    public GameUI gameUI;

    private void OnTriggerEnter(Collider other)
    {
        // 플레이어 몸이 닿으면?
        if (other.CompareTag("Player"))
        {
            // GameUI야, 클리어 화면 띄우고 시간 멈춰라!
            gameUI.OnGameClear();
        }
    }
}