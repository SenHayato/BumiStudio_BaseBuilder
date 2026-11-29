using UnityEngine;

namespace SenHayato.Core
{
    public interface IState
    {
        public void Enter();
        public void Update();
        public void Exit();
    }
}
