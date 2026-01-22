using UnityEngine;

namespace OmniumLessons
{
    // Наследование — это передача свойств и поведения от родителя к потомку
    // Мы говорим следующее: "Класс PlayerCharacter умеет и знает то же самое (или почти всё), что и класс Character"
    public class PlayerCharacter : Character
    {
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

            // Вызов кода из оригинального метода Start() из класса Character через ключевое слово base.
            base.Start();
            
            // для игрока мы создаем PlayerLiveComponent, с особым поведением для игрока
            LiveComponent = new PlayerLiveComponent();
        }
        
        // abstract метод или метод, объявленный в интерфейсе, всегда нужно переписывать
        // В обоих случаях использование base невозможно - реализации в родительском классе не существует.
        public override void Update()
        {
            // Мы не можем двигать персонажа, если мертвы
            if (!LiveComponent.IsAlive)
                return;
            
            float moveHorizontal = Input.GetAxis("Horizontal");
            float moveVertical = Input.GetAxis("Vertical");
            
            Vector3 movementVector = new Vector3(moveHorizontal, 0.0f, moveVertical).normalized;

            // Вызываем наши методы ходьбы и поворота персонажа
            MovableComponent.Move(movementVector);
            MovableComponent.Rotation(movementVector);
        }
    }
}