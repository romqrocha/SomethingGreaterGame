using Unity.VisualScripting;
using UnityEngine;

public class ItemSpawner : MonoBehaviour
{
    [SerializeField]
    private GameObject _item;

    [SerializeField]
    private float _spawnInterval;

    private float _timeSinceLastSpawn = 0;

    private bool _updating = true;

    private void Spawn()
    {
        Instantiate(_item, transform);
    }

    void Start()
    {
        if (_item == null)
        {
            Debug.LogError("null item");
            _updating = false;
            return;
        }

        if (_spawnInterval <= 0)
        {
            Debug.LogError("spawn interval must be > 0");
            _updating = false;
            return;
        }
    }

    void Update()
    {
        if (!_updating)
        {
            return;
        }

        _timeSinceLastSpawn += Time.deltaTime;
        if (_timeSinceLastSpawn >= _spawnInterval)
        {
            Spawn();
            _timeSinceLastSpawn = 0;
        }
    }
}
