using Unity.VisualScripting;
using UnityEngine;

public class ItemSpawner : MonoBehaviour
{
    [SerializeField]
    private GameObject _item;

    [SerializeField]
    private float _spawnInterval;

    private float _timeSinceLastSpawn = 0;

    private void Spawn()
    {
        Instantiate(_item);
    }

    void Start()
    {
        if (_item == null)
        {
            Debug.LogError("null item");
        }

        if (_spawnInterval <= 0)
        {
            Debug.LogError("spawn interval must be > 0");
        }
    }

    void Update()
    {
        _timeSinceLastSpawn += Time.deltaTime;
        if (_timeSinceLastSpawn >= _spawnInterval)
        {
            Spawn();
            _timeSinceLastSpawn = 0;
        }
    }
}
