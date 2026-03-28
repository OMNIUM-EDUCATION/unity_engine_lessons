using System;
using UnityEngine;

[CreateAssetMenu(fileName = "LevelDataSO", menuName = "Game/LevelDataSO")]
public class LevelDataSO : ScriptableObject
{
    public int maxLevel = 10; // Максимальный уровень
    public int[] experienceToNextLevel; // Опыт для каждого уровня

    // Получить опыт, необходимый для конкретного уровня
    public int GetExperienceForLevel(int level)
    {
        if (level <= 0 || level > experienceToNextLevel.Length)
            return int.MaxValue; // На случай, если уровень превышает массив
        return experienceToNextLevel[level - 1];
    }

    internal int ExperienceForLevel(int currentLevel)
    {
        throw new NotImplementedException();
    }
}