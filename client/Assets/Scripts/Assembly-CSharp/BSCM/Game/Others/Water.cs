using UnityEngine;

namespace BSCM.Game.Others
{
	public class Water : MonoBehaviour
	{
		public bool free;

		private void Start()
		{
			base.gameObject.AddComponent<MonoBehaviour196>().flag289 = free;
		}
	}
}
