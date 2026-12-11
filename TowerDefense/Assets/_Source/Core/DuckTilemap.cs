using System.Collections;
using System.Collections.Generic;
using Core.Input;
using SoundSystem;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Tilemaps;

namespace Ducks
{
    [RequireComponent(typeof(Tilemap))]
    public class DuckTilemap : MonoBehaviour
    {
        [Header("Refs")]
        [SerializeField] private Tilemap tilemap;

        [Header("Audio")]
        [SerializeField] private SoundType quackSound = SoundType.DuckQuack;
        [SerializeField] private float sameCellCooldown = 0.2f;

        [Header("Feedback")]
        [SerializeField] private bool animatePunch = true;
        [SerializeField] private float punchAmount  = 0.2f;
        [SerializeField] private float punchDuration = 0.15f;
        [SerializeField] private AudioService audio;
        
        private readonly Dictionary<Vector3Int, float> _lastQuackTime = new();

        private void Awake()
        {
            if (tilemap == null) tilemap = GetComponent<Tilemap>();
        }

        private void Update()
        {
            if (InputReader.Instance == null) return;
            if (!InputReader.Instance.ClickDown) return;
            if (InputReader.IsPointerOverUI()) return;

            var cam = Camera.main;
            if (cam == null) return;

            Vector3 world = cam.ScreenToWorldPoint(InputReader.Instance.Point);
            world.z = 0f;

            Vector3Int cell = tilemap.WorldToCell(world);
            TileBase tile = tilemap.GetTile(cell);
            if (tile == null) return;

            Quack(cell);
        }

        private void Quack(Vector3Int cell)
        {
            if (_lastQuackTime.TryGetValue(cell, out float last) &&
                Time.time - last < sameCellCooldown)
                return;

            _lastQuackTime[cell] = Time.time;

            if (audio != null)
            {
                Vector3 worldPos = tilemap.GetCellCenterWorld(cell);
                audio.PlayAt(quackSound, worldPos);
            }

            if (animatePunch) StartCoroutine(Punch(cell));
        }

        private IEnumerator Punch(Vector3Int cell)
        {
            tilemap.SetTransformMatrix(cell, Matrix4x4.identity);

            float elapsed = 0f;
            while (elapsed < punchDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / punchDuration);
                float s = 1f + Mathf.Sin(t * Mathf.PI) * punchAmount;
                tilemap.SetTransformMatrix(cell,
                    Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(s, s, 1f)));
                yield return null;
            }

            tilemap.SetTransformMatrix(cell, Matrix4x4.identity);
        }
    }
}