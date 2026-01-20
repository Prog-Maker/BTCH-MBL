using Anthill.Utils;
using MobileConsole;
using UnityEngine;

namespace TopCore
{
    public class ConsoleHelper : MonoBehaviour
    {
        public enum SwipeSide
        {
            None,
            Up,
            Down,
            Left,
            Right
        }

        public enum SwipeCorner
        {
            None,
            LeftUp,
            RightUp,
            RightDown,
            LeftDown
        }

        public struct SwipeData
        {
            public Vector2 startPosition;
            public Vector2 endPosition;
            public SwipeSide side;
            public SwipeCorner corner;
            public bool isSwiped;

            public void Reset()
            {
                side = SwipeSide.None;
                corner = SwipeCorner.None;
                isSwiped = false;
            }

            public float VerticalDistance()
            {
                return Mathf.Abs(startPosition.y - endPosition.y);
            }

            public float HorizontalDistance()
            {
                return Mathf.Abs(startPosition.x - endPosition.x);
            }

            public bool DetectSwipe(float aMinDistance)
            {
                side = SwipeSide.None;
                corner = SwipeCorner.None;
                isSwiped = false;

                if (Vector3.Distance(startPosition, endPosition) > aMinDistance)
                {
                    if (VerticalDistance() > HorizontalDistance())
                    {
                        side = startPosition.y - endPosition.y > 0.0f
                                   ? SwipeSide.Down
                                   : SwipeSide.Up;
                    }
                    else
                    {
                        side = startPosition.x - endPosition.x > 0.0f
                                   ? SwipeSide.Left
                                   : SwipeSide.Right;
                    }

                    float angle = AntAngle.BetweenDeg(startPosition, endPosition);
                    if (angle < 0.0f)
                    {
                        corner = AntMath.InRange(Mathf.Abs(angle), 0.0f, 90.0f)
                                     ? SwipeCorner.LeftUp
                                     : SwipeCorner.RightUp;
                    }
                    else
                    {
                        corner = AntMath.InRange(Mathf.Abs(angle), 0.0f, 90.0f)
                                     ? SwipeCorner.LeftDown
                                     : SwipeCorner.RightDown;
                    }

                    isSwiped = true;
                    return true;
                }

                return false;
            }
        }

        private readonly SwipeData[] _swipes = new SwipeData[20];
        private readonly float _minDistanceForSwipe = 10.0f;
        private readonly bool detectSwipeOnlyAfterRelease = false;

        #region Unity Calls

#if DebugLog
		private void OnEnable()
		{
			Application.logMessageReceived += LogCallbackHandler;
		}

		private void Update()
		{
			if (Input.GetKeyDown(KeyCode.Quote)
				|| Input.GetKeyDown(KeyCode.BackQuote)
				|| Input.GetKeyDown(KeyCode.Tilde)
				|| Input.GetKeyDown(KeyCode.Backslash))
			{
				LogConsole.ToggleShow();
			}

			UpdateTouchInput();
		}

		private void OnDisable()
		{
			Application.logMessageReceived -= LogCallbackHandler;
		}
#endif

        #endregion Unity Calls

        #region Private Methods

        private void UpdateTouchInput()
        {
            // 1. Reset swipes.
            // ----------------
            for (int i = _swipes.Length - 1; i >= 0; i--)
            {
                _swipes[i].Reset();
            }

            // 2. Detect new swipes.
            // ---------------------
            Touch touch;
            SwipeData swipe;
            for (int i = Input.touches.Length - 1; i >= 0; i--)
            {
                touch = Input.touches[i];
                swipe = _swipes[i];

                swipe.side = SwipeSide.None;
                swipe.corner = SwipeCorner.None;
                swipe.isSwiped = false;

                if (touch.phase == TouchPhase.Began)
                {
                    swipe.startPosition = touch.position;
                    swipe.endPosition = touch.position;
                }

                if (!detectSwipeOnlyAfterRelease && touch.phase == TouchPhase.Moved)
                {
                    swipe.endPosition = touch.position;
                    swipe.DetectSwipe(_minDistanceForSwipe);
                }

                if (touch.phase == TouchPhase.Ended)
                {
                    swipe.endPosition = touch.position;
                    swipe.DetectSwipe(_minDistanceForSwipe);
                }

                _swipes[i] = swipe;
            }

            // 3. Detect correct swipes.
            // -------------------------
            int countTouches = 0;
            SwipeSide prevSwipe = SwipeSide.None;
            for (int i = 0, n = _swipes.Length; i < n; i++)
            {
                if (_swipes[i].isSwiped)
                {
                    countTouches++;
                    if (countTouches == 2)
                    {
                        if (prevSwipe == _swipes[i].side)
                        {
                            if (prevSwipe == SwipeSide.Down)
                            {
                                LogConsole.Show();
                            }
                            else if (prevSwipe == SwipeSide.Up)
                            {
                                LogConsole.Hide();
                            }
                        }

                        break;
                    }

                    prevSwipe = _swipes[i].side;
                }
            }
        }

        #endregion Private Methods

        #region Event Handlers

        private void LogCallbackHandler(string aCondition, string aStackTrace, LogType aType)
        {
            if (aType == LogType.Error || aType == LogType.Exception)
            {
                LogConsole.Show();
            }
        }

        #endregion Event Handlers
    }
}