using UnityEngine;

namespace OmniumLessons
{
    public class EnemyCharacter : Character
    {
        [SerializeField] private Character _targetCharacter;
        [SerializeField] private AiState _aiState;

        // Говорим, что мы хотим изменить базовый класс Start()
        public override void Start()
        {
            // на всякий случай проверяем, есть ли в _characterData ссылка на нужные нам данные
            if (_characterData == null)
            {
                // Благодаря компонентной структуре движка, мы можем получать данные в виде других компонентов с самого объекта,
                // с родительских или дочерних объектов.
                // Это не является хорошей практикой на постоянной основе. Настоятельно рекомендую НЕ ИСПОЛЬЗОВАТЬ
                // такой подход в местах, где данные часто обновляются. Например, в методе Update()
                _characterData = GetComponent<CharacterData>();
            }

            if (_targetCharacter == null)
            {
                // Можно проводить поиск каких-либо объектов на сцене по типу, тегу или еще каким-либо данным.
                // Еще более тяжелая операция для выполнения. При правильном подходе, всегда можно обойтись без нее.
                _targetCharacter = GameObject.FindObjectOfType<PlayerCharacter>();
            }
            
            // Вызов кода из оригинального метода Start() из класса Character через ключевое слово base.
            base.Start();
            
            // для врагов мы создаем EnemyLiveComponent, с особым поведением для противника
            LiveComponent = new EnemyLiveComponent();
            
            AttackComponent = new CharacterAttackComponent();
            AttackComponent.Initialize(_characterData);
        }
        
        public override void Update()
        {
            // Выполняем код в зависимости от состояния нашего простого ИИ
            // Наравне с if, один из способов проверки данных на определенные значения
            switch (_aiState)
            {
                // если _aiState равно (==) AiState.None, то мы ничего не делаем
                case AiState.None:
                    return;
                // если _aiState == AiState.MoveToTarget, то мы движемся к цели (к игроку)
                case AiState.MoveToTarget:
                    Move();
                    return;
                // если _aiState == AiState.Attack, то мы бьем цель (к игроку)
                case AiState.Attack:
                    Attack();
                    return;
            }
        }

        private void Move()
        {
            Vector3 direction = _targetCharacter.transform.position - _characterData.CharacterTransform.transform.position;
            direction.Normalize();
            
            MovableComponent.Move(direction);
            MovableComponent.Rotation(direction);
            
            // меняем состояние на атаку, если приблизились
            if (Vector3.Distance(_targetCharacter.transform.position,
                    _characterData.CharacterController.transform.position) <= 3)
            {
                _aiState = AiState.Attack;
                return;
            }
        }

        private void Attack()
        {
            AttackComponent.MakeDamage(_targetCharacter);
            
            // меняем состояние на движение, если игрок отошел
            if (Vector3.Distance(_targetCharacter.transform.position,
                    _characterData.CharacterController.transform.position) > 3)
            {
                _aiState = AiState.MoveToTarget;
                return;
            }
        }
    }
}