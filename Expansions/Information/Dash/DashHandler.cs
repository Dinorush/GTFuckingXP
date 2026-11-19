using Player;
using UnityEngine;
using XpExpansions.Manager;

namespace XpExpansions.Information.Dash
{
    internal sealed class DashHandler : MonoBehaviour
    {
        private PlayerAgent _player = null!;
        private PlayerCharacterController _controller = null!;
        private PlayerLocomotion _locomotion = null!;
        private float _bufferTime = 0f;
        private bool _hasReleased = true;
        private float _dashEnd = 0f;
        private float _dashCooldown = 0f;
        private Vector3 _dashDirection = Vector3.zero;
        private const float BUFFER_TIME = 0.15f;
        

        private void Awake()
        {
            _player = GetComponent<PlayerAgent>();
            _controller = _player.PlayerCharacterController;
            _locomotion = _player.Locomotion;
        }

        private void Update()
        {
            var state = _locomotion.m_currentStateEnum;
            float time = Clock.Time;
            bool allow;
            switch (state)
            {
                case PlayerLocomotion.PLOC_State.Stand: 
                case PlayerLocomotion.PLOC_State.Run:
                    allow = !DashManager.ActiveAbility.AirOnly;
                    break;
                case PlayerLocomotion.PLOC_State.Jump: 
                case PlayerLocomotion.PLOC_State.Fall:
                    allow = true;
                    break;
                default:
                    allow = false;
                    break;
            }

            if (!allow)
            {
                _dashEnd = 0f;
                CheckReleaseAndBuffer(time);
                return;
            }

            if (ShouldDash(time))
            {
                _dashEnd = DashManager.ActiveAbility.Duration;
                _dashCooldown = time + DashManager.ActiveAbility.Cooldown;
                _dashDirection = _locomotion.m_move;
                _hasReleased = false;
            }
            CheckReleaseAndBuffer(time);

            if (_dashEnd > 0) 
            {
                float delta = Math.Min(_dashEnd, Clock.Delta);
                _dashEnd -= delta;
                _controller.Move(_dashDirection * delta * DashManager.ActiveAbility.Speed);
                if (DashManager.ActiveAbility.DisableGravity)
                {
                    _locomotion.VerticalAcceleration = Vector3.zero;
                    _locomotion.VerticalVelocity = Vector3.zero;
                }
            }
        }

        private bool ShouldDash(float time)
        {
            if (!_hasReleased || time < _dashCooldown || !_locomotion.InputIsForwardEnoughForRun()) return false;

            if (_bufferTime > time) return true;

            return InputMapper.GetButtonKeyMouseGamepad(InputAction.Run, _player.InputFilter);
        }

        private void CheckReleaseAndBuffer(float time)
        {
            if (!_hasReleased && !InputMapper.GetButtonKeyMouseGamepad(InputAction.Run, _player.InputFilter))
                _hasReleased = true;

            if (_hasReleased && InputMapper.GetButtonDownKeyMouseGamepad(InputAction.Run, _player.InputFilter) && !_locomotion.InputIsForwardEnoughForRun())
                _bufferTime = time + BUFFER_TIME;
        }
    }
}
