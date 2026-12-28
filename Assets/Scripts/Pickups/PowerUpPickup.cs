using UnityEngine;

public class PowerUpPickup : MonoBehaviour
{
    public enum PowerUpType
    {
        Ammo,
        Health
    }

    [Header("PowerUp")]
    [SerializeField] private PowerUpType type = PowerUpType.Ammo;
    [SerializeField] private bool destroyOnPickup = true;

    [Header("Ammo")]
    [SerializeField] private bool useEquippedWeaponAmmo = true;
    [SerializeField] private AmmoType ammoType = AmmoType.Pistol;
    [SerializeField, Min(1)] private int ammoAmount = 15;

    [Header("Health / Shield")]
    [SerializeField, Min(1)] private int healAmount = 1;

    private bool isConsumed;

    private void OnTriggerEnter(Collider other)
    {
        if (isConsumed)
        {
            return;
        }

        bool consumed = false;

        if (type == PowerUpType.Ammo)
        {
            AmmoInventory ammoInventory = other.GetComponentInParent<AmmoInventory>();
            if (ammoInventory != null)
            {
                AmmoType targetAmmo = ammoType;

                if (useEquippedWeaponAmmo)
                {
                    WeaponInventory weaponInventory = other.GetComponentInParent<WeaponInventory>();
                    WeaponSO equippedWeapon = weaponInventory != null ? weaponInventory.CurrentWeapon : null;

                    if (equippedWeapon == null)
                    {
                        consumed = false;
                        ammoInventory = null;
                    }
                    else
                    {
                        targetAmmo = equippedWeapon.AmmoType;
                    }
                }

                if (ammoInventory != null)
                {
                    int added = ammoInventory.AddAmmo(targetAmmo, ammoAmount);
                    consumed = added > 0;
                }
            }
        }
        else if (type == PowerUpType.Health)
        {
            PlayerHealth playerHealth = other.GetComponentInParent<PlayerHealth>();
            if (playerHealth != null)
            {
                consumed = playerHealth.Heal(healAmount);
            }
        }

        if (consumed)
        {
            isConsumed = true;

            if (destroyOnPickup)
            {
                Destroy(gameObject);
            }
        }
    }
}