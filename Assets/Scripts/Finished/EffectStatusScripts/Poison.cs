using UnityEngine;

[CreateAssetMenu(fileName = "Poison", menuName = "Status Effects/Poison")]
public class Poison : BaseStatusEffect
{
    public float damagePerTick = 5f;
    public float tickInterval = 0.5f;
}
