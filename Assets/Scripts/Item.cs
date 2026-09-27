using Unity.VisualScripting;
using UnityEngine;

public class Item : MonoBehaviour
{
    [SerializeField]
    private GameConditions _gameConditions;

    [SerializeField]
    private ItemConfig _itemConfig;

    private Vector2 _gravForce;

    private Vector2 _currVelocity;

    private const float IMPULSE = 1;

    private void ApplyForce(float deltaTime, Vector2 force)
    {
        float mass = _itemConfig.Mass;

        if (mass <= 0)
        {
            Debug.LogError("Can't apply force on 0 mass.");
        } 
        else
        {
            _currVelocity += force * deltaTime / mass;
            ApplyVelocity(deltaTime);
        }
    }

    private void ApplyVelocity(float deltaTime)
    {
        Vector3 deltaPos = new(_currVelocity.x * deltaTime, _currVelocity.y * deltaTime, 0);
        transform.position += deltaPos;
    }

    private Vector2 RandomImpulse()
    {
        Vector2 impulse;

        impulse.x = Random.Range(0.5f, 1);
        impulse.y = Random.Range(0.5f, 1);

        return impulse;
    }

    void Start()
    {
        if (_gameConditions == null)
        {
            Debug.LogError("null gameConditions");
        }
        if (_itemConfig == null)
        {
            Debug.LogError("null itemConfig");
        }

        // init
        _gravForce = new(0, -_gameConditions.Gravity);
        _currVelocity = new(0, 0);

        Vector2 throwForce = RandomImpulse();
        ApplyForce(IMPULSE, throwForce);
    }

    void Update()
    {
        ApplyForce(Time.deltaTime, _gravForce);
    }
}
