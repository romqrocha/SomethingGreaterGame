using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(SpriteRenderer))]
public class Item : MonoBehaviour
{

    [SerializeField]
    private GameConditions _gameConditions;

    [SerializeField]
    private PlayerConditions _player;

    [SerializeField]
    private ItemConfig _itemConfig;

    private SpriteRenderer _sprite;

    private Vector2 _gravForce;

    private Vector2 _currVelocity;

    private bool _updating = true;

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
        }
    }

    private void ApplyVelocity(float deltaTime)
    {
        Vector3 deltaPos = new(_currVelocity.x * deltaTime, _currVelocity.y * deltaTime, 0);
        transform.position += deltaPos;
    }

    private Vector2 RandomThrowDirection()
    {
        Vector2 impulse;

        impulse.x = Random.Range(0.8f, 1);
        impulse.y = Random.Range(0.4f, 1);

        return impulse;
    }

    void Start()
    {
        if (_gameConditions == null)
        {
            Debug.LogError("null gameConditions");
            _updating = false;
            return;
        }
        if (_player == null)
        {
            Debug.LogError("null player");
            _updating = false;
            return;
        }
        if (_itemConfig == null)
        {
            Debug.LogError("null itemConfig");
            _updating = false;
            return;
        }

        _sprite = GetComponent<SpriteRenderer>();
        if (_sprite == null)
        {
            Debug.LogError("missing SpriteRenderer");
            _updating = false;
            return;
        }
        if (Mouse.current == null)
        {
            Debug.LogError("No mouse device lol");
            _updating = false;
            return;
        }

        // init
        _sprite.sprite = _itemConfig.Sprite;
        _gravForce = new(0, -_gameConditions.Gravity);
        _currVelocity = Vector2.zero;

        ApplyForce(_gameConditions.ThrowStrength, RandomThrowDirection());
    }

    void Update()
    {
        if (!_updating)
        {
            return;
        }

        ApplyForce(Time.deltaTime, _gravForce);
        ApplyVelocity(Time.deltaTime);
    }

    Vector2 CalcClickDirection(Vector3 mousePos, SpriteRenderer sprite)
    {
        Vector3 spritePos = sprite.bounds.center;

        float xOffset = mousePos.x - spritePos.x;
        float maxXOffset = sprite.bounds.extents.x;

        Vector2 force;
        force.x = -xOffset / maxXOffset;
        force.y = 1;

        return force;
    }

    void OnMouseDown()
    {
        Camera cam = Camera.main;

        Vector3 mousePos = cam.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        

        Vector2 clickDirection = CalcClickDirection(mousePos, _sprite);

        _currVelocity = Vector2.zero;
        ApplyForce(_player.ClickStrength, clickDirection);
    }
}
