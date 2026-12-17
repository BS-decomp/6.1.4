using UnityEngine;

namespace BSCM.Game.Others
{
	public class Teleport : MonoBehaviour
	{
		public Vector3 to;

		private void Start()
		{
			MonoBehaviour276 monoBehaviour276_1 = base.gameObject.AddComponent<MonoBehaviour276>();
			monoBehaviour276_1.vector3_123 = to;
		}
	}
}
