using UnityEngine;

public abstract class BaseStatusEffect : ScriptableObject
{
    public string effectName = "Effect";
    public float duration = 5f;
    public Color buffColor = Color.white;
}
