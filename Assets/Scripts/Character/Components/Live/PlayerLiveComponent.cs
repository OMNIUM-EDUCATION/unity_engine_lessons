using System;
using UnityEngine;

namespace OmniumLessons
{
    public class PlayerLiveComponent : ILiveComponent
    {
        public event Action<Character> OnCharacterDeath;
        public event Action<Character> OnCharacterHealthChange;

        private Character _characterOwner;
        private float _health;

        private int _baseMaxHealth = 50;
        private int _bonusMaxHealth = 0;

        public bool IsAlive => Health > 0;

        public int MaxHealth => _baseMaxHealth + _bonusMaxHealth;

        public float Health
        {
            get => _health;
            private set
            {
                _health = Mathf.Clamp(value, 0, MaxHealth);

                if (_health <= 0)
                    SetDeath();
            }
        }

        public void Initialize(Character character)
        {
            _characterOwner = character;
            _health = MaxHealth;
            OnCharacterHealthChange?.Invoke(_characterOwner);
        }

        public void AddMaxHealthBonus(int bonus)
        {
            _bonusMaxHealth += bonus;

            _health = MaxHealth;

            OnCharacterHealthChange?.Invoke(_characterOwner);

            Debug.Log($"[PASSIVE] New MaxHealth: {MaxHealth}");
        }

        public void GetDamage(int damage)
        {
            Health -= damage;

            OnCharacterHealthChange?.Invoke(_characterOwner);

            Debug.Log($"I get damage by {damage}. My health is {Health}/{MaxHealth}");
        }

        private void SetDeath()
        {
            OnCharacterDeath?.Invoke(_characterOwner);
        }
    }
}