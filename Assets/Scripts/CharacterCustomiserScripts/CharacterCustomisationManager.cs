using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using RyanBH.Progression.Manager;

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
        [SerializeField] private Animator bodyAnimator;
        [SerializeField] private Animator torsoAnimator;
        [SerializeField] private Animator legsAnimator;
        [SerializeField] private Animator beltAnimator;
        [SerializeField] private Animator handsAnimator;
        [SerializeField] private Animator headAnimator;
        [SerializeField] private Animator shoeAnimator;

        [Header("Cosmetic Indexes")]
        private int bodyTypeIndex;
        private int torsoIndex;
        private int legIndex;
        private int shoeIndex;
        private int beltIndex;
        private int headIndex;
        private int handIndex;

        private List<string> colourPresets = new List<string>()
        {
            "#FFFFFF",
            "#000000",
            "#EE7EA0",
            "#7D8BE0",
            "#D20000",
            "#91CA57",
            "#7851A5",
            "#F7CE15",
            "#FD5E00",
            "#D8BBA9",
            "#C78D75",
            "#664D48"
        };
        
        private int skinColourIndex; 
        private int torsoColourIndex;
        private int legColourIndex;
        private int shoeColourIndex;
        private int beltColourIndex;
        private int headColourIndex;
        private int handColourIndex;

        [Header("Name and Skills")]
        [SerializeField] private TMP_InputField characterNameField;

        [SerializeField] private TextMeshProUGUI intText;
        [SerializeField] private TextMeshProUGUI strText;
        [SerializeField] private TextMeshProUGUI gabText;
        [SerializeField] private TextMeshProUGUI hrdText;
        [SerializeField] private TextMeshProUGUI rfxText;
        [SerializeField] private TextMeshProUGUI pointsRemainingText;

        [SerializeField] private TextMeshProUGUI skillDescriptions;

        [Header("Extra UI References")]
        [SerializeField] private TMP_InputField skinColourInput;
        [SerializeField] private TMP_InputField torsoColourInput;
        [SerializeField] private TMP_InputField legColourInput;
        [SerializeField] private TMP_InputField shoeColourInput;
        [SerializeField] private TMP_InputField beltColourInput;
        [SerializeField] private TMP_InputField handColourInput;
        [SerializeField] private TMP_InputField headColourInput;

        [SerializeField] private TextMeshProUGUI bodyIndexText;
        [SerializeField] private TextMeshProUGUI headIndexText;
        [SerializeField] private TextMeshProUGUI shoeIndexText;
        [SerializeField] private TextMeshProUGUI legsIndexText;
        [SerializeField] private TextMeshProUGUI handsIndexText;
        [SerializeField] private TextMeshProUGUI beltIndexText;
        [SerializeField] private TextMeshProUGUI torsoIndexText;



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

        public void UpdateStatsUI()
        {
            if (pointsRemainingText) pointsRemainingText.text = $"Skill Level Points Left: {savedData.statPointsToSpend}";
            if (strText) strText.text = savedData.strength.ToString();
            if (hrdText) hrdText.text = savedData.hardiness.ToString();
            if (rfxText) rfxText.text = savedData.reflexes.ToString();
            if (gabText) gabText.text = savedData.giftOfGab.ToString();
            if (intText) intText.text = savedData.intelligence.ToString();

            bodyIndexText.text = $"{bodyTypeIndex + 1} / {savedData.bodyTypes.Count}";
            torsoIndexText.text = $"{torsoIndex + 1} / {savedData.torsoOptions.Count}";
            shoeIndexText.text = $"{shoeIndex + 1} / {savedData.shoeOptions.Count}";
            beltIndexText.text = $"{beltIndex + 1} / {savedData.beltOptions.Count}";
            headIndexText.text = $"{headIndex + 1} / {savedData.headOptions.Count}";
            handsIndexText.text = $"{handIndex + 1} / {savedData.handsOptions.Count}";
            legsIndexText.text = $"{legIndex + 1} / {savedData.legOptions.Count}";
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
            Debug.Log("Button Clicked");
            Debug.Log($"Index: {bodyTypeIndex}| Animator: {bodyAnimator} | Current Cosmetic: {savedData.bodyTypes[bodyTypeIndex]}");
            bodyTypeIndex = Cycle(bodyTypeIndex + direction, savedData.bodyTypes.Count);
            SwapAnimatorController(bodyAnimator, savedData.bodyTypes[bodyTypeIndex]);

            savedData.bodyTypeIndex = bodyTypeIndex;
            bodyIndexText.text = $"{bodyTypeIndex + 1} / {savedData.bodyTypes.Count}";
        }
        public void CycleTorso(int direction)
        {
            Debug.Log($"Index: {torsoIndex}| Animator: {torsoAnimator} | Current Cosmetic: {savedData.torsoOptions[torsoIndex]}");
            torsoIndex = Cycle(torsoIndex + direction, savedData.torsoOptions.Count);
            SwapAnimatorController(torsoAnimator, savedData.torsoOptions[torsoIndex]);

            savedData.torsoIndex = torsoIndex;
            torsoIndexText.text = $"{torsoIndex + 1} / {savedData.torsoOptions.Count}";
        }
        public void CycleBelts(int direction)
        {
            Debug.Log($"Index: {beltIndex}| Animator: {beltAnimator} | Current Cosmetic: {savedData.beltOptions[beltIndex]}");
            beltIndex = Cycle(beltIndex + direction, savedData.beltOptions.Count);
            SwapAnimatorController(beltAnimator, savedData.beltOptions[beltIndex]);

            savedData.beltIndex = beltIndex;
            beltIndexText.text = $"{beltIndex + 1} / {savedData.beltOptions.Count}";
        }
        public void CycleShoes(int direction)
        {
            Debug.Log($"Index: {shoeIndex}| Animator: {shoeAnimator} | Current Cosmetic: {savedData.shoeOptions[shoeIndex]}");
            shoeIndex = Cycle(shoeIndex + direction, savedData.shoeOptions.Count);
            SwapAnimatorController(shoeAnimator, savedData.shoeOptions[shoeIndex]);

            savedData.shoeIndex = shoeIndex;
            shoeIndexText.text = $"{shoeIndex + 1} / {savedData.shoeOptions.Count}";
        }
        public void CycleHeads(int direction)
        {
            Debug.Log($"Index: {headIndex}| Animator: {headAnimator} | Current Cosmetic: {savedData.headOptions[headIndex]}");
            headIndex = Cycle(headIndex + direction, savedData.headOptions.Count);
            SwapAnimatorController(headAnimator, savedData.headOptions[headIndex]);

            savedData.headIndex = headIndex;
            headIndexText.text = $"{headIndex + 1} / {savedData.headOptions.Count}";
        }
        public void CycleLegs(int direction)
        {
            Debug.Log($"Index: {legIndex}| Animator: {legsAnimator} | Current Cosmetic: {savedData.legOptions[legIndex]}");
            legIndex = Cycle(legIndex + direction, savedData.legOptions.Count);
            SwapAnimatorController(legsAnimator, savedData.legOptions[legIndex]);

            savedData.legsIndex = legIndex;
            legsIndexText.text = $"{legIndex + 1} / {savedData.legOptions.Count}";
        }
        public void CycleHands(int direction)
        {
            Debug.Log($"Index: {handIndex}| Animator: {handsAnimator} | Current Cosmetic: {savedData.handsOptions[handIndex]}");
            handIndex = Cycle(handIndex + direction, savedData.handsOptions.Count);
            SwapAnimatorController(handsAnimator, savedData.handsOptions[handIndex]);

            savedData.handsIndex = handIndex;
            handsIndexText.text = $"{handIndex + 1} / {savedData.handsOptions.Count}";
        }

        private void SwapAnimatorController(Animator targetAnimator, RuntimeAnimatorController newController)
        {
            if (targetAnimator == null || newController == null) return;

            // Check if it is possible to sync cosmetic animations with the animation of the body
            bool syncsWithBody = bodyAnimator != null && bodyAnimator.runtimeAnimatorController != null && targetAnimator != bodyAnimator;

            // Grab the body's current animation state as well as its exact playback progress.
            AnimatorStateInfo stateInfo = default;
            if (syncsWithBody)
            {
                stateInfo = bodyAnimator.GetCurrentAnimatorStateInfo(0);
            }
            
            targetAnimator.runtimeAnimatorController = newController;

            // Force a newly swapped part to jump to the exact frame as the body, to prevent desync between customisation parts in animation.
            targetAnimator.Rebind();

            if(syncsWithBody && targetAnimator.HasState(0, stateInfo.fullPathHash))
            {
                targetAnimator.Play(stateInfo.fullPathHash, 0, stateInfo.normalizedTime);
            }

            // Force animator to render new sprite immediately on this frame.
            targetAnimator.Update(0f);
            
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

        #region Set HEX Colours Via InputField
        public void SetSkinColourHex(string hexCode)
        {
            if(TryApplyHexColour(bodyAnimator, hexCode, out string validHex))
            {
                savedData.skinColourHex = validHex;
            }
        }
        public void SetTorsoColourHex(string hexCode)
        {
            if(TryApplyHexColour(torsoAnimator, hexCode, out string validHex))
            {
                savedData.torsoColourHex = validHex;
            }
        }
        public void SetBeltColourHex(string hexCode)
        {
            if(TryApplyHexColour(beltAnimator, hexCode, out string validHex))
            {
                savedData.beltColourHex = validHex;
            }
        }
        public void SetLegsColourHex(string hexCode)
        {
            if(TryApplyHexColour(legsAnimator, hexCode, out string validHex))
            {
                savedData.legsColourHex = validHex;
            }
        }
        public void SetHandsColourHex(string hexCode)
        {
            if(TryApplyHexColour(handsAnimator, hexCode, out string validHex))
            {
                savedData.handsColourHex = validHex;
            }
        }
        public void SetHeadColourHex(string hexCode)
        {
            if(TryApplyHexColour(headAnimator, hexCode, out string validHex))
            {
                savedData.headColourHex = validHex;
            }
        }
        public void SetShoesColourHex(string hexCode)
        {
            if(TryApplyHexColour(shoeAnimator, hexCode, out string validHex))
            {
                savedData.shoesColourHex = validHex;
            }
        }


        #endregion

        #region Cycle Through Preset List of HEX Codes

        public void CycleSkintoneColour(int direction)
        {
            if (savedData.skinColourHex == null || savedData.skinColourHex.Length == 0) return;

            skinColourIndex = Cycle(skinColourIndex + direction, colourPresets.Count);
            string nextHexCode = colourPresets[skinColourIndex];

            SetSkinColourHex(nextHexCode);

            // Syncs text in Input field with preset swatch HEX codes if cycled through with < and > buttons.
            if(skinColourInput!= null)
            {
                skinColourInput.text = savedData.skinColourHex;
            }
        }
        public void CycleHeadColour(int direction)
        {
            if (savedData.headColourHex == null || savedData.headColourHex.Length == 0) return;

            headColourIndex = Cycle(headColourIndex + direction, colourPresets.Count);
            string nextHexCode = colourPresets[headColourIndex];

            SetHeadColourHex(nextHexCode);

            if(headColourInput!= null)
            {
                headColourInput.text = savedData.headColourHex;
            }
        }
        public void CycleHandsColour(int direction)
        {
            if (savedData.handsColourHex == null || savedData.handsColourHex.Length == 0) return;

            handColourIndex = Cycle(handColourIndex + direction, colourPresets.Count);
            string nextHexCode = colourPresets[handColourIndex];

            SetHandsColourHex(nextHexCode);

            if(handColourInput!= null)
            {
                handColourInput.text = savedData.handsColourHex;
            }
        }
        public void CycleLegsColour(int direction)
        {
            if (savedData.legsColourHex == null || savedData.legsColourHex.Length == 0) return;

            legColourIndex = Cycle(legColourIndex + direction, colourPresets.Count);
            string nextHexCode = colourPresets[legColourIndex];

            SetLegsColourHex(nextHexCode);

            if(legColourInput!= null)
            {
                legColourInput.text = savedData.legsColourHex;
            }
        }
        public void CycleBeltColour(int direction)
        {
            if (savedData.beltColourHex == null || savedData.beltColourHex.Length == 0) return;

            beltColourIndex = Cycle(beltColourIndex + direction, colourPresets.Count);
            string nextHexCode = colourPresets[beltColourIndex];

            SetBeltColourHex(nextHexCode);

            if(beltColourInput!= null)
            {
                beltColourInput.text = savedData.beltColourHex;
            }
        }
        public void CycleTorsoColour(int direction)
        {
            if (savedData.torsoColourHex == null || savedData.torsoColourHex.Length == 0) return;

            torsoColourIndex = Cycle(torsoColourIndex + direction, colourPresets.Count);
            string nextHexCode = colourPresets[torsoColourIndex];

            SetTorsoColourHex(nextHexCode);

            if(torsoColourInput!= null)
            {
                torsoColourInput.text = savedData.torsoColourHex;
            }
        }
        public void CycleShoeColour(int direction)
        {
            if (savedData.torsoColourHex == null || savedData.shoesColourHex.Length == 0) return;

            shoeColourIndex = Cycle(shoeColourIndex + direction, colourPresets.Count);
            string nextHexCode = colourPresets[shoeColourIndex];

            SetShoesColourHex(nextHexCode);

            if(shoeColourInput!= null)
            {
                shoeColourInput.text = savedData.shoesColourHex;
            }
        }

        #endregion

        #endregion

        public void ConfirmAndBeginGame(string gameSceneName)
        {
            // Save name from input field in the instance the player does not press Enter.
            if(characterNameField != null)
            {
                SetCharacterName(characterNameField.text);
            }
            
            // Save character data so it is not lost on closing the game.
            string json = JsonUtility.ToJson(savedData);
            PlayerPrefs.SetString("SavedCharacterJSON", json);
            PlayerPrefs.Save();

            EventsProgression.onCustomizeComplete?.Invoke(0, savedData.hardiness);
            EventsProgression.onCustomizeComplete?.Invoke(1, savedData.intelligence);
            EventsProgression.onCustomizeComplete?.Invoke(2, savedData.strength);
            EventsProgression.onCustomizeComplete?.Invoke(3, savedData.hardiness);
            EventsProgression.onCustomizeComplete?.Invoke(4, savedData.giftOfGab);
            EventsProgression.onCustomizeComplete?.Invoke(5, savedData.intelligence);
            EventsProgression.onCustomizeComplete?.Invoke(6, savedData.reflexes);

            // Can rename the scene string when branches are merged
            Debug.Log("Loading into gameplay scene...");
            SceneManager.LoadScene("Main Level");
            
        }
    }
}



   

