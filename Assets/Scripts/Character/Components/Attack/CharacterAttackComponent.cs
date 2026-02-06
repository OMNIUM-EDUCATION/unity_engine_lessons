using OmniumLessons.EffectsSystem;
using UnityEngine;

namespace OmniumLessons
{
    public class CharacterAttackComponent : IAttackComponent, IUpdatableComponent
    {
        // Ключевое слово readonly говорит само за себя - запрет на дальнейшие изменения, только чтение.
        // В такую переменную невозможно что-либо записать, но всегда можно получить информацию.
        private float _lockDamageTime = 0;
        
        private WeaponData _currentWeaponData;
        private Character _character;
        private CharacterData _characterData;
        
        public int Damage => _currentWeaponData.WeaponDamage;
        public float AttackRange => _currentWeaponData.AttackRange;
        

        public void Initialize(Character character)
        {
            _character = character;
            _characterData = character.CharacterData;
            _currentWeaponData = character.CharacterData.StarterWeaponData;
            _lockDamageTime = 0f;
        }
        
        public void MakeAttack() {
            if (_lockDamageTime > 0
                || _character.CharacterTarget == null)
                return;

            var characterTransform = _character.CharacterData.CharacterTransform;
            var targetTransform = _character.CharacterTarget.CharacterData.CharacterTransform;
            
            float distance = Vector3.Distance(characterTransform.position, targetTransform.position);
            
            if (distance > _currentWeaponData.AttackRange)
                return;
            
            // Мы не можем бить уже мертвую цель или цель, у которой нет фактического здоровья
            if (_character == null || _character.LiveComponent == null)
                return;

            // Мы не можем бить уже мертвую цель
            // Восклицательный знак (!) выполняет функцию логического НЕ.
            // В даннои примере получается как "цель НЕ живая"
            // Альтернативное написание было на уроке: if (damageTarget.LiveComponent.IsAlive == false) return;
            if (!_character.LiveComponent.IsAlive)
                return;
            
            _character.AnimationComponent.SetTrigger("AttackTrigger");
            _lockDamageTime = _currentWeaponData.TimeBetweenAttack;
        
            var projectile = GameManager.Instance.EffectsFactory.GetProjectile(_currentWeaponData.ProjectileTypeEffect);
            projectile.transform.position = characterTransform.position + characterTransform.forward + Vector3.up;
        
            projectile.transform.rotation = characterTransform.rotation;
            projectile.Initialize(_character, Damage, 1000, 
                (targetTransform.position - characterTransform.position).normalized);
        }

        public void OnUpdate()
        {
            // Чтобы не наносить урон каждый кадр, мы ограничим возможность нанесения урона до одной атаки в секунду
            // Как писал я об этом в коммите для урока №2, это лучше делать в апдейте
             if (_lockDamageTime > 0)
                _lockDamageTime -= Time.deltaTime;
        }
    }
}