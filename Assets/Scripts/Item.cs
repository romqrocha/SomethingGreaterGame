using Unity.VisualScripting;
using UnityEngine;

public class Item : MonoBehaviour
{
    [SerializeField]
    private GameConditions _gameConditions;

    private Vector2 _gravForce;

    private Vector2 _currVelocity;

    private void ApplyForce(float deltaTime, Vector2 force)
    {
        _currVelocity += force * deltaTime;
        ApplyVelocity(deltaTime);
    }

    private void ApplyVelocity(float deltaTime)
    {
        Vector3 deltaPos = new(_currVelocity.x * deltaTime, _currVelocity.y * deltaTime, 0);
        transform.position += deltaPos;
    }

    void Start()
    {
        if (_gameConditions == null)
        {
            Debug.LogError("null gameConditions");
        }

        // init
        _gravForce = new(0, -_gameConditions.Gravity);
        _currVelocity = new(0, 0);
    }

    void Update()
    {
        ApplyForce(Time.deltaTime, _gravForce);
    }
}
