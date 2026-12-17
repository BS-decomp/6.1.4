using System;

[Serializable]
public class WeaponUpgradeData
{
	public Enum005 Currency;

	public CryptoInt Price;

	public CryptoInt FaceDamage = CryptoInt.Method00074(50);

	public CryptoInt BodyDamage = CryptoInt.Method00074(20);

	public CryptoInt HandDamage = CryptoInt.Method00074(10);

	public CryptoInt LegDamage = CryptoInt.Method00074(5);

	public CryptoFloat FireRate = CryptoFloat.Method00074(0.1f);

	public CryptoFloat Accuracy = CryptoFloat.Method00074(10f);

	public CryptoFloat FireAccuracy = CryptoFloat.Method00074(10f);

	public CryptoInt Ammo = CryptoInt.Method00074(20);

	public CryptoInt MaxAmmo = CryptoInt.Method00074(100);

	public CryptoFloat Mass = CryptoFloat.Method00074(0.01f);
}
