using TMPro;
using UnityEngine;

public enum GravityDirection
{
    Down,
    Left,
    Up,
    Right
}

public class GravityController : MonoBehaviour
{
    [SerializeField] private GravityDirection currentDirection = GravityDirection.Down;
    [SerializeField] private float gravityStrength = 9.81f;
    [SerializeField] private TMP_Text directionText;
    [SerializeField] private TMP_Text hintText;

    public GravityDirection CurrentDirection => currentDirection;
    public Vector2 GravityVector => DirectionToVector(currentDirection) * gravityStrength;

    private void Awake()
    {
        ApplyGravity(currentDirection, true);

        if (hintText != null)
            hintText.text = "Arrow keys: change gravity";
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.DownArrow))
            ApplyGravity(GravityDirection.Down);
        else if (Input.GetKeyDown(KeyCode.LeftArrow))
            ApplyGravity(GravityDirection.Left);
        else if (Input.GetKeyDown(KeyCode.UpArrow))
            ApplyGravity(GravityDirection.Up);
        else if (Input.GetKeyDown(KeyCode.RightArrow))
            ApplyGravity(GravityDirection.Right);
    }

    public void ApplyGravity(GravityDirection direction)
    {
        ApplyGravity(direction, false);
    }

    public void ResetToCheckpointGravity()
    {
        ApplyGravity(currentDirection, true);
    }

    private void ApplyGravity(GravityDirection direction, bool force)
    {
        if (!force && currentDirection == direction)
            return;

        currentDirection = direction;
        Physics2D.gravity = DirectionToVector(currentDirection) * gravityStrength;
        UpdateUI();
    }

    private void UpdateUI()
    {
        if (directionText != null)
            directionText.text = "Gravity: " + currentDirection;
    }

    private static Vector2 DirectionToVector(GravityDirection direction)
    {
        switch (direction)
        {
            case GravityDirection.Left:
                return Vector2.left;
            case GravityDirection.Up:
                return Vector2.up;
            case GravityDirection.Right:
                return Vector2.right;
            default:
                return Vector2.down;
        }
    }
}
