using UnityEngine;
using SenHayato.Core;
using System.Collections;

namespace SenHayato.Runtime
{
    public class StateMachine
    {
        public IState CurrentState { get; private set; }
        private MonoBehaviour _coroutineRunner;

        public StateMachine(MonoBehaviour runner)
        {
            _coroutineRunner = runner;
        }

        private IEnumerator EnterState()
        {
            CurrentState.Enter();

            //penjeda jika perlu waktu
            yield return null;
        }

        public void ChangeState(IState newState)
        {
            if (CurrentState != null)
            {
                CurrentState.Exit();
            }

            CurrentState = newState;
            if (_coroutineRunner == null)
                return;
                
            _coroutineRunner.StartCoroutine(EnterState());
        }

        public void Update()
        {
            CurrentState?.Update();
        }
    }
}