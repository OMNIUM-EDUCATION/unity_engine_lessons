using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace OmniumLessons
{
    public class GameplayWindow : Window
    {
        // TMP_Text - современный компонент текста, использующий для рендера заранее запеченные словари шрифтов.
        [SerializeField] private TMP_Text healthText;
        [SerializeField] private Slider healthSlider;

        // Слайдер - это удобный способ визуально показывать значение числа между двумя величинами.
        // Часто используется для шкал прогрессии, здоровья или, например, уровня громкости от 0 до 100.
        [Space] [SerializeField] private Slider experienceSlider;

        [Space] [SerializeField] private TMP_Text timerText;
        [SerializeField] private TMP_Text scoreText;

        private Character _currentPlayer;


        protected override void OpenStart()
        {
            base.OpenStart();
            
            if (_currentPlayer != null && _currentPlayer.LiveComponent != null)
            {
                _currentPlayer.LiveComponent.OnCharacterHealthChange -= UpdateHealthVisual;
            }
            
            var player = GameManager.Instance.CharacterFactory.Player;

            if (player != null && player.LiveComponent != null)
            {
                _currentPlayer = player;
                UpdateHealthVisual(player);
                player.LiveComponent.OnCharacterHealthChange += UpdateHealthVisual;
            }

            ScoreChangeHandler(GameManager.Instance.ScoreManager.GameScore);
            GameManager.Instance.ScoreManager.OnScoreChanged += ScoreChangeHandler;

            UpdateTimer();
        }

        protected override void CloseStart()
        {
            base.CloseStart();

            GameManager.Instance.ScoreManager.OnScoreChanged -= ScoreChangeHandler;

            if (_currentPlayer != null && _currentPlayer.LiveComponent != null)
            {
                _currentPlayer.LiveComponent.OnCharacterHealthChange -= UpdateHealthVisual;
                _currentPlayer = null;
            }
        }

        private void UpdateHealthVisual(Character character)
        {
            int health = (int)character.LiveComponent.Health;
            int healthMax = character.LiveComponent.MaxHealth;

            healthText.text = health + "/" + healthMax;
            healthSlider.maxValue = healthMax;
            healthSlider.value = health;
        }

        private void ScoreChangeHandler(int score)
        {
            scoreText.text = score.ToString();
        }

        private void UpdateTimer()
        {
            var min = (int)(GameManager.Instance.GameTime / 60);
            var sec = (int)(GameManager.Instance.GameTime % 60);
            timerText.text = GetTime(min) + ":" + GetTime(sec);


            string GetTime(int value)
            {
                return (value < 10) ? "0" + value : value.ToString();
            }
        }

        private void UpdateExperience(int value, int maxValue)
        {
            experienceSlider.maxValue = maxValue;
            experienceSlider.value = value;
        }

        private void Update()
        {
            UpdateTimer();
        }
    }
}