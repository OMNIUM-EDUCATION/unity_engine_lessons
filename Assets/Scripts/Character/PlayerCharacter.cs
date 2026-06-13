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

                    float distance = Vector3.Distance(
                        activeCharacter.transform.position,
                        transform.position
                    );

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

            ILiveComponent baseLive = new PlayerLiveComponent();
            baseLive.Initialize(this);

            LiveComponent = baseLive;

            Debug.Log($"BASE MaxHealth: {LiveComponent.MaxHealth}");

            AttackComponent = new CharacterAttackComponent();
            AttackComponent.Initialize(this);
            _updateComponents.Add(AttackComponent);


            LevelSystem = GetComponent<PlayerLevelSystem>();
            if (LevelSystem == null)
                LevelSystem = gameObject.AddComponent<PlayerLevelSystem>();

            LevelSystem.ResetProgress();

            LevelSystem.OnLevelUp += level =>
            {
                Debug.Log($"Player leveled up! New level: {level}");

                var live = (PlayerLiveComponent)LiveComponent;
                live.AddMaxHealthBonus(10);

                Debug.Log($"After Level Up — New MaxHealth: {live.MaxHealth}");
            };

            LevelSystem.OnExperienceChanged += (cur, max) =>
            {
                Debug.Log($"Experience: {cur}/{max}");
            };
        }

        public override void Update()
        {
            if (!LiveComponent.IsAlive || !GameManager.Instance.IsGameActive)
                return;

            float h = Input.GetAxis("Horizontal");
            float v = Input.GetAxis("Vertical");

            Vector3 move = new Vector3(h, 0, v).normalized;

            MovementComponent.Move(move);

            if (CharacterTarget == null)
            {
                MovementComponent.Rotation(move);
            }
            else
            {
                Vector3 dir = CharacterTarget.transform.position - transform.position;
                dir.Normalize();

                MovementComponent.Rotation(dir);

                if (Input.GetButtonDown("Jump"))
                    AttackComponent.MakeAttack();
            }

            base.Update();
        }
    }
}