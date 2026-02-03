using UnityEngine;
using UnityEngine.InputSystem;

namespace WolfAndEggs.Player
{
    // контроллер волка - 4 позиции, управление WASD/стрелки
    public class WolfController : MonoBehaviour
    {
        [Header("Positions")]
        [SerializeField] private Transform _positionLeftUp;
        [SerializeField] private Transform _positionLeftDown;
        [SerializeField] private Transform _positionRightUp;
        [SerializeField] private Transform _positionRightDown;

        [Header("Catch Zones")]
        [SerializeField] private Collider2D _catchZoneLeftUp;
        [SerializeField] private Collider2D _catchZoneLeftDown;
        [SerializeField] private Collider2D _catchZoneRightUp;
        [SerializeField] private Collider2D _catchZoneRightDown;

        [Header("Visual")]
        [SerializeField] private SpriteRenderer _wolfSprite;
        [SerializeField] private Sprite[] _positionSprites = new Sprite[4];

        [Header("Perspective")]
        [SerializeField] private float _upperScale = 0.7f;
        [SerializeField] private float _lowerScale = 1f;

        private WolfPosition _currentPosition = WolfPosition.LeftDown;
        private Vector2 _inputDirection;

        // кэшированные позиции (важно, т.к. Position_* объекты - дети Wolf)
        private Vector3 _cachedPosLeftUp;
        private Vector3 _cachedPosLeftDown;
        private Vector3 _cachedPosRightUp;
        private Vector3 _cachedPosRightDown;

        public WolfPosition CurrentPosition => _currentPosition;

        private void Awake()
        {
            // кэшируем мировые позиции до перемещений
            if (_positionLeftUp != null) _cachedPosLeftUp = _positionLeftUp.position;
            if (_positionLeftDown != null) _cachedPosLeftDown = _positionLeftDown.position;
            if (_positionRightUp != null) _cachedPosRightUp = _positionRightUp.position;
            if (_positionRightDown != null) _cachedPosRightDown = _positionRightDown.position;
        }

        private void Start()
        {
            SetPosition(WolfPosition.LeftDown);
        }

        private void Update()
        {
            ReadInput();
            WolfPosition targetPosition = DeterminePosition();

            if (targetPosition != _currentPosition)
                SetPosition(targetPosition);
        }

        private void ReadInput()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null) return;

            float horizontal = 0f;
            float vertical = 0f;

            if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed)
                horizontal = -1f;
            else if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed)
                horizontal = 1f;

            if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed)
                vertical = -1f;
            else if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed)
                vertical = 1f;

            _inputDirection = new Vector2(horizontal, vertical);
        }

        private WolfPosition DeterminePosition()
        {
            bool isLeft = _inputDirection.x < 0f;
            bool isRight = _inputDirection.x > 0f;
            bool isUp = _inputDirection.y > 0f;
            bool isDown = _inputDirection.y < 0f;

            // комбинации клавиш
            if (isLeft && isUp) return WolfPosition.LeftUp;
            if (isLeft && isDown) return WolfPosition.LeftDown;
            if (isRight && isUp) return WolfPosition.RightUp;
            if (isRight && isDown) return WolfPosition.RightDown;

            // только вертикаль - меняем высоту
            if (isUp)
                return IsOnLeftSide(_currentPosition) ? WolfPosition.LeftUp : WolfPosition.RightUp;
            if (isDown)
                return IsOnLeftSide(_currentPosition) ? WolfPosition.LeftDown : WolfPosition.RightDown;

            // только горизонталь - меняем сторону
            if (isLeft)
                return IsOnTopRow(_currentPosition) ? WolfPosition.LeftUp : WolfPosition.LeftDown;
            if (isRight)
                return IsOnTopRow(_currentPosition) ? WolfPosition.RightUp : WolfPosition.RightDown;

            return _currentPosition;
        }

        private void SetPosition(WolfPosition position)
        {
            _currentPosition = position;

            // используем кэшированные координаты
            Vector3 targetPos = position switch
            {
                WolfPosition.LeftUp => _cachedPosLeftUp,
                WolfPosition.LeftDown => _cachedPosLeftDown,
                WolfPosition.RightUp => _cachedPosRightUp,
                WolfPosition.RightDown => _cachedPosRightDown,
                _ => transform.position
            };
            transform.position = targetPos;

            // scale для перспективы
            bool isUpper = position == WolfPosition.LeftUp || position == WolfPosition.RightUp;
            float scale = isUpper ? _upperScale : _lowerScale;
            transform.localScale = new Vector3(scale, scale, 1f);

            // спрайт
            if (_wolfSprite != null && _positionSprites != null)
            {
                int index = (int)position;
                if (index >= 0 && index < _positionSprites.Length && _positionSprites[index] != null)
                    _wolfSprite.sprite = _positionSprites[index];
            }

            // зоны ловли - активна только текущая
            if (_catchZoneLeftUp != null) _catchZoneLeftUp.enabled = (position == WolfPosition.LeftUp);
            if (_catchZoneLeftDown != null) _catchZoneLeftDown.enabled = (position == WolfPosition.LeftDown);
            if (_catchZoneRightUp != null) _catchZoneRightUp.enabled = (position == WolfPosition.RightUp);
            if (_catchZoneRightDown != null) _catchZoneRightDown.enabled = (position == WolfPosition.RightDown);
        }

        private static bool IsOnLeftSide(WolfPosition pos) =>
            pos == WolfPosition.LeftUp || pos == WolfPosition.LeftDown;

        private static bool IsOnTopRow(WolfPosition pos) =>
            pos == WolfPosition.LeftUp || pos == WolfPosition.RightUp;
    }
}
