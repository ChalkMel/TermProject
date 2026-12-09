using System;
using System.Collections.Generic;
using TowersSystem.Runtimes;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace TowersSystem.BuildSystem
{
    public class PlacedTowerRegistry
    {
        private readonly Dictionary<Vector3Int, TowerRuntimeBase> _towers = new();
        private readonly Tilemap _tilemap;

        public PlacedTowerRegistry(Tilemap tilemap = null)
        {
            _tilemap = tilemap;
        }

        public IEnumerable<TowerRuntimeBase> All
        {
            get
            {
                foreach (var kv in _towers)
                    if (kv.Value != null)
                        yield return kv.Value;
            }
        }

        public bool TryGet(Vector3Int cell, out TowerRuntimeBase tower)
        {
            if (_towers.TryGetValue(cell, out tower))
            {
                if (tower != null) return true;
                
                _towers.Remove(cell);
                tower = null;
            }
            return false;
        }

        public bool Contains(Vector3Int cell) =>
            _towers.TryGetValue(cell, out var t) && t != null;

        public bool TryAdd(Vector3Int cell, TowerRuntimeBase tower)
        {
            if (tower == null) return false;
            if (!_towers.TryAdd(cell, tower)) return false;

            tower.OnTowerDestroyed += HandleTowerDestroyed;
            return true;
        }

        public bool Remove(Vector3Int cell)
        {
            if (!_towers.TryGetValue(cell, out var tower)) return false;
            if (tower != null) tower.OnTowerDestroyed -= HandleTowerDestroyed;
            return _towers.Remove(cell);
        }

        private void HandleTowerDestroyed(TowerRuntimeBase tower)
        {
            if (tower == null) return;

            tower.OnTowerDestroyed -= HandleTowerDestroyed;

            Vector3Int cell = tower.CellPosition;
            if (_towers.TryGetValue(cell, out var current) && current == tower)
                _towers.Remove(cell);
            
            if (_tilemap != null && tower is not BlockerTowerRuntime)
            {
                _tilemap.SetTransformMatrix(cell, Matrix4x4.identity);
                _tilemap.SetTile(cell, null);
            }
        }
    }
}