using UnityEngine;

public class Player_AttackState : EntityState
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Player_AttackState(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
    }


    // Update is called once per frame
    public override void Enter()
    {
        base.Enter();
        player.SetVelocity(0, rb.linearVelocity.y);
    }

    public override void Update()
    {
        base.Update();

        if (this.isAnimationFinished())
        {
            stateMachine.ChangeState(player.idleState);
        }
        
    }
}
