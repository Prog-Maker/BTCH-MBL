using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;

namespace TopCore
{
    /// <summary>
    ///     SwipeDetector v.1.0.0 | 12.02.2024
    ///     Класс для определения направления свайпов
    /// </summary>
    public class SwipeDetector
    {
        private const float MIN_SWIPE_LENGTH = 0.5f;

        private const float EIGHT_DIR_ANGLE = 0.906f;
        private const float FOUR_DIR_ANGLE = 0.5f;
        private const float DEFAULT_DPI = 72f;
        private const float DPCM_FACTOR = 2.54f;


        public float _dpcm;

        //public float _swipeStartTime;
        //public float _swipeEndTime;
        public bool _swipeEnded;

        public Vector2 _firstPressPos;

        public Swipe _swipeDirection;

        private static readonly Dictionary<Swipe, Vector2> _cardinalDirections = new()
        {
            { Swipe.Up, CardinalDirection.Up },
            { Swipe.Down, CardinalDirection.Down },
            { Swipe.Right, CardinalDirection.Right },
            { Swipe.Left, CardinalDirection.Left },
            { Swipe.UpRight, CardinalDirection.UpRight },
            { Swipe.UpLeft, CardinalDirection.UpLeft },
            { Swipe.DownRight, CardinalDirection.DownRight },
            { Swipe.DownLeft, CardinalDirection.DownLeft }
        };

        private readonly bool _useEightDirections;
        private readonly bool _canUseInUI;
        private readonly bool _triggerSwipeAtMinLength;
        private readonly float _swipeLength;

        public SwipeDetector(float swipeLength = MIN_SWIPE_LENGTH, bool useEightDirections = false, bool canUseInUI = false, bool triggerSwipeAtMinLength = false)
        {
            _useEightDirections = useEightDirections;
            _swipeLength = swipeLength;
            _canUseInUI = canUseInUI;
            _triggerSwipeAtMinLength = triggerSwipeAtMinLength;

            float dpi = Screen.dpi == 0 ? DEFAULT_DPI : Screen.dpi;
            _dpcm = dpi / DPCM_FACTOR;
        }

        public void StartSwipe(Vector2 pos)
        {
            _firstPressPos = pos;
            _swipeEnded = false;
        }


        /// <summary>
        ///     Attempts to detect the current swipe direction.
        ///     Should be called over multiple frames in an Update-like loop.
        /// </summary>
        public Swipe DetectSwipe(Vector2 secondPressPos)
        {
            if (_canUseInUI && EventSystem.current.IsPointerOverGameObject())
            {
                return Swipe.None;
            }

            //if (GetTouchInput() || GetMouseInput())
            //{
            // Swipe already ended, don't detect until a new swipe has begun
            if (_swipeEnded)
            {
                return Swipe.None;
            }

            var currentSwipe = secondPressPos - _firstPressPos;
            float swipeCm = currentSwipe.magnitude / _dpcm;

            // Check the swipe is long enough to count as a swipe (not a touch, etc)
            if (swipeCm < _swipeLength)
            {
                // Swipe was not long enough, abort
                if (!_triggerSwipeAtMinLength)
                {
                    if (Application.isEditor)
                    {
                        //Debug.Log("[SwipeManager] Swipe was not long enough.");
                    }

                    _swipeDirection = Swipe.None;
                }

                return Swipe.None;
            }
            //Debug.Log($"DetectSwipe: _firstPressPos = {_firstPressPos} secondPressPos = {secondPressPos} currentSwipe = {currentSwipe}");
            //_swipeEndTime = Time.time;
            //swipeVelocity = currentSwipe * (_swipeEndTime - _swipeStartTime);
            _swipeDirection = GetSwipeDirByTouch(currentSwipe);
            _swipeEnded = true;
            return _swipeDirection;
            //if (_onSwipeDetected != null)
            //{
            //    _onSwipeDetected(_swipeDirection, swipeVelocity, _firstPressPos);
            //}
            //}
            //else
            //{
            //    _swipeDirection = Swipe.None;
            //}
        }

        private Swipe GetSwipeDirByTouch(Vector2 currentSwipe)
        {
            currentSwipe.Normalize();
            var swipeDir = _cardinalDirections.FirstOrDefault(dir => IsDirection(currentSwipe, dir.Value));
            return swipeDir.Key;
        }

        private bool IsDirection(Vector2 direction, Vector2 cardinalDirection)
        {
            float angle = _useEightDirections ? EIGHT_DIR_ANGLE : FOUR_DIR_ANGLE;
            return Vector2.Dot(direction, cardinalDirection) > angle;
        }
    }
}