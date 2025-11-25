using UnityEngine;

public class Player_DashState : EntityState
{
    private float dashDirection;
    private float originalGravity;

    public Player_DashState(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
    }
    public override void Enter() {
        base.Enter();
        // משך הדש
        stateTimer = player.dashTime;

        // שמירת כיוון ודאגה שלא ישתנה בזמן הדש
        dashDirection = player.facinddirection;

        // איפוס גרביטי
        originalGravity = player.rb.gravityScale;
        player.rb.gravityScale = 0f;

        // קבע מהירות התחלתית
        player.SetVelocity(player.dashSpeed * dashDirection, 0f);

        // עדכן זמן אחרון לדש (למקרה של cooldown)
        player.lastDashTime = Time.time;
    }

    public override void LogicUpdate() {
        base.LogicUpdate(); // מוריד את stateTimer
        // שמירה על מהירות הדש כל פריים (בשימוש dashDirection הקבוע)
        player.SetVelocity(player.dashSpeed * dashDirection, 0f);

        // בדיקות ביטול (קירות וכו')
        CancelDashIfNeeded();

        // סיום הדש לפי טיימר
        if (stateTimer < 0f) {
            if (player.groundDetected) stateMachine.ChangeState(player.idleState);
            else stateMachine.ChangeState(player.fallState);
        }
    }

    public override void Exit() {
        base.Exit();
        // החזרת גרביטי
        player.rb.gravityScale = originalGravity;
        // אפס מהירות X (או השאר Y כפי שהיה)
        player.SetVelocity(0f, player.rb.linearVelocity.y);
    }

    private void CancelDashIfNeeded() {
        if (player.wallDetected) {
            if (player.groundDetected) stateMachine.ChangeState(player.idleState);
            else stateMachine.ChangeState(player.Player_SlideState);
        }
    }
}
