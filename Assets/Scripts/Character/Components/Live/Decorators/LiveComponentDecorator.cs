using System;

namespace OmniumLessons
{
    // Ѕазовый декоратор Ч обЄртка над ILiveComponent
    public abstract class LiveComponentDecorator : ILiveComponent
    {
        protected ILiveComponent _wrapped;

        public event Action<Character> OnCharacterDeath
        {
            add => _wrapped.OnCharacterDeath += value;
            remove => _wrapped.OnCharacterDeath -= value;
        }

        public event Action<Character> OnCharacterHealthChange
        {
            add => _wrapped.OnCharacterHealthChange += value;
            remove => _wrapped.OnCharacterHealthChange -= value;
        }

        public bool IsAlive => _wrapped.IsAlive;

        public virtual int MaxHealth => _wrapped.MaxHealth;
        public float Health => _wrapped.Health;

        public LiveComponentDecorator(ILiveComponent wrapped)
        {
            _wrapped = wrapped;
        }

        public virtual void GetDamage(int damage)
        {
            _wrapped.GetDamage(damage);
        }

        public virtual void Initialize(Character character)
        {
            _wrapped.Initialize(character);
        }
    }
}