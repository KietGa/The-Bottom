using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Card", menuName = "Scriptable/Card")]
public class Card : ScriptableObject
{
    public Sprite sprite;
    public string cardName;
    public string effect;
    public Rarity rarity;
}
