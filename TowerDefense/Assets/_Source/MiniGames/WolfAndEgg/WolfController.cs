using Core.Input;
using UnityEngine;

namespace MiniGames.WolfAndEggs
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class WolfController : MonoBehaviour
    {
        [Header("Bounds")]
        [SerializeField] private float minX = -6f;
        [SerializeField] private float maxX = 6f;
        [SerializeField] private float moveSpeed = 8f;

        [Header("Input")]
        [SerializeField] private bool useKeyboard = true;
        [SerializeField] private bool usePointer = true;

        [Header("Visuals")]
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private bool spriteFacesLeftByDefault = false;

        private bool _active = true;
        public bool IsActive => _active;

        private void Awake()
        {
            var rb = GetComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.gravityScale = 0f;

            var col = GetComponent<Collider2D>();
            col.isTrigger = true;

            if (spriteRenderer == null)
                spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }

        private void Update()
        {
            if (!_active) return;
            if (InputReader.Instance == null) return;

            var input = InputReader.Instance;

            float targetX = transform.position.x;
            bool hasTarget = false;

            if (useKeyboard)
            {
                float axis = input.Move.x;
                if (Mathf.Abs(axis) > 0.01f)
                {
                    targetX = transform.position.x + axis * moveSpeed * Time.deltaTime;
                    hasTarget = true;
                }
            }

            if (usePointer && input.ClickHeld)
            {
                Vector3 wp = Camera.main.ScreenToWorldPoint(input.Point);
                float pointerX = Mathf.Clamp(wp.x, minX, maxX);
                targetX = Mathf.MoveTowards(transform.position.x, pointerX, moveSpeed * Time.deltaTime);
                hasTarget = true;
            }

            if (!hasTarget) return;

            Vector3 p = transform.position;
            p.x = Mathf.Clamp(targetX, minX, maxX);
            float moveDelta = p.x - transform.position.x;
            transform.position = p;

            if (spriteRenderer != null && Mathf.Abs(moveDelta) > 0.0001f)
            {
                bool movingRight = moveDelta > 0f;
                spriteRenderer.flipX = spriteFacesLeftByDefault ? movingRight : !movingRight;
            }
        }

        public void SetActive(bool value) => _active = value;
    }
}