using System;
using UnityEngine;

[Serializable]
public class UiHueVariation
{
    public Color color;
    public Sprite weapon, itemSlots, screenRect;
}

[Serializable]
public class UiHueCollections
{
    public UiHueVariation magenta, cyan, yellow;
}