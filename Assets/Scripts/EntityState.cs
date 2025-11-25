using UnityEngine;

public abstract class EntityState
{
    protected Player player;
    protected StateMachine stateMachine;

    protected Rigidbody2D rb;

    protected Animator animator;

    protected PlayerInputSet input;
    protected string animBoolName;

    protected float stateTimer;
    


    public EntityState(Player player, StateMachine stateMachine, string animBoolName)
    {
        this.player = player;
        this.stateMachine = stateMachine;
        this.animBoolName = animBoolName;
        rb = player.rb;
        animator = player.animator;
        input = player.input;
    }

    public virtual void Enter()
    {
     animator.SetBool(animBoolName, true);
     Debug.Log("I enter " + animBoolName);
    }

    

    public virtual void Update()
    {
        
    
    animator.SetFloat("Yvelocity", rb.linearVelocity.y);
    if (input.Player.Dash.WasPressedThisFrame() && CanDash())
        {
            stateMachine.ChangeState(player.dashState);
        
        }
    if (input.Player.Attack.WasPressedThisFrame() && CanAttack())
    {
        stateMachine.ChangeState(player.attackState);
    }
    }
    protected virtual bool CanDash() {
        if (stateMachine.currentState == player.dashState) return false;
        //בדיקה לאחר כך על הקיר 
        // if (player.wallDetected && !player.groundDetected ) return false;
        if (Time.time < player.lastDashTime + player.dashCooldown) return false;
        return true;
    }   
    protected virtual bool CanAttack() 
{
    if (stateMachine.currentState == player.attackState) return false;
    // אפשר להוסיף עוד תנאים - קומבו, cooldown וכו'
    return true;
}
    public virtual void Exit()
    {
        animator.SetBool(animBoolName, false);
        Debug.Log("I exit " + animBoolName);
    }


    public virtual void LogicUpdate() {
        stateTimer -= Time.deltaTime;
    }
    public bool isAnimationFinished()
    {
        
        return animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1f;   
    }
}

