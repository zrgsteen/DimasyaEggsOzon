using UnityEngine;

namespace WolfAndEggs.Spawning
{
    // маркер точки спавна яиц
    public class SpawnPoint : MonoBehaviour
    {
        [Header("Identity")]
        [SerializeField] private SpawnSide _side = SpawnSide.Left;
        [SerializeField] private SpawnHeight _height = SpawnHeight.Up;

        [Header("Physics")]
        [SerializeField] private Vector2 _forceDirection = new Vector2(1f, -0.5f);

        [Header("Perspective")]
        [SerializeField] private float _spawnScale = 1f;
        [SerializeField] private int _sortingOrder = 0;

        public SpawnSide Side => _side;
        public SpawnHeight Height => _height;
        public Vector2 ForceDirection => _forceDirection.normalized;
        public Vector3 Position => transform.position;
        public float SpawnScale => _spawnScale;
        public int SortingOrder => _sortingOrder;

#if UNITY_EDITOR
        private void OnDrawGizmos()
        {
            // визуализация в Scene View
            Gizmos.color = _side == SpawnSide.Left ? Color.blue : Color.red;
            Gizmos.DrawWireSphere(transform.position, 0.3f);

            Gizmos.color = Color.yellow;
            Vector3 forceEnd = transform.position + (Vector3)(_forceDirection.normalized * 1.5f);
            Gizmos.DrawLine(transform.position, forceEnd);
            Gizmos.DrawWireSphere(forceEnd, 0.1f);
        }
#endif
    }
}
