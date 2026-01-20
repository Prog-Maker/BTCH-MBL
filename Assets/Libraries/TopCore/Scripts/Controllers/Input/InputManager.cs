// ReSharper disable UnusedMember.Global

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;

namespace TopCore
{
    /// <summary>
    ///     InputManager (бывший SwipeManager) v.1.0.2 | 01.01.2022
    ///     манагер для считывания свайпов в редакторе и на тач устройствах
    /// </summary>
    /// History
    /// v.1.0.1 12.02.2024 - добавил события OnPressDetected и OnReleaseDetected
    /// v.1.0.2 12.02.2024 - переименовал с On на Event
    public class InputManager : MonoBehaviour
    {
        private const float EIGHT_DIR_ANGLE = 0.906f;
        private const float FOUR_DIR_ANGLE = 0.5f;
        private const float DEFAULT_DPI = 72f;
        private const float DPCM_FACTOR = 2.54f;

        #region Inspector Variables

        [Tooltip("Min swipe distance (inches) to register as swipe")]
        public float minSwipeLength = 0.5f;

        [Tooltip("If true, a swipe is counted when the min swipe length is reached. If false, a swipe is counted when the touch/click ends.")]
        public bool triggerSwipeAtMinLength;

        [Tooltip("Whether to detect eight or four cardinal directions")]
        public bool useEightDirections;

        [Tooltip("Detect swipes over UI objects")]
        public bool canUseInUI;

        [Tooltip("Detect all even if swipe event not subscribed")]
        public bool alwaysEnabled = true;

        #endregion Inspector Variables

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

        public delegate void OnSwipeDetectedHandler(Swipe swipeDirection, Vector2 swipeVelocity, Vector2 firstPressPosition);
        public static event Action<Vector2> EventPress;
        public static event Action<Vector2> EventRelease;
        public static event Action<Vector2> EventTap;
        public static event Action<Vector2> EventMove;
        private static OnSwipeDetectedHandler _eventSwipe;

        public static event OnSwipeDetectedHandler EventSwipe
        {
            add
            {
                _eventSwipe += value;
                _autoDetectSwipes = true;
            }
            remove => _eventSwipe -= value;
        }

        public static Vector2 swipeVelocity;
        public static bool isActive;

        public static float swipeLength { get => _instance.minSwipeLength; set => _instance.minSwipeLength = value; }

        private static float _dpcm;
        private static float _swipeStartTime;
        private static float _swipeEndTime;
        private static bool _autoDetectSwipes;
        private static bool _swipeEnded;
        private static Swipe _swipeDirection;
        private static Vector2 _firstPressPos;
        private static Vector2 _secondPressPos;
        private static InputManager _instance;
        private static bool _isTap;
        private static bool _isPressed;

        private void Awake()
        {
            _instance = this;
            float dpi = Screen.dpi == 0 ? DEFAULT_DPI : Screen.dpi;
            _dpcm = dpi / DPCM_FACTOR;
            isActive = true;
            if (alwaysEnabled)
            {
                _autoDetectSwipes = true;
            }
        }

        private void Update()
        {
            if (!isActive)
            {
                return;
            }

            if (_autoDetectSwipes)
            {
                DetectSwipe();
            }
        }

        /// <summary>
        ///     Attempts to detect the current swipe direction.
        ///     Should be called over multiple frames in an Update-like loop.
        /// </summary>
        private static void DetectSwipe()
        {
            if (!_instance.canUseInUI && EventSystem.current.IsPointerOverGameObject())
            {
                return;
            }

            if (GetTouchInput() || GetMouseInput())
            {
                // Swipe already ended, don't detect until a new swipe has begun
                if (_swipeEnded)
                {
                    return;
                }

                Vector2 currentSwipe = _secondPressPos - _firstPressPos;
                float swipeCm = currentSwipe.magnitude / _dpcm;

                // Check the swipe is long enough to count as a swipe (not a touch, etc)
                if (swipeCm < _instance.minSwipeLength)
                {
                    // Swipe was not long enough, abort
                    if (!_instance.triggerSwipeAtMinLength)
                    {
                        if (Application.isEditor)
                        {
                            //Debug.Log("[SwipeManager] Swipe was not long enough.");
                        }

                        _swipeDirection = Swipe.None;
                    }

                    EventTap?.Invoke(_firstPressPos);
                    return;
                }

                _isTap = false;
                _swipeEndTime = Time.time;
                swipeVelocity = currentSwipe * (_swipeEndTime - _swipeStartTime);
                _swipeDirection = GetSwipeDirByTouch(currentSwipe);
                _swipeEnded = true;

                if (_eventSwipe != null)
                {
                    _eventSwipe(_swipeDirection, swipeVelocity, _firstPressPos);
                }
            }
            else
            {
                _swipeDirection = Swipe.None;
            }
        }

        public static bool IsSwiping()
        {
            return _swipeDirection != Swipe.None;
        }

        public static bool IsSwipingRight()
        {
            return IsSwipingDirection(Swipe.Right);
        }

        public static bool IsSwipingLeft()
        {
            return IsSwipingDirection(Swipe.Left);
        }

        public static bool IsSwipingUp()
        {
            return IsSwipingDirection(Swipe.Up);
        }

        public static bool IsSwipingDown()
        {
            return IsSwipingDirection(Swipe.Down);
        }

        public static bool IsSwipingDownLeft()
        {
            return IsSwipingDirection(Swipe.DownLeft);
        }

        public static bool IsSwipingDownRight()
        {
            return IsSwipingDirection(Swipe.DownRight);
        }

        public static bool IsSwipingUpLeft()
        {
            return IsSwipingDirection(Swipe.UpLeft);
        }

        public static bool IsSwipingUpRight()
        {
            return IsSwipingDirection(Swipe.UpRight);
        }

        #region Helper Functions

        private static bool GetTouchInput()
        {
            if (Input.touches.Length > 0)
            {
                Touch t = Input.GetTouch(0);

                // Swipe/Touch started
                if (t.phase == TouchPhase.Began)
                {
                    _firstPressPos = t.position;
                    _swipeStartTime = Time.time;
                    _swipeEnded = false;
                    _isTap = true;
                    _isPressed = true;
                    EventPress?.Invoke(_firstPressPos);
                    // Swipe/Touch ended
                }
                else if (_isTap && t.phase == TouchPhase.Ended)
                {
                    _secondPressPos = t.position;
                    EventRelease?.Invoke(_secondPressPos);
                    _isPressed = false;
                    return true;
                    // Still swiping/touching
                }
                else if (_isTap)
                {
                    // Could count as a swipe if length is long enough
                    if (_instance.triggerSwipeAtMinLength)
                    {
                        return true;
                    }
                }

                if (_isPressed)
                {
                    EventMove?.Invoke(t.position);
                }
            }

            return false;
        }

        private static bool GetMouseInput()
        {
            // Swipe/Click started
            if (Input.GetMouseButtonDown(0))
            {
                _firstPressPos = Input.mousePosition;
                _swipeStartTime = Time.time;
                _swipeEnded = false;
                _isTap = true;
                _isPressed = true;
                EventPress?.Invoke(_firstPressPos);
                // Swipe/Click ended
            }
            else if (_isTap && Input.GetMouseButtonUp(0))
            {
                _secondPressPos = Input.mousePosition;
                EventRelease?.Invoke(_secondPressPos);
                _isPressed = false;
                return true;
                // Still swiping/clicking
            }
            else if (_isTap)
            {
                // Could count as a swipe if length is long enough
                if (_instance.triggerSwipeAtMinLength)
                {
                    return true;
                }
            }

            if (_isPressed)
            {
                EventMove?.Invoke(Input.mousePosition);
            }

            return false;
        }

        private static bool IsDirection(Vector2 direction, Vector2 cardinalDirection)
        {
            var angle = _instance.useEightDirections ? EIGHT_DIR_ANGLE : FOUR_DIR_ANGLE;
            return Vector2.Dot(direction, cardinalDirection) > angle;
        }

        private static Swipe GetSwipeDirByTouch(Vector2 currentSwipe)
        {
            currentSwipe.Normalize();
            var swipeDir = _cardinalDirections.FirstOrDefault(dir => IsDirection(currentSwipe, dir.Value));
            return swipeDir.Key;
        }

        private static bool IsSwipingDirection(Swipe swipeDir)
        {
            DetectSwipe();
            return _swipeDirection == swipeDir;
        }

        #endregion Helper Functions
    }
}

internal class CardinalDirection
{
    public static readonly Vector2 Up = new(0, 1);
    public static readonly Vector2 Down = new(0, -1);
    public static readonly Vector2 Right = new(1, 0);
    public static readonly Vector2 Left = new(-1, 0);
    public static readonly Vector2 UpRight = new(1, 1);
    public static readonly Vector2 UpLeft = new(-1, 1);
    public static readonly Vector2 DownRight = new(1, -1);
    public static readonly Vector2 DownLeft = new(-1, -1);
}

public enum Swipe
{
    None,
    Up,
    Down,
    Left,
    Right,
    UpLeft,
    UpRight,
    DownLeft,
    DownRight
}