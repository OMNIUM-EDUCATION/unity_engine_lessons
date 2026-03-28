using UnityEngine;
using UnityEngine.UI;

namespace OmniumLessons
{
    public class ExperienceBar : MonoBehaviour
    {
        [SerializeField] private Slider slider;
        private PlayerLevelSystem playerLevelSystem;

        private void Start()
        {
            // Находим игрока динамически
            var player = FindObjectOfType<PlayerCharacter>();
            if (player != null)
            {
                playerLevelSystem = player.LevelSystem;
            }
            else
            {
                Debug.LogError("Игрок не найден на сцене!");
                return;
            }

            // Подписка на событие изменения опыта
            playerLevelSystem.OnExperienceChanged += UpdateBar;

            // Инициализация сразу
            UpdateBar(playerLevelSystem.CurrentExperience, playerLevelSystem.ExperienceToNextLevel);
        }

        private void UpdateBar(int currentExp, int maxExp)
        {
            if (slider == null) return;

            slider.maxValue = maxExp;  // максимум текущего уровня
            slider.value = currentExp;  // текущий опыт
        }
    }
}