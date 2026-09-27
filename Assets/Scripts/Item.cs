using Unity.VisualScripting;
using UnityEngine;

public class Item : MonoBehaviour
{
    [SerializeField]
    private GameConditions _gameConditions;

    private Vector2 _gravForce;

    void ApplyForce(float deltaTime, Vector2 force)
    {
        Vector3 deltaPos = new(force.x * deltaTime, force.y * deltaTime, 0);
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
    }

    void Update()
    {
        ApplyForce(Time.deltaTime, _gravForce);
    }
}
