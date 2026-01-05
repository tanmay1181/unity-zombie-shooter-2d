using UnityEngine;

public class PlayerActions : MonoBehaviour
{
    PlayerInputs inputs;
    Rigidbody2D rb;
    Animator playerAnim;
    SpriteRenderer sr;
    float moveX;
    Shooter shooter;
    float lastFacing = 1f;
    float minX = -24f;
    float maxX = 56f;
    private void Awake()
    {
        inputs = new PlayerInputs();
        rb = GetComponent<Rigidbody2D>();
        playerAnim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
        shooter = GetComponent<Shooter>();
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

        float nextX = rb.position.x + moveX * 5 * Time.fixedDeltaTime;
        nextX = Mathf.Clamp(nextX, minX, maxX);

        rb.MovePosition(new Vector2(nextX, rb.position.y));

        playerAnim.SetBool("isWalking", moveX != 0);
        if (moveX > 0 && lastFacing != 1f)
        {
            sr.flipX = false;
            lastFacing = 1f;
            shooter.UpdateFirePoint();   
        }
        else if (moveX < 0 && lastFacing != -1f)
        {
            sr.flipX = true;
            lastFacing = -1f;
            shooter.UpdateFirePoint();   
        }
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
