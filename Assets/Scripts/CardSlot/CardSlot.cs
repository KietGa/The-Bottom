using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CardSlot : MonoBehaviour
{
    [SerializeField] private Image cardImage;
    [SerializeField] private Image cardBG;
    [SerializeField] private TextMeshProUGUI cardNameText;
    [SerializeField] private TextMeshProUGUI cardEffectText;

    public void SetUp(Card card)
    {
        cardImage.sprite = card.sprite;
        cardNameText.text = card.cardName;
        cardEffectText.text = card.effect;

        switch (card.rarity)
        {
            case Rarity.C:
                cardBG.color = Color.gray;
                cardNameText.color = Color.gray;
                break;

            case Rarity.R:
                cardBG.color = Color.green;
                cardNameText.color = Color.green;
                break;

            case Rarity.SR:
                cardBG.color = Color.cyan;
                cardNameText.color = Color.cyan;
                break;

            case Rarity.E:
                cardBG.color = new Color(1, 0, 1, 1);
                cardNameText.color = new Color(1, 0, 1, 1);
                break;

            case Rarity.M:
                cardBG.color = Color.red;
                cardNameText.color = Color.red;
                break;

            case Rarity.L:
                cardBG.color = Color.yellow;
                cardNameText.color = Color.yellow;
                break;
        }
    }
}
