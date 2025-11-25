using UnityEngine;

public class Player_AiredState : EntityState
{
    public Player_AiredState(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public override void Enter()
    {
        base.Enter();
    }
    // Update is called once per frame
    public override void Update()
    {
        base.Update();
        if (rb.linearVelocity.x != 0){
            player.SetVelocity(player.moveInput.x * player.movementSpeed, rb.linearVelocity.y);
        }

    }
}
