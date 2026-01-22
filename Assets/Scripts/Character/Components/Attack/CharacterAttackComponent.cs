using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace OmniumLessons
{
    public class CharacterAttackComponent : IAttackComponent
    {
        // Ключевое слово readonly говорит само за себя - запрет на дальнейшие изменения, только чтение.
        // В такую переменную невозможно что-либо записать, но всегда можно получить информацию.
        private readonly int _lockDamageTimeMax = 1;
        private float _lockDamageTime = 0;

        private CharacterData _characterData;
        
        public int Damage => 5;


        public void Initialize(CharacterData characterData)
        {
            _characterData = characterData;
        }
        
        public void MakeDamage(Character damageTarget) {
            // Чтобы не наносить урон каждый кадр, мы ограничим возможность нанесения урона до одной атаки в секунду
            // На самом деле, это не совсем корректная реализация. Фактически, нам надо считать _lockDamageTime каждый кадр,
            // а мы это делаем только в тот момент, когда пытаемся ударить. Но для примера нам пока подойдет такой вариант.
            if (_lockDamageTime > 0)
            {
                _lockDamageTime -= Time.deltaTime;
                return;
            }
            
            // Мы не можем бить уже мертвую цель или цель, у которой нет фактического здоровья
            if (damageTarget == null || damageTarget.LiveComponent == null)
                return;

            // Мы не можем бить уже мертвую цель
            // Восклицательный знак (!) выполняет функцию логического НЕ.
            // В даннои примере получается как "цель НЕ живая"
            // Альтернативное написание было на уроке: if (damageTarget.LiveComponent.IsAlive == false) return;
            if (!damageTarget.LiveComponent.IsAlive)
                return;
            
            // Для типа данных Vector3 существуют различные математические реализации.
            // В данном случае, мы просим вернуть нам дистанцию между двумя точками в пространстве и сравнить с числом 3.
            if (Vector3.Distance(damageTarget.transform.position,
                    _characterData.CharacterController.transform.position) > 3)
            {
                // Мы не можем атаковать, если цель слишком далеко.
                return;
            }
            
            // наносим урон по цели
            damageTarget.LiveComponent.GetDamage(Damage);

            // сбрасываем наш счетчик времени
            _lockDamageTime = _lockDamageTimeMax;
        }
    }
}