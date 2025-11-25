using UnityEngine;

public class Player_WallJumpState : EntityState
{
    public Player_WallJumpState(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
    }
    
    public override void Enter()
    {
        base.Enter();
        
        player.Flip();
        player.SetVelocity(player.wallJumpDirection.x * -player.facinddirection, player.wallJumpDirection.y);
    }
    
    public override void Update()
    {
        base.Update();
        
        if (rb.linearVelocity.x != 0)
        {
            player.SetVelocity(player.moveInput.x * player.movementSpeed, rb.linearVelocity.y);
        }
        
        // מעברים לסטייטים אחרים
        if (rb.linearVelocity.y < 0)
        {
            stateMachine.ChangeState(player.fallState);
        }
        if (player.wallDetected)
            stateMachine.ChangeState(player.Player_SlideState);
    }
}