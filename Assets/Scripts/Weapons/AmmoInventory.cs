using System;
using System.Collections.Generic;
using UnityEngine;

public enum AmmoType
{
    Pistol,
    MachineGun,
    Sniper
}

[Serializable]
public struct AmmoCapEntry
{
    public AmmoType type;
    [Min(0)] public int maxCapacity;
    [Min(0)] public int initialAmount;
}

public class AmmoInventory : MonoBehaviour
{
    [SerializeField] private List<AmmoCapEntry> capacities = new();

    private readonly Dictionary<AmmoType, int> _current = new();
    private readonly Dictionary<AmmoType, int> _max = new();

    public event Action<AmmoType, int, int> OnAmmoChanged;

    private void Awake()
    {
        foreach (var entry in capacities)
        {
            _max[entry.type] = Mathf.Max(0, entry.maxCapacity);
            _current[entry.type] = Mathf.Clamp(entry.initialAmount, 0, _max[entry.type]);
        }
    }

    public int GetAmmo(AmmoType type) => _current.TryGetValue(type, out var v) ? v : 0;
    public int GetMaxAmmo(AmmoType type) => _max.TryGetValue(type, out var v) ? v : 0;

    public int AddAmmo(AmmoType type, int amount)
    {
        if (amount <= 0 || !_max.ContainsKey(type)) return 0;

        int current = _current[type];
        int max = _max[type];
        int added = Mathf.Min(amount, max - current);

        if (added > 0)
        {
            _current[type] = current + added;
            OnAmmoChanged?.Invoke(type, _current[type], max);
        }
        return added;
    }

    public int ConsumeAmmo(AmmoType type, int amount)
    {
        if (amount <= 0 || !_current.ContainsKey(type)) return 0;

        int current = _current[type];
        int taken = Mathf.Min(amount, current);

        if (taken > 0)
        {
            _current[type] = current - taken;
            OnAmmoChanged?.Invoke(type, _current[type], _max[type]);
        }
        return taken;
    }
}