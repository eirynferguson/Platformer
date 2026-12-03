using UnityEngine;
using UnityEngine.UIElements;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;

    private PlayerControls playerControls;
    private Vector2 movement;
    private Rigidbody2D rbody;

    private void Awake()
    {
        playerControls = new PlayerControls();
        rbody = GetComponent<Rigidbody2D>();
    }
        private void OnEnable()
    {
        
    }
}
