using UnityEngine;

public static class EditorMouseTouch
{
#if UNITY_EDITOR
	private static int lastFrame = -1;
	private static int count;
	private static Touch current;

	private static void Refresh()
	{
		if (lastFrame == Time.frameCount)
		{
			return;
		}
		lastFrame = Time.frameCount;
		bool down = Input.GetMouseButtonDown(0);
		bool up = Input.GetMouseButtonUp(0);
		bool held = Input.GetMouseButton(0);
		if (!down && !up && !held)
		{
			count = 0;
			return;
		}
		Vector2 position = Input.mousePosition;
		Touch touch = default(Touch);
		touch.fingerId = 0;
		touch.position = position;
		touch.rawPosition = position;
		touch.tapCount = 1;
		touch.deltaTime = Time.unscaledDeltaTime;
		if (down)
		{
			touch.phase = TouchPhase.Began;
			touch.deltaPosition = Vector2.zero;
		}
		else if (up)
		{
			touch.phase = TouchPhase.Ended;
			touch.deltaPosition = Vector2.zero;
		}
		else
		{
			Vector2 delta = position - current.position;
			touch.deltaPosition = delta;
			touch.phase = (delta.sqrMagnitude > 0f) ? TouchPhase.Moved : TouchPhase.Stationary;
		}
		current = touch;
		count = 1;
	}

	public static int touchCount
	{
		get
		{
			Refresh();
			return count;
		}
	}

	public static Touch GetTouch(int index)
	{
		Refresh();
		return current;
	}

	public static Touch[] touches
	{
		get
		{
			Refresh();
			if (count == 0)
			{
				return new Touch[0];
			}
			return new Touch[1] { current };
		}
	}
#else
	public static int touchCount
	{
		get
		{
			return Input.touchCount;
		}
	}

	public static Touch GetTouch(int index)
	{
		return Input.GetTouch(index);
	}

	public static Touch[] touches
	{
		get
		{
			return Input.touches;
		}
	}
#endif
}
