using System.Runtime.InteropServices;
using TMPro;
using UnityEditor.Overlays;
using UnityEngine;

namespace SAE.GAD176.BaldingGate.CharacterCustomiser
{
    public class StatSetter : MonoBehaviour
    {

        public CharacterData characterData;

        [SerializeField] private TextMeshProUGUI intText;
        [SerializeField] private TextMeshProUGUI strText;
        [SerializeField] private TextMeshProUGUI gabText;
        [SerializeField] private TextMeshProUGUI hrdText;
        [SerializeField] private TextMeshProUGUI rfxText;

        public TextMeshProUGUI characterNameField;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {

        }

        // Update is called once per frame
        void Update()
        {
            SetStats();
            SetCharacterName();
        }

        public void SetStats()
        {
            intText.text = characterData.intelligence.ToString();
            strText.text = characterData.strength.ToString();
            gabText.text = characterData.giftOfGab.ToString();
            hrdText.text = characterData.hardiness.ToString();
            rfxText.text = characterData.reflexes.ToString();
        }

        public void SetCharacterName()
        {
            characterNameField.text = characterData.characterName;
        }
    }
}
