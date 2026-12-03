using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using TMPro;

[CreateAssetMenu(fileName = "Fish", menuName = "ScriptableObjects/FishSO", order = 100)]
public class FishSO : ScriptableObject
{
    // FishType is the only thing that`s given when catching it
    [SerializeField] private FishType _type;
    [SerializeField] private Sprite _sprite;
    [SerializeField] private SizeCategory _sizeCategory;
    [SerializeField] private Rarity _rarity;
    [SerializeField] public int rodLevel;

    public string _name;
    // with this information, it will fill in the size via rng and calculate the selling price#
    private int _size;
    private float _price;

    // für woanders dann, nur als erinnerung. vllt was wie fishcreator oder fishspawner
    private void OnCreate()
    {
        // rng für size
        // hier preisberechnung aus size und string, siehe GDD
    }

    private enum FishType
    {
        Sardinchen,
        Qualen,
        Küsschen,
        BigFish,
        WeirdFish,
        WelsWelsWels,
        EneRochen
    }

    private enum SizeCategory
    {
        S, M, L, XL
    }

    private enum Rarity
    {
        Common,
        Uncommon,
        Rare,
        Epic,
        Legendary,
        Mythic
    }
}
