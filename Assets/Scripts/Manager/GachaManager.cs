using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GachaManager : MonoBehaviour
{
    public static GachaManager GInstance {  get; private set; }
    [SerializeField] private Button gachaBtn;
    [SerializeField] private GameObject gachaScreen;
    [SerializeField] private Card[] cards;

    [SerializeField] private Image cardImage;
    [SerializeField] private Image cardBG;
    [SerializeField] private TextMeshProUGUI cardNameText;
    [SerializeField] private TextMeshProUGUI cardEffectText;
    [SerializeField] private Transform collectionContent;

    private void Awake()
    {
        GInstance = this;
    }

    private void Start()
    {
        gachaBtn.onClick.AddListener(() =>
        {
            gachaScreen.SetActive(true);
            Card card = cards[Random.Range(0, cards.Length)];
            Instantiate(Resources.Load<CardSlot>("CardSlot"), collectionContent).SetUp(card);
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
        });
    }
}
