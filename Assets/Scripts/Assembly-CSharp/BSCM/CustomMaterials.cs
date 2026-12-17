using UnityEngine;

namespace BSCM
{
	public class CustomMaterials : MonoBehaviour
	{
		public Material[] materials;

		public Material error;

		private static CustomMaterials Instance;

		public static CustomMaterials instance
		{
			get
			{
				if (Instance == null)
				{
					GameObject gameObject = Resources.Load("Others/CustomMaterials") as GameObject;
					if (gameObject != null)
					{
						Instance = gameObject.GetComponent<CustomMaterials>();
					}
				}
				return Instance;
			}
		}
	}
}
