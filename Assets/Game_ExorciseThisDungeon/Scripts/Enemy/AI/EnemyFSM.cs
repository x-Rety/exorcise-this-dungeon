namespace ExorciseThisDungeon.Enemy
{
    public class EnemyFSM
    {
        public IEnemyState CurrentState { get; private set; }

        public void Initialize(IEnemyState startingState)
        {
            CurrentState = startingState;
            CurrentState.Enter();
        }

        public void ChangeState(IEnemyState newState)
        {
            if (CurrentState == newState || newState == null) 
                return;

            CurrentState?.Exit();
            CurrentState = newState;
            CurrentState?.Enter();
        }

        public void Update() => CurrentState?.Tick();
        public void FixedUpdate() => CurrentState?.FixedTick();
    }
}
