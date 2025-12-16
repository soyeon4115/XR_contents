    using UnityEngine;
    using UnityEngine.UI;
    using TMPro; // TextMeshPro를 쓰려면 필요
    using System.Collections;

    public class GameUI : MonoBehaviour
    {
        public GameObject startText;      // 시작 메시지
        public GameObject getItemText;    // 획득 메시지
        public GameObject gameOverPanel;  // 게임오버 검은 화면
        public GameObject gameClearPanel;  // 게임클리어 흰 화면

        void Start()
        {
            // 1. 시작하자마자 시작 메시지 띄우고 3초 뒤에 끄기
            if (startText != null)
            {
                startText.SetActive(true);
                Invoke("HideStartText", 3.0f); // 3초 뒤 실행
            }
        }

        // 시작 메시지 숨기는 함수
        void HideStartText()
        {
            startText.SetActive(false);
        }

        // 카드를 먹었을 때
        public void OnCardGet()
        {
            getItemText.SetActive(true);
            Invoke("HideGetItemText", 2.0f); // 2초 뒤 사라짐
        }

        void HideGetItemText()
        {
            getItemText.SetActive(false);
        }

        // 게임 오버 됐을 때
        public void OnGameOver()
        {
            gameOverPanel.SetActive(true);
            // 게임 시간을 멈춤
            Time.timeScale = 0; 
        }

        // 게임 클리어 했을 때
        public void OnGameClear()
        {
            gameClearPanel.SetActive(true);
            // 게임 시간을 멈춤
            Time.timeScale = 0;
        }
    }