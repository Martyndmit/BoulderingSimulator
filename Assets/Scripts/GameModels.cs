using System;
using System.Collections.Generic;
using UnityEngine;

public enum HoldType { Jug, Crimp, Sloper }
public enum ClimberState { Idle, Climbing, Falling }

[Serializable]
public class HoldModel
{
    public HoldType Type;
    public float StaminaDrainRate;

    public HoldModel(HoldType type, float staminaDrainRate)
    {
        Type = type;
        StaminaDrainRate = staminaDrainRate;
    }
}

[Serializable]
public class ClimberModel
{
    public float MaxStamina = 100f;
    public float CurrentStamina;
    public float GripLevel = 100f;
    public ClimberState State = ClimberState.Idle;
    
    public List<InventoryItem> EquippedItems = new List<InventoryItem>();

    public ClimberModel()
    {
        CurrentStamina = MaxStamina;
    }
}

public abstract class InventoryItem
{
    public string ItemName { get; protected set; }
    public abstract void ApplyEffect(ClimberModel climber, HoldModel currentHold = null);
}

public class ChalkBag : InventoryItem
{
    public ChalkBag() { ItemName = "Магнезія"; }

    public static event Action OnChalkUsed;

    public override void ApplyEffect(ClimberModel climber, HoldModel currentHold = null)
    {
        climber.GripLevel = Math.Min(climber.GripLevel + 40f, 100f);
        OnChalkUsed?.Invoke();
    }
}

public class FingerTape : InventoryItem
{
    public FingerTape() { ItemName = "Спортивний пластир"; }

    public override void ApplyEffect(ClimberModel climber, HoldModel currentHold = null)
    {
        if (currentHold != null && currentHold.Type == HoldType.Crimp)
        {
            float savedStamina = (currentHold.StaminaDrainRate * 0.5f) * Time.deltaTime;
            climber.CurrentStamina = Mathf.Min(climber.CurrentStamina + savedStamina, climber.MaxStamina);
        }
    }
}