using UnityEngine;

public class Player_JumpState : Player_AiredState
{

    public Player_JumpState(Player player, StateMachine stateMachine, string stateName) : base(player, stateMachine, stateName)
    {
    }

    // Update is called once per frame

    public override void Enter()
    {
        base.Enter();
        player.SetVelocity(player.moveInput.x * player.movementSpeed, player.jumpForce);
    }

    public override void Update()
    {
        base.Update();
        player.SetVelocity(player.moveInput.x * player.movementSpeed, rb.linearVelocity.y);
        player.TryToFlip();

        if (rb.linearVelocity.y < 0)
        {
            stateMachine.ChangeState(player.fallState);         
        }
        if (player.wallDetected)
            stateMachine.ChangeState(player.Player_SlideState);
    }
}