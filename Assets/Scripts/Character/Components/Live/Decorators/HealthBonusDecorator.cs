using OmniumLessons;
using UnityEngine;

public class HealthBonusDecorator : LiveComponentDecorator
{
    private readonly int _bonusPercent;

    public HealthBonusDecorator(ILiveComponent wrapped, int bonusPercent)
        : base(wrapped)
    {
        _bonusPercent = bonusPercent;
        ApplyBonus();
    }

    private void ApplyBonus()
    {
        int newMax = (int)(_wrapped.MaxHealth * (1 + _bonusPercent / 100f));

        Debug.Log($"[PASSIVE] HP: {_wrapped.MaxHealth} -> {newMax}");

        var field = _wrapped.GetType().GetField("_maxHealth",
            System.Reflection.BindingFlags.NonPublic |
            System.Reflection.BindingFlags.Instance);

        if (field != null)
        {
            field.SetValue(_wrapped, newMax);
        }
    }

    public override int MaxHealth => _wrapped.MaxHealth;
}