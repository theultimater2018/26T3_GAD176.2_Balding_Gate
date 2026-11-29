using NUnit.Framework;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UIElements;

///<summary>
/// Script for customising cosmetic options and their hex colours, as well as character name and skills.
/// </summary>

namespace SAE.GAD176.BaldingGate.CharacterCustomiser
{
    [System.Serializable]
    public class CharacterCustomisationManager : MonoBehaviour
    {
        #region Variables

        [SerializeField] private CharacterData savedData;

        [Header("Cosmetic Animators")]
        private Animator bodyAnimator;
        private Animator torsoAnimator;
        private Animator legsAnimator;
        private Animator beltAnimator;
        private Animator handsAnimator;
        private Animator headAnimator;
        private Animator shoeAnimator;

        [Header("Cosmetic Indexes")]
        private int bodyTypeIndex;
        private int torsoIndex;
        private int legIndex;
        private int shoeIndex;
        private int beltIndex;
        private int headIndex;
        private int handIndex;

        [Header("Name and Skills")]
        [SerializeField] private TMP_InputField characterNameField;

        [SerializeField] private TextMeshProUGUI intText;
        [SerializeField] private TextMeshProUGUI strText;
        [SerializeField] private TextMeshProUGUI gabText;
        [SerializeField] private TextMeshProUGUI hrdText;
        [SerializeField] private TextMeshProUGUI rfxText;
        [SerializeField] private TextMeshProUGUI pointsRemainingText;

        [SerializeField] private TextMeshProUGUI skillDescriptions;

        private const int minimumSkillLvl = 1; // prevents all skill level values from going below 1 and keeps the minimum at 1 at all times.      

        #endregion

        #region Name and Skills Functions
        private void Start()
        {

            if (characterNameField != null)
            {
                characterNameField.text = savedData.characterName;
                characterNameField.onValueChanged.AddListener(SetCharacterName);
            }

            UpdateStatsUI();
        }
        public void FindAllUIRefs()
        {
            GameObject description = GameObject.Find("SkillDescriptions");
            if (description != null)
            {
                skillDescriptions = description.GetComponent<TextMeshProUGUI>();
            }
            GameObject INT = GameObject.Find("Intelligence");
            if (INT != null)
            {
                intText = INT.GetComponent<TextMeshProUGUI>();
            }
            GameObject STR = GameObject.Find("Strength");
            if (STR != null)
            {
                strText = STR.GetComponent<TextMeshProUGUI>();
            }
            GameObject GAB = GameObject.Find("Gift Of Gab");
            if (GAB != null)
            {
                gabText = GAB.GetComponent<TextMeshProUGUI>();
            }
            GameObject HRD = GameObject.Find("Hardiness");
            if (HRD != null)
            {
                hrdText = HRD.GetComponent<TextMeshProUGUI>();
            }
            GameObject RFX = GameObject.Find("Reflexes");
            if (RFX != null)
            {
                rfxText = RFX.GetComponent<TextMeshProUGUI>();
            }
        }

        private void TryModifyStat(ref int stat, int amount)
        {
            if (amount > 0 && savedData.statPointsToSpend >= amount)
            {
                stat += amount;
                savedData.statPointsToSpend -= amount;
            }
            else if (amount < 0 && stat + amount >= minimumSkillLvl)
            {
                stat += amount;
                savedData.statPointsToSpend -= amount;
            }

            UpdateStatsUI();
        }

        // Assign below functions by + with amount += 1, and - with amount -= 1.
        public void ModifyStrength(int amount) => TryModifyStat(ref savedData.strength, amount);
        public void ModifyHardiness(int amount) => TryModifyStat(ref savedData.hardiness, amount);
        public void ModifyReflexes(int amount) => TryModifyStat(ref savedData.reflexes, amount);
        public void ModifyGiftOfGab(int amount) => TryModifyStat(ref savedData.giftOfGab, amount);
        public void ModifyIntelligence(int amount) => TryModifyStat(ref savedData.intelligence, amount);

        private void UpdateStatsUI()
        {
            if (pointsRemainingText) pointsRemainingText.text = $"Skill Level Points Left: {savedData.statPointsToSpend}";
            if (strText) strText.text = savedData.strength.ToString();
            if (hrdText) hrdText.text = savedData.hardiness.ToString();
            if (rfxText) rfxText.text = savedData.reflexes.ToString();
            if (gabText) gabText.text = savedData.giftOfGab.ToString();
            if (intText) intText.text = savedData.intelligence.ToString();
        }

        public void SetCharacterName(string characterName)
        {
            // Set a default character name if the player leaves the name input field space empty.
            savedData.characterName = string.IsNullOrWhiteSpace(characterName) ? "Vat" : characterName.Trim();
        }
        #endregion

        #region Cycle Options Functions
        public void CycleBodyTypes(int direction)
        {
            bodyTypeIndex = Cycle(bodyTypeIndex + direction, savedData.bodyTypes.Count);
            SwapAnimatorController(bodyAnimator, savedData.bodyTypes[bodyTypeIndex]);
        }
        public void CycleTorso(int direction)
        {
            torsoIndex = Cycle(torsoIndex + direction, savedData.torsoOptions.Count);
            SwapAnimatorController(torsoAnimator, savedData.torsoOptions[torsoIndex]);
        }
        public void CycleBelts(int direction)
        {
            beltIndex = Cycle(beltIndex + direction, savedData.beltOptions.Count);
            SwapAnimatorController(beltAnimator, savedData.beltOptions[beltIndex]);
        }
        public void CycleShoes(int direction)
        {
            shoeIndex = Cycle(shoeIndex + direction, savedData.shoeOptions.Count);
            SwapAnimatorController(shoeAnimator, savedData.shoeOptions[shoeIndex]);
        }
        public void CycleHeads(int direction)
        {
            headIndex = Cycle(headIndex + direction, savedData.headOptions.Count);
            SwapAnimatorController(headAnimator, savedData.headOptions[headIndex]);
        }
        public void CycleLegs(int direction)
        {
            legIndex = Cycle(legIndex + direction, savedData.legOptions.Count);
            SwapAnimatorController(bodyAnimator, savedData.legOptions[legIndex]);
        }
        public void CycleHands(int direction)
        {
            handIndex = Cycle(handIndex + direction, savedData.handsOptions.Count);
            SwapAnimatorController(handsAnimator, savedData.handsOptions[handIndex]);
        }


        private void SwapAnimatorController(Animator targetAnimator, RuntimeAnimatorController newController)
        {
            if (targetAnimator == null || newController == null) return;

            // Grab the body's current animation state as well as its exact playback progress.
            AnimatorStateInfo stateInfo = bodyAnimator.GetCurrentAnimatorStateInfo(0);

            targetAnimator.runtimeAnimatorController = newController;

            // Force a newly swapped part to jump to the exact frame as the body, to prevent desync between customisation parts in animation.
            targetAnimator.Play(stateInfo.fullPathHash, 0, stateInfo.normalizedTime);
        }

        private void ApplyAll() // Save options and apply saved index numbers for SavedCharacterData script.
        {
            if (savedData.bodyTypes.Count > 0) SwapAnimatorController(bodyAnimator, savedData.bodyTypes[bodyTypeIndex]);
            if (savedData.torsoOptions.Count > 0) SwapAnimatorController(torsoAnimator, savedData.torsoOptions[torsoIndex]);
            if (savedData.beltOptions.Count > 0) SwapAnimatorController(beltAnimator, savedData.beltOptions[beltIndex]);
            if (savedData.legOptions.Count > 0) SwapAnimatorController(legsAnimator, savedData.legOptions[legIndex]);
            if (savedData.handsOptions.Count > 0) SwapAnimatorController(handsAnimator, savedData.handsOptions[handIndex]);
            if (savedData.shoeOptions.Count > 0) SwapAnimatorController(shoeAnimator, savedData.shoeOptions[shoeIndex]);
            if (savedData.headOptions.Count > 0) SwapAnimatorController(headAnimator, savedData.headOptions[headIndex]);
        }

        // Equation to cycle through options back and forth without crashing/errors
        private int Cycle(int index, int count) => (index % count + count) % count;

        #endregion

        #region HEX Colouring Functions

        // Wire to UI color swatch buttons (pass a hex string like "#3498DB" in OnClick)
        // Or wire to a TMP_InputField's OnEndEdit event so players can type custom hex codes.

        // Check that there is a # before the inputted hex value before confirming it and applying the colour over the sprite.
        private bool TryApplyHexColour(Animator targetOption, string hexInput, out string hexOutput)
        {
            hexOutput = hexInput.Trim();
            if (!hexOutput.StartsWith("#"))
            {
                hexOutput = "#" + hexOutput;
            }

            if(ColorUtility.TryParseHtmlString(hexOutput, out Color parsedColour))
            {
                if(targetOption != null && targetOption.TryGetComponent(out SpriteRenderer spriteRenderer))
                {
                    spriteRenderer.color = parsedColour;
                    return true;
                }
            }

            Debug.LogWarning($"Invalid HEX colour input: {hexInput}");
            return false;
        }

        private void SetSkinColourHex(string hexCode)
        {
            if(TryApplyHexColour(bodyAnimator, hexCode, out string validHex))
            {
                savedData.skinColourHex = validHex;
            }
        }
        private void SetTorsoColourHex(string hexCode)
        {
            if(TryApplyHexColour(torsoAnimator, hexCode, out string validHex))
            {
                savedData.torsoColourHex = validHex;
            }
        }
        private void SetBeltColourHex(string hexCode)
        {
            if(TryApplyHexColour(beltAnimator, hexCode, out string validHex))
            {
                savedData.beltColourHex = validHex;
            }
        }
        private void SetLegsColourHex(string hexCode)
        {
            if(TryApplyHexColour(legsAnimator, hexCode, out string validHex))
            {
                savedData.legsColourHex = validHex;
            }
        }
        private void SetHandsColourHex(string hexCode)
        {
            if(TryApplyHexColour(handsAnimator, hexCode, out string validHex))
            {
                savedData.handsColourHex = validHex;
            }
        }
        private void SetHeadColourHex(string hexCode)
        {
            if(TryApplyHexColour(headAnimator, hexCode, out string validHex))
            {
                savedData.headColourHex = validHex;
            }
        }
        private void SetShoesColourHex(string hexCode)
        {
            if(TryApplyHexColour(shoeAnimator, hexCode, out string validHex))
            {
                savedData.shoesColourHex = validHex;
            }
        }

        #endregion
    }
}


   

