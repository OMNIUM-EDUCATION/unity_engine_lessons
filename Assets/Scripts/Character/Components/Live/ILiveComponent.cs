using System;

namespace OmniumLessons
{
	public interface ILiveComponent
	{
		// event - это оповещение: объект «кричит», если персонаж умер.
		// Action — список тех, кто услышит этот крик и выполнит свою работу 
		public event Action OnDeath;
		
		public bool IsAlive { get; }
		public int MaxHealth { get; }
		public float Health { get; }
		
		public void GetDamage(int damage);
	}
}