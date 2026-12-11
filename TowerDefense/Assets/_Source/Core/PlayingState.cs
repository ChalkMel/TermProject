namespace Core
{
    namespace Core
    {
        internal sealed class PlayingState : IGameState
        {
            private readonly GameFlowController _flow;
            public PlayingState(GameFlowController flow) => _flow = flow;

            public void Enter()  => _flow.ResumeAll();
            public void Exit()   { }
        }
    }
}