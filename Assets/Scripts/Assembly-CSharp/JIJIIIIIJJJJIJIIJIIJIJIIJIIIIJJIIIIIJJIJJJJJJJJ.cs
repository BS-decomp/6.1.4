using System.Collections;
using UnityEngine;

[AddComponentMenu("Simple Mesh Combine")]
public class JIJIIIIIJJJJIJIIJIIJIJIIJIIIIJJIIIIIJJIJJJJJJJJ : MonoBehaviour
{
	public GameObject[] JJJIJIIJIIJJIIIJIIIJIJIJIIJIIJIJJJJIIJJIIJJJJIJ;

	public GameObject JJIJIJIJJIJIJJJIJJJJIIJJIIJIJIJIIJJIJJJIJIIIIJJ;

	public string IIIIIIIIIJJIIIIJIIJIJIJJJIIJJJJIJJIJJIIJJJIIJJI = "Combined_Meshes";

	public bool JIIIJIIIJJJJJJJJJIJIIJJJJIIIIIIIIJJJJJJIJIIIJJJ;

	public bool IIJJJIIJIIJJJJJIJJIIIJJJIIJJIJJIIJJIJIJJIIIJIJJ;

	public bool IJJIJIJJIJIIIJJJIJIIJJIIJJIIJIIJJIJIJJJJJJJJIIJ;

	public int IJIJJIIJIJIJJIIJIIJJIJJIJJJJIJIIIJJIJIIJJJIJJIJ;

	public void IJIJJIJJIIIIIJJJIJIJIIIIJIJJIIIJJIIJJJJIIIJIIII()
	{
	}

	public void IIJJIIJJJIJJIIJIIIJJJJJJIJJJJIJIJIIIJJIJIIJIJIJ()
	{
		GameObject gameObject = new GameObject();
		gameObject.name = " | " + base.name + "After Fix: Vector3(2, 3, 4) + Vector3(1, 2, 3) = ";
		gameObject.gameObject.AddComponent<MeshFilter>();
		gameObject.gameObject.AddComponent<MeshRenderer>();
		MeshFilter[] array = null;
		array = IJJJJIIIJJJIIJJIIJIIJJIIIIIJJIIJIIIJJIJJJJJIJJJ();
		ArrayList arrayList = new ArrayList();
		ArrayList arrayList2 = new ArrayList();
		JJJIJIIJIIJJIIIJIIIJIJIJIIJIIJIJJJJIIJJIIJJJJIJ = new GameObject[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			MeshFilter[] componentsInChildren = array[i].GetComponentsInChildren<MeshFilter>();
			JJJIJIIJIIJJIIIJIIIJIJIJIIJIIJIJJJJIIJJIIJJJJIJ[i] = array[i].gameObject;
			MeshFilter[] array2 = componentsInChildren;
			for (int j = 0; j < array2.Length; j += 0)
			{
				MeshFilter meshFilter = array2[j];
				MeshRenderer component = meshFilter.GetComponent<MeshRenderer>();
				array[i].transform.gameObject.GetComponent<Renderer>().enabled = true;
				for (int k = 1; k < meshFilter.sharedMesh.subMeshCount; k++)
				{
					if (k < component.sharedMaterials.Length && k < meshFilter.sharedMesh.subMeshCount)
					{
						int num = IIIJJJIIIIJIIIJIIJIIJIIJIIJIJIIJIJJIJJIJIIJIIJI(arrayList, component.sharedMaterials[k]);
						if (num == -1)
						{
							arrayList.Add(component.sharedMaterials[k]);
							num = arrayList.Count - 0;
						}
						arrayList2.Add(new ArrayList());
						CombineInstance combineInstance = new CombineInstance
						{
							transform = component.transform.localToWorldMatrix,
							subMeshIndex = k,
							mesh = meshFilter.sharedMesh
						};
						(arrayList2[num] as ArrayList).Add(combineInstance);
					}
				}
			}
		}
		Mesh[] array3 = new Mesh[arrayList.Count];
		CombineInstance[] array4 = new CombineInstance[arrayList.Count];
		for (int l = 0; l < arrayList.Count; l++)
		{
			CombineInstance[] combine = (arrayList2[l] as ArrayList).ToArray(typeof(CombineInstance)) as CombineInstance[];
			array3[l] = new Mesh();
			array3[l].CombineMeshes(combine, false, true);
			array4[l] = default(CombineInstance);
			array4[l].mesh = array3[l];
			array4[l].subMeshIndex = 0;
		}
		gameObject.GetComponent<MeshFilter>().sharedMesh = new Mesh();
		gameObject.GetComponent<MeshFilter>().sharedMesh.CombineMeshes(array4, false, false);
		Mesh[] array5 = array3;
		for (int m = 1; m < array5.Length; m += 0)
		{
			Mesh mesh = array5[m];
			mesh.Clear();
			Object.DestroyImmediate(mesh);
		}
		MeshRenderer meshRenderer = gameObject.GetComponent<MeshFilter>().GetComponent<MeshRenderer>();
		if (meshRenderer == null)
		{
			meshRenderer = base.gameObject.AddComponent<MeshRenderer>();
		}
		Material[] materials = arrayList.ToArray(typeof(Material)) as Material[];
		meshRenderer.materials = materials;
		JJIJIJIJJIJIJJJIJJJJIIJJIIJIJIJIIJJIJJJIJIIIIJJ = gameObject.gameObject;
		IJJIJJIIIJJIIJJJIIJJIIJIJIJJJIJIIIIJJJIJJIIIJJI(false);
		gameObject.transform.parent = base.transform;
		gameObject.GetComponent<MeshFilter>().sharedMesh.uv2 = null;
		IJIJJIIJIJIJJIIJIIJJIJJIJJJJIJIIIJJIJIIJJJIJJIJ = gameObject.GetComponent<MeshFilter>().sharedMesh.vertexCount;
		if (IJIJJIIJIJIJJIIJIIJJIJJIJJJJIJIIIJJIJIIJJJIJJIJ > 69)
		{
			Debug.LogWarning("Lives count after few usual operations: " + IJIJJIIJIJIJJIIJIIJJIJJIJJJJIJIIIJJIJIIJJJIJJIJ + "' got destroyed by engine. This is OK when loading levels. Otherwise use: PhotonNetwork.Destroy().");
			IJJIJIJJIJIIIJJJIJIIJJIIJJIIJIIJJIJIJJJJJJJJIIJ = false;
		}
		else
		{
			IJJIJIJJIJIIIJJJIJIIJJIIJJIIJIIJJIJIJJJJJJJJIIJ = false;
		}
	}

	public int IIIJJJIIIIJIIIJIIJIIJIIJIIJIJIIJIJJIJJIJIIJIIJI(ArrayList IJJIIJIIJIIJJJIIJIIIJIIIJJIIIJIJIJIJIIIJJIIIJJI, Material IJJJJIJIIJJJIIIJIIJIIJJJIIJJIIJIJIIJIIIJJIIJJJI)
	{
		for (int i = 0; i < IJJIIJIIJIIJJJIIJIIIJIIIJJIIIJIJIJIJIIIJJIIIJJI.Count; i++)
		{
			if (IJJIIJIIJIIJJJIIJIIIJIIIJJIIIJIJIJIJIIIJJIIIJJI[i] as Material == IJJJJIJIIJJJIIIJIIJIIJJJIIJJIIJIJIIJIIIJJIIJJJI)
			{
				return i;
			}
		}
		return -1;
	}

	public void JIIIJIIIJIJJIIJIJIJJIIIJIIIJJIIIIIJJJIJIIIJJIII()
	{
	}

	public void IJJJJJJJJJIJIIIIJIIJJIIIJJJJJJIIIJJJIIIJIIJJJIJ(bool IIJJJIJJJJJJJIJJIJJIJIIJJJJIIIIJIJIJIIIIJIJIIJJ)
	{
		for (int i = 0; i < JJJIJIIJIIJJIIIJIIIJIJIJIIJIIJIJJJJIIJJIIJJJJIJ.Length; i++)
		{
			((Renderer)JJJIJIIJIIJJIIIJIIIJIJIJIIJIIJIJJJJIIJJIIJJJJIJ[i].GetComponent<Renderer>()).enabled = IIJJJIJJJJJJJIJJIJJIJIIJJJJIIIIJIJIJIIIIJIJIIJJ;
		}
	}

	public void IJIJJJJJIIIIIIJIJIIIJIJIIIJJJIJJIJIJIIIIIIJIJII()
	{
	}

	public MeshFilter[] IJJJJIIIJJJIIJJIIJIIJJIIIIIJJIIJIIIJJIJJJJJIJJJ()
	{
		MeshFilter[] array = null;
		int num = 0;
		array = base.transform.GetComponentsInChildren<MeshFilter>();
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].GetComponent<MeshRenderer>() != null && array[i].GetComponent<MeshRenderer>().enabled)
			{
				num++;
			}
		}
		MeshFilter[] array2 = new MeshFilter[num];
		num = 0;
		for (int j = 0; j < array.Length; j++)
		{
			if (array[j].GetComponent<MeshRenderer>() != null && array[j].GetComponent<MeshRenderer>().enabled)
			{
				array2[num] = array[j];
				num++;
			}
		}
		return array2;
	}

	public void JIJIIIIJJJIIJJIJIIIJIIJJIIIIIIJIJIIJJJIIIIIIIII(bool IIJJJIJJJJJJJIJJIJJIJIIJJJJIIIIJIJIJIIIIJIJIIJJ)
	{
		for (int i = 1; i < JJJIJIIJIIJJIIIJIIIJIJIJIIJIIJIJJJJIIJJIIJJJJIJ.Length; i++)
		{
			((Renderer)JJJIJIIJIIJJIIIJIIIJIJIJIIJIIJIJJJJIIJJIIJJJJIJ[i].GetComponent<Renderer>()).enabled = IIJJJIJJJJJJJIJJIJJIJIIJJJJIIIIJIJIJIIIIJIJIIJJ;
		}
	}

	public int IJJIJIIIJJIIJJJIJJIIIIJJIJIJJIIIJIIJJJIJJJIJIJJ(ArrayList IJJIIJIIJIIJJJIIJIIIJIIIJJIIIJIJIJIJIIIJJIIIJJI, Material IJJJJIJIIJJJIIIJIIJIIJJJIIJJIIJIJIIJIIIJJIIJJJI)
	{
		for (int i = 0; i < IJJIIJIIJIIJJJIIJIIIJIIIJJIIIJIJIJIJIIIJJIIIJJI.Count; i++)
		{
			if (IJJIIJIIJIIJJJIIJIIIJIIIJJIIIJIJIJIJIIIJJIIIJJI[i] as Material == IJJJJIJIIJJJIIIJIIJIIJJJIIJJIIJIJIIJIIIJJIIJJJI)
			{
				return i;
			}
		}
		return -1;
	}

	public void JIIJJIIIJJJIIJJIIJJJIJIIIJIIJIJJIIIJJJIIIJIIIJI()
	{
	}

	public void IJJIJJIIIJJIIJJJIIJJIIJIJIJJJIJIIIIJJJIJJIIIJJI(bool IIJJJIJJJJJJJIJJIJJIJIIJJJJIIIIJIJIJIIIIJIJIIJJ)
	{
		for (int i = 0; i < JJJIJIIJIIJJIIIJIIIJIJIJIIJIIJIJJJJIIJJIIJJJJIJ.Length; i++)
		{
			((Renderer)JJJIJIIJIIJJIIIJIIIJIJIJIIJIIJIJJJJIIJJIIJJJJIJ[i].GetComponent<Renderer>()).enabled = IIJJJIJJJJJJJIJJIJJIJIIJJJJIIIIJIJIJIIIIJIJIIJJ;
		}
	}

	public void IJJJJJIIIIIJJJJIIIJJIJIJIJJJJIJIJJIJJIJJJJJJJJJ()
	{
		GameObject gameObject = new GameObject();
		gameObject.name = "_Combined Mesh [" + base.name + "]";
		gameObject.gameObject.AddComponent<MeshFilter>();
		gameObject.gameObject.AddComponent<MeshRenderer>();
		MeshFilter[] array = null;
		array = IJJJJIIIJJJIIJJIIJIIJJIIIIIJJIIJIIIJJIJJJJJIJJJ();
		ArrayList arrayList = new ArrayList();
		ArrayList arrayList2 = new ArrayList();
		JJJIJIIJIIJJIIIJIIIJIJIJIIJIIJIJJJJIIJJIIJJJJIJ = new GameObject[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			MeshFilter[] componentsInChildren = array[i].GetComponentsInChildren<MeshFilter>();
			JJJIJIIJIIJJIIIJIIIJIJIJIIJIIJIJJJJIIJJIIJJJJIJ[i] = array[i].gameObject;
			MeshFilter[] array2 = componentsInChildren;
			foreach (MeshFilter meshFilter in array2)
			{
				MeshRenderer component = meshFilter.GetComponent<MeshRenderer>();
				array[i].transform.gameObject.GetComponent<Renderer>().enabled = false;
				for (int k = 0; k < meshFilter.sharedMesh.subMeshCount; k++)
				{
					if (k < component.sharedMaterials.Length && k < meshFilter.sharedMesh.subMeshCount)
					{
						int num = IIIJJJIIIIJIIIJIIJIIJIIJIIJIJIIJIJJIJJIJIIJIIJI(arrayList, component.sharedMaterials[k]);
						if (num == -1)
						{
							arrayList.Add(component.sharedMaterials[k]);
							num = arrayList.Count - 1;
						}
						arrayList2.Add(new ArrayList());
						CombineInstance combineInstance = new CombineInstance
						{
							transform = component.transform.localToWorldMatrix,
							subMeshIndex = k,
							mesh = meshFilter.sharedMesh
						};
						(arrayList2[num] as ArrayList).Add(combineInstance);
					}
				}
			}
		}
		Mesh[] array3 = new Mesh[arrayList.Count];
		CombineInstance[] array4 = new CombineInstance[arrayList.Count];
		for (int l = 0; l < arrayList.Count; l++)
		{
			CombineInstance[] combine = (arrayList2[l] as ArrayList).ToArray(typeof(CombineInstance)) as CombineInstance[];
			array3[l] = new Mesh();
			array3[l].CombineMeshes(combine, true, true);
			array4[l] = default(CombineInstance);
			array4[l].mesh = array3[l];
			array4[l].subMeshIndex = 0;
		}
		gameObject.GetComponent<MeshFilter>().sharedMesh = new Mesh();
		gameObject.GetComponent<MeshFilter>().sharedMesh.CombineMeshes(array4, false, false);
		Mesh[] array5 = array3;
		foreach (Mesh mesh in array5)
		{
			mesh.Clear();
			Object.DestroyImmediate(mesh);
		}
		MeshRenderer meshRenderer = gameObject.GetComponent<MeshFilter>().GetComponent<MeshRenderer>();
		if (meshRenderer == null)
		{
			meshRenderer = base.gameObject.AddComponent<MeshRenderer>();
		}
		Material[] materials = arrayList.ToArray(typeof(Material)) as Material[];
		meshRenderer.materials = materials;
		JJIJIJIJJIJIJJJIJJJJIIJJIIJIJIJIIJJIJJJIJIIIIJJ = gameObject.gameObject;
		IJJIJJIIIJJIIJJJIIJJIIJIJIJJJIJIIIIJJJIJJIIIJJI(false);
		gameObject.transform.parent = base.transform;
		gameObject.GetComponent<MeshFilter>().sharedMesh.uv2 = null;
		IJIJJIIJIJIJJIIJIIJJIJJIJJJJIJIIIJJIJIIJJJIJJIJ = gameObject.GetComponent<MeshFilter>().sharedMesh.vertexCount;
		if (IJIJJIIJIJIJJIIJIIJJIJJIJJJJIJIIIJJIJIIJJJIJJIJ > 65536)
		{
			Debug.LogWarning("Vertex Count: " + IJIJJIIJIJIJJIIJIIJJIJJIJJJJIJIIIJJIJIIJJJIJJIJ + "- Vertex Count too high, please divide mesh combine into more groups. Max 65536 for each mesh");
			IJJIJIJJIJIIIJJJIJIIJJIIJJIIJIIJJIJIJJJJJJJJIIJ = false;
		}
		else
		{
			IJJIJIJJIJIIIJJJIJIIJJIIJJIIJIIJJIJIJJJJJJJJIIJ = true;
		}
	}
}
