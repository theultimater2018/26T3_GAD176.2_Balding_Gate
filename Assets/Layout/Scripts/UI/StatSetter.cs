using System.Runtime.InteropServices;
using TMPro;
using UnityEditor.Overlays;
using UnityEngine;
using RyanBH.Progression.Stats;
using RyanBH.Progression.LevelBar;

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

        [SerializeField] private Stat intell;
        [SerializeField] private Stat str;
        [SerializeField] private Stat hard;
        [SerializeField] private Stat gab;
        [SerializeField] private Stat reflex;

        [SerializeField] private PlayerLevelBar levelBar;

        [SerializeField] private TextMeshProUGUI levelBarText;

        public TextMeshProUGUI characterNameField;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            SetStats();
            SetCharacterName();
        }

        // Update is called once per frame
        void Update()
        {
            SetStats();
            SetCharacterName();

            levelBarText.text = "Level: "+ levelBar.GetLevel().ToString() + " XP: " + levelBar.GetXpAmount().ToString() + "/" + levelBar.GetXpThreshold().ToString();
        }

        public void SetStats()
        {
            intText.text = intell.GetCurrentValue().ToString();
            intText.text = str.GetCurrentValue().ToString();
            intText.text = hard.GetCurrentValue().ToString();
            intText.text = gab.GetCurrentValue().ToString();
            intText.text = reflex.GetCurrentValue().ToString();
           
        }

        public void SetCharacterName()
        {
            characterNameField.text = characterData.characterName;
        }
    }
}
