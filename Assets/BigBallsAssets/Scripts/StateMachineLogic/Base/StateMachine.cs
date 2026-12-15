using System;
using System.Collections.Generic;
using UnityEngine.Scripting;
using Assets.BigBallsAssets.Scripts.Tools;

namespace Assets.BigBallsAssets.Scripts.StateMachineLogic.Base
{
    [Preserve]
    public class StateMachine : IDisposable
    {
        private readonly TransitionRequest _transitionRequest;
        private readonly Dictionary<Type, IState> _states = new();

        private IState _state;

        public StateMachine(TransitionRequest transitionRequest)
        {
            _transitionRequest = transitionRequest.ThrowIfNull();
            _transitionRequest.TransitionRequested += OnTransitionRequested;
        }

        public StateMachine Add(IState state)
        {
            state.ThrowIfNull();
            Type type = state.GetType();

            _states.ContainsKey(type).ThrowIfTrue();
            _states[type] = state;

            return this;
        }

        public void SetState<T>()
            where T : IState
        {
            OnTransitionRequested(typeof(T));
        }

        public void Dispose()
        {
            _transitionRequest.TransitionRequested -= OnTransitionRequested;

            _state?.Exit();
            _state = null;
            _states.Clear();
        }

        private void OnTransitionRequested(Type type)
        {
            type.ThrowIfNull();

            IState state = _states[type];

            if (_state == state)
            {
                return;
            }

            _state?.Exit();
            _state = state;
            _state.Enter();
        }
    }
}
