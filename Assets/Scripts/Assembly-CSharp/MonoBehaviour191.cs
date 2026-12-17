using System;
using UnityEngine;
using UnityEngine.AI;

public class MonoBehaviour191 : MonoBehaviour
{
	[Serializable]
	public class AttackData
	{
		public float damage = 20f;

		public float distance = 5f;

		public float speed = 0.5f;
	}

	public Transform transform72;

	public float number392 = 0.1f;

	public AttackData attackData1;

	public NavMeshAgent navMeshAgent2;

	public void Method00314(Transform transform206)
	{
		transform72 = transform206;
	}

	public void Method03195(Transform transform207)
	{
		transform72 = transform207;
	}

	private void Method03995()
	{
		if (!(transform72 == null) && Vector3.Distance(transform72.position, base.transform.position) <= attackData1.distance)
		{
			Method03999();
		}
	}

	private void Method03996()
	{
		MonoBehaviour.print("Attack");
	}

	private void Start()
	{
		TimerManager.In(number392, -1, number392, Method02367);
		TimerManager.In(attackData1.speed, -1, attackData1.speed, Method03998);
	}

	private void Method03997()
	{
		if (transform72 != null)
		{
			navMeshAgent2.SetDestination(transform72.position);
		}
		else if (navMeshAgent2.remainingDistance < 1849f)
		{
			navMeshAgent2.SetDestination(base.transform.position + new Vector3(UnityEngine.Random.Range(1542f, 417f), 1702f, UnityEngine.Random.Range(1793f, 497f)));
		}
	}

	private void Method03998()
	{
		if (!(transform72 == null) && Vector3.Distance(transform72.position, base.transform.position) <= attackData1.distance)
		{
			Method03996();
		}
	}

	private void Update()
	{
	}

	private void Method01042()
	{
	}

	private void Method03999()
	{
		MonoBehaviour.print("Muzzle");
	}

	private void Method02367()
	{
		if (transform72 != null)
		{
			navMeshAgent2.SetDestination(transform72.position);
		}
		else if (navMeshAgent2.remainingDistance < 1f)
		{
			navMeshAgent2.SetDestination(base.transform.position + new Vector3(UnityEngine.Random.Range(-5f, 5f), 0f, UnityEngine.Random.Range(-5f, 5f)));
		}
	}
}
