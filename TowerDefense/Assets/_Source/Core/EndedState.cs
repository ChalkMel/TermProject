namespace Core.Core
{
    internal sealed class EndedState : IGameState
    {
        private readonly GameFlowController _flow;
        public EndedState(GameFlowController flow) => _flow = flow;

        public void Enter() => _flow.PauseAll();
        public void Exit()  { }
    }
}