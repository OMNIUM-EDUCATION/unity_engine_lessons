using UnityEngine;

namespace OmniumLessons
{
    [RequireComponent(typeof(PlayerLevelSystem))] 
    public class PlayerCharacter : Character
    {
        public PlayerLevelSystem LevelSystem { get; private set; } 

        public override Character CharacterTarget
        {
            get
            {
                Character target = null;
                float nearest = float.MaxValue;
                var activePool = GameManager.Instance.CharacterFactory.ActiveCharacters;

                foreach (var activeCharacter in activePool)
                {
                    if (activeCharacter.CharacterType == CharacterType.DefaultPlayer)
                        continue;

                    if (!activeCharacter.LiveComponent.IsAlive)
                        continue;

                    float distance = Vector3.Distance(activeCharacter.transform.position, transform.position);
                    if (distance < nearest)
                    {
                        nearest = distance;
                        target = activeCharacter;
                    }
                }

                return target;
            }
        }

        public override void Initialize()
        {
            if (_characterData == null)
                _characterData = GetComponent<CharacterData>();

            base.Initialize();

            LiveComponent = new PlayerLiveComponent();
            LiveComponent.Initialize(this);

            AttackComponent = new CharacterAttackComponent();
            AttackComponent.Initialize(this);
            _updateComponents.Add(AttackComponent);

            LevelSystem = GetComponent<PlayerLevelSystem>();
            if (LevelSystem == null)
            {
                LevelSystem = gameObject.AddComponent<PlayerLevelSystem>();
            }

            LevelSystem.ResetProgress(); 

            LevelSystem.OnLevelUp += level =>
            {
                Debug.Log($"Player leveled up! New level: {level}");
            };

            LevelSystem.OnExperienceChanged += (currentExp, maxExp) =>
            {
                Debug.Log($"Experience: {currentExp}/{maxExp}");
            };
        }

        public override void Update()
        {
            if (!LiveComponent.IsAlive || !GameManager.Instance.IsGameActive)
                return;

            float moveHorizontal = Input.GetAxis("Horizontal");
            float moveVertical = Input.GetAxis("Vertical");

            Vector3 movementVector = new Vector3(moveHorizontal, 0.0f, moveVertical).normalized;

            MovementComponent.Move(movementVector);
            MovementComponent.Rotation(movementVector);

            if (CharacterTarget == null)
            {
                MovementComponent.Rotation(movementVector);
            }
            else
            {
                Vector3 directionToTarget = CharacterTarget.transform.position - transform.position;
                directionToTarget.Normalize();
                MovementComponent.Rotation(directionToTarget);

                if (Input.GetButtonDown("Jump"))
                    AttackComponent.MakeAttack();
            }

            base.Update();
        }
    }
}