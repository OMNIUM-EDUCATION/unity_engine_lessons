using UnityEngine;

namespace OmniumLessons
{
	public class CharacterMovementComponent : IMovementComponent
	{
		private Character character;
		private float _speed;

		public float Speed
		{
			get => _speed;
			set
			{
				if (value < 0)
					value = 0;
				_speed = value;
			}
		}

		public Vector3 Position { get; private set; }

		public void Initialize(Character character)
		{
			this.character = character;
			_speed = character.CharacterData.DefaultSpeed;
		}

		// Прописывать используемый namespace можно и напрямую.
		// Данный Vector3 принадлежит пространству имен UnityEngine
		public void Move(UnityEngine.Vector3 direction)
		{
			// Если нет направления движения, мы прерываем выполнение метода Move()
			// Для этого мы используем слово return.
			if (direction == Vector3.zero)
			{
				// сбрасываем переменную анимации передвижения в 0, чтобы переключиться на Idle анимацию
				character.AnimationComponent.SetValue("Movement", 0);
				return;
			}
			
			// Это вычисление угла (в градусах) направления движения объекта на плоскости.
			// Mathf.Atan2 — находит угол в радианах по координатам X и Z
			// Mathf.Rad2Deg — переводит полученный угол из радианов в градусы
			float targetAngle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;
			
			// получаем направление движения по оси Y
			Vector3 move = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;
			
			// Обращаемся к CharacterController из переменной _characterData, чтобы передать смещение
			character.CharacterData.CharacterController.Move(move * Speed * Time.deltaTime);
			
			// контролируем анимацию в зависимости от наклона стика/ силы нажатия кнопок
			character.AnimationComponent.SetValue("Movement", direction.magnitude);
			
			Position = character.transform.position;
		}

		public void Rotation(Vector3 direction)
		{
			if (direction == Vector3.zero)
				return;

			// Можно создавать локальные для метода переменные.
			// Они существуют вплоть до окончания выполнения метода.
			float smooth = 0.1f;
			float targetAngle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;
			float angle = Mathf.SmoothDampAngle(
				character.CharacterData.CharacterTransform.eulerAngles.y,
				targetAngle,
				ref smooth,
				smooth);
			
			// передаем направление в компонент Transform
			character.CharacterData.CharacterTransform.rotation = Quaternion.Euler(0, angle, 0);
		}
	}
}