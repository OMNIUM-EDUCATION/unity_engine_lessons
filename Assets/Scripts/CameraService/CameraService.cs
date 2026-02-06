using UnityEngine;

namespace OmniumLessons
{
    // Для камеры, что естественно, также должен быть свой набор систем для управления ее поведением
    // Мы обойдемся пока что единым простым сервисом, который будет плавно двигать камеру за нашим персонажем.
    public class CameraService : MonoBehaviour
    {
        [SerializeField] private Vector3 offset;
        [SerializeField] private float lerpSpeed;

        private Camera _camera;

        // Метод LateUpdate вам уже знаком. Почему именно LateUpdate? Камеру следует обновлять тогда,
        // когда все визуальные изменения на сцене уже произошли. Иначе будет неприятный рассинхрон отдельных объектов на сцене.
        // И, в конечном случае, игра будет выглядеть дергано.
        // Делаем как в реальной жизни: сначала расставляем друзей, просим их застыть перед камерой, и только затем делаем "снимок".
        private void LateUpdate()
        {
            var player = GameManager.Instance.CharacterFactory.Player;
            // нет игрока - некуда двигать камеру
            if (player == null)
                return;
            
            // В отличие от примера на видео, поступим чуть более умно, и закешируем камеру, чтобы к ней было дешевле обращаться.
            if (_camera ==null)
            {
                _camera = Camera.main;
                if (_camera == null)
                    return;
            }

            // для плавного движения камеры используем Lerp
            Camera.main.transform.position =
                Vector3.Lerp(Camera.main.transform.position,
                    player.transform.position + offset,
                    lerpSpeed * Time.deltaTime);
        }
    }
}