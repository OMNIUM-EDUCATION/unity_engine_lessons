using UnityEngine;


namespace OmniumLessons.Projectiles
{
	public class ForwardProjectileController : ProjectileController
	{
		[SerializeField] private Rigidbody rigidbody;


		protected override void OnMove()
		{
			rigidbody ??= GetComponent<Rigidbody>();
			rigidbody.velocity = projectileDirection * projectileSpeed * Time.deltaTime;
		}
	}
}