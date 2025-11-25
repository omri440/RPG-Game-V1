using UnityEngine;

public class Player_SlideState : Player_AiredState
{
    public Player_SlideState(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    

    // Update is called once per frame
    public override void Update()
    {
        base.Update();
        HandleWallSlide();
        if (input.Player.Jump.WasPressedThisFrame())
        {
            stateMachine.ChangeState(player.wallJumpState);
        }
        else if (player.groundDetected)
        {   
            stateMachine.ChangeState(player.idleState);
            player.Flip();
        }   
        else if (!player.wallDetected)
        {
            stateMachine.ChangeState(player.fallState);
        } 

    }
    private void HandleWallSlide()
    {
        if (player.moveInput.y < 0)
        {
            player.SetVelocity(rb.linearVelocity.x, rb.linearVelocity.y);

        }
        else
        {
            player.SetVelocity(0, rb.linearVelocity.y * .7f);
    }
}
}