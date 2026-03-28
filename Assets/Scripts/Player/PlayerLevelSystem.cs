using UnityEngine;
using System;

namespace OmniumLessons
{
    public class PlayerLevelSystem : MonoBehaviour
    {
        [SerializeField] private LevelDataSO levelData;

        public int CurrentLevel { get; private set; } = 1;
        public int CurrentExperience { get; private set; } = 0;
        public int ExperienceToNextLevel => levelData.ExperienceForLevel(CurrentLevel);
        public event Action<int, int> OnExperienceChanged; // текущий опыт и максимум для текущего уровня
        public event Action<int> OnLevelUp; // новый уровень

        public void AddExperience(int amount)
        {
            if (CurrentLevel >= levelData.maxLevel)
                return; // если достигнут максимум, опыт не добавляем

            CurrentExperience += amount;

            while (CurrentLevel < levelData.maxLevel && CurrentExperience >= levelData.GetExperienceForLevel(CurrentLevel))
            {
                CurrentExperience -= levelData.GetExperienceForLevel(CurrentLevel);
                CurrentLevel++;
                OnLevelUp?.Invoke(CurrentLevel);
            }

            // Если достигли максимального уровня, сбрасываем опыт
            if (CurrentLevel >= levelData.maxLevel)
            {
                CurrentExperience = 0;
            }

            OnExperienceChanged?.Invoke(CurrentExperience, levelData.GetExperienceForLevel(CurrentLevel));
        }

        public void ResetProgress()
        {
            CurrentLevel = 1;
            CurrentExperience = 0;
            OnExperienceChanged?.Invoke(CurrentExperience, levelData.GetExperienceForLevel(CurrentLevel));
        }
    }
}