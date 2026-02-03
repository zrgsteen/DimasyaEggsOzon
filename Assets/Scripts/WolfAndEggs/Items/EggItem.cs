using UnityEngine;
using UnityEngine.Events;

namespace WolfAndEggs.Items
{
    // яйцо с физикой - отслеживает ловлю и падение
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(Collider2D))]
    public class EggItem : MonoBehaviour
    {
        [Header("Tags")]
        [SerializeField] private string _catchZoneTag = "CatchZone";
        [SerializeField] private string _failZoneTag = "FailZone";

        [Header("Events")]
        [SerializeField] private UnityEvent _onCaught = new UnityEvent();
        [SerializeField] private UnityEvent _onMissed = new UnityEvent();

        private Vector3 _startPosition;
        private bool _isResolved;
        private Rigidbody2D _rigidbody;

        public UnityEvent OnCaught => _onCaught;
        public UnityEvent OnMissed => _onMissed;
        public bool IsActive => !_isResolved;

        public float GetDistanceTraveled()
        {
            return Vector3.Distance(_startPosition, transform.position);
        }

        public void Initialize(Vector2 force, float torque)
        {
            _startPosition = transform.position;
            _isResolved = false;

            _rigidbody.AddForce(force, ForceMode2D.Impulse);
            _rigidbody.AddTorque(torque, ForceMode2D.Impulse);
        }

        private void Awake()
        {
            _rigidbody = GetComponent<Rigidbody2D>();
            _startPosition = transform.position;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (_isResolved) return;

            if (other.CompareTag(_catchZoneTag))
            {
                _isResolved = true;
                _onCaught.Invoke();
                Destroy(gameObject);
            }
            else if (other.CompareTag(_failZoneTag))
            {
                _isResolved = true;
                _onMissed.Invoke();
                Destroy(gameObject);
            }
        }
    }
}
