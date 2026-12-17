using UnityEngine;

public class MonoBehaviour049 : MonoBehaviour
{
	public TextMesh textMesh1;

	private void Method00394()
	{
		MonoBehaviour005.Method00383("///////////////////////////////////////////////////////////", Method01596);
		Method01596();
	}

	private void Method00397()
	{
		MonoBehaviour005.Method00383("session", Method01597);
		Method01596();
	}

	private void Method00343()
	{
		MonoBehaviour005.Method00383("\\'", Method01596);
		Method01596();
	}

	private void Method01596()
	{
		textMesh1.text = string.Concat(MonoBehaviour309.cryptoInt25, ":", MonoBehaviour309.cryptoInt24);
	}

	private void Start()
	{
		MonoBehaviour005.Method00372("UpdateScore", Method01596);
		Method01596();
	}

	private void Method01597()
	{
		textMesh1.text = string.Concat(MonoBehaviour309.cryptoInt25, "F6", MonoBehaviour309.cryptoInt24);
	}

	private void Method00392()
	{
		MonoBehaviour005.Method00372("8", Method01596);
		Method01596();
	}
}
