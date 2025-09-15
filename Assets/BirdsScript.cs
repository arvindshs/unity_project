using UnityEngine;
using UnityEngine.InputSystem; // Required for new input system

public class BirdsScript : MonoBehaviour
{
    public Rigidbody2D rigidBody2D;
    public float flapStrength;
    public LogicScript logic;
    public bool birdAlive = true;

    void Start()
    {
        logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicScript>();
    }
    void Update()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame && birdAlive)
        {
            rigidBody2D.linearVelocity = Vector2.up * flapStrength;
        }
        if (birdAlive)
        {
            Vector3 viewportPos = Camera.main.WorldToViewportPoint(transform.position);
            if (viewportPos.y > 1f || viewportPos.y < 0f)
            {
                logic.gameOver();
            }
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        logic.gameOver();
        birdAlive = false;
    }

}
