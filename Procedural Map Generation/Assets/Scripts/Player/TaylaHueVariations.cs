using System;
using UnityEngine;

[Serializable]
public class TaylaHueVariation
{
    public TaylaHueMaterials materials;
    public RuntimeAnimatorController animatorController;

}

[Serializable]
public class TaylaHueMaterials
{
    public Material upPiece, skirt, legs, eyes;

}

[Serializable]
public class TaylaHueCollection
{
    public TaylaHueVariation magenta, cyan, yellow;
}