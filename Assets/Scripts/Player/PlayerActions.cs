using UnityEngine;

public class PlayerActions : MonoBehaviour
{
    PlayerInputs inputs;
    Rigidbody2D rb;
    Animator playerAnim;
    SpriteRenderer sr;
    float moveX;
    private void Awake()
    {
        inputs = new PlayerInputs();
        rb = GetComponent<Rigidbody2D>();
        playerAnim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
    }

    private void OnEnable()
    {
        inputs.Player.Enable();
        inputs.Player.Shoot.performed += OnShoot;
    }

    void Start()
    {
        
    }
    void Update()
    {   
        moveX = inputs.Player.Walk.ReadValue<float>();
    }

    private void FixedUpdate()
    {   
        rb.linearVelocity = new Vector2(moveX * 5f, rb.linearVelocity.y);
        playerAnim.SetBool("isWalking", moveX != 0);
        if(moveX != 0) sr.flipX = moveX < 0;
    }

    void OnShoot(UnityEngine.InputSystem.InputAction.CallbackContext context)
    {
        playerAnim.SetTrigger("shotFire");
    }

    private void OnDisable()
    {
        inputs.Player.Shoot.performed -= OnShoot;
        inputs.Player.Disable();
    }
}
