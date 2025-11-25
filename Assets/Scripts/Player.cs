using UnityEngine;

public class Player : MonoBehaviour
{
    public PlayerInputSet input { get; private set; }
    private StateMachine stateMachine;

    public Rigidbody2D rb { get; private set; }
    public Animator animator { get; private set; }

    public Player_IdleState idleState { get; private set; }
    public Player_MoveState moveState { get; private set; }

    public Player_JumpState jumpState { get; private set; }

    public Player_FallState fallState { get; private set; }
    public Player_SlideState Player_SlideState { get; private set; }

    public Player_WallJumpState wallJumpState { get; private set; }

    public Player_AttackState attackState { get; private set; }

    public Player_DashState dashState { get; private set; }

    public Vector2 wallJumpDirection;

    public float dashSpeed = 20f;

    public float dashTime = 0.5f;

    public float dashCooldown = 0.5f; // אופציונלי

    public float lastDashTime = -999f;


    public Vector2 moveInput { get; private set; }

    public float movementSpeed = 3.5f;

    public bool isFacingRight = true;

    public float facinddirection { get; private set; } = 1f;


    [SerializeField]
    public float jumpForce = 7f ;

    public float wallJumpForce { get; private set; } = 3.5f;


    [SerializeField] public float groundCheckDist = 2.1f;

    [SerializeField] private float wallCheckDist ;

    [SerializeField] 
    LayerMask groundLayer;

    [SerializeField] 
    public bool groundDetected { get; private set; }

    [SerializeField]  
    public bool wallDetected { get; private set; }






    



    private void Awake()
    {
        stateMachine = new StateMachine();
        input = new PlayerInputSet();
        animator = GetComponentInChildren<Animator>();
        rb = GetComponent<Rigidbody2D>();
        
        idleState = new Player_IdleState(this, stateMachine, "Idle");
        moveState = new Player_MoveState(this, stateMachine, "Move");
        jumpState = new Player_JumpState(this, stateMachine, "JumpFall");
        fallState = new Player_FallState(this, stateMachine, "JumpFall");
        Player_SlideState= new Player_SlideState(this, stateMachine, "WallDet");
        wallJumpState = new Player_WallJumpState(this, stateMachine, "JumpFall");
        dashState = new Player_DashState(this, stateMachine, "Dash");
        attackState = new Player_AttackState(this, stateMachine, "Attack");

    }

    private void OnEnable()
    {
        input.Enable();


        input.Player.Movement.performed += ctx => moveInput = ctx.ReadValue<Vector2>();
        input.Player.Movement.canceled += ctx => moveInput = Vector2.zero;
    }

    private void OnDisable()
    {
        input.Disable();
    }

    private void Start()
    {
         stateMachine.Initialize(idleState);
    }

    private void Update()
    {
        stateMachine.UpdateActiveState();
        HandleCollisionDetection();
    }

    public void SetVelocity(float xVelocity,float yVelocity)
    {
        rb.linearVelocity = new Vector2(xVelocity, yVelocity);
    }

        private void HandleCollisionDetection()
    {
        groundDetected = Physics2D.Raycast(transform.position, Vector2.down,groundCheckDist, groundLayer);
        wallDetected = Physics2D.Raycast(transform.position, Vector2.right * facinddirection,wallCheckDist, groundLayer);
    }

    public void TryToFlip(){
        if((moveInput.x > 0 && !isFacingRight) || (moveInput.x < 0 && isFacingRight)){
            Flip();
        }
    }


    public void Flip(){
        transform.Rotate(0f,180f,0f);
        facinddirection *= -1f;
        isFacingRight = !isFacingRight;

    }

    private void OnDrawGizmos() {
        Gizmos.color = Color.red;
        Gizmos.DrawLine(transform.position, transform.position + new Vector3(0,-groundCheckDist,0));
        Gizmos.DrawLine(transform.position, transform.position + new Vector3(wallCheckDist * facinddirection,0,0));
    }
}
