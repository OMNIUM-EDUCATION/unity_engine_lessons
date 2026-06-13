using System;
using System.Collections;
using System.Collections.Generic;
using OmniumLessons;
using UnityEngine;

namespace OmniumLessons
{
    public class EnemyLiveComponent : ILiveComponent
    {
        public event Action<Character> OnCharacterDeath;
        public event Action<Character> OnCharacterHealthChange;

        private Character _characterOwner;
        private float _health;

        public bool IsAlive => Health > 0;
        public int MaxHealth => 10;

        public float Health
        {
            get => _health;
            private set
            {
                _health = value;
                if (_health > MaxHealth)
                    _health = MaxHealth;
                if (_health <= 0)
                {
                    _health = 0;
                    // Вызываем событие смерти
                    OnCharacterDeath?.Invoke(_characterOwner);

                    // Автоматическая выдача опыта игроку
                    var player = GameManager.Instance.CharacterFactory.Player as PlayerCharacter;
                    if (player != null)
                    {
                        player.LevelSystem.AddExperience(_characterOwner.CharacterData.ScoreCost);
                    }
                }
            }
        }

        public void Initialize(Character character)
        {
            _characterOwner = character;
            _health = MaxHealth;
        }

        public void GetDamage(int damage)
        {
            // Враги получают тысячекратный урон
            Health -= damage * 1000;
            OnCharacterHealthChange?.Invoke(_characterOwner);
        }
    }
}