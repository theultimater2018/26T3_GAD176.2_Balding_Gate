using UnityEngine;
using System.Collections.Generic;
using NUnit.Framework.Internal.Commands;

/// <summary>
/// Script to load the customised character preset into gameplay scenes.
/// </summary>

namespace SAE.GAD176.BaldingGate.CharacterCustomiser
{
    public class CharacterLoader : MonoBehaviour
    {
        [SerializeField] private CharacterData savedData;

        [Header("Customiseable Options Animators")]
        [SerializeField] private Animator bodyAnimator;
        [SerializeField] private Animator torsoAnimator;
        [SerializeField] private Animator beltAnimator;
        [SerializeField] private Animator legsAnimator;
        [SerializeField] private Animator handsAnimator;
        [SerializeField] private Animator headAnimator;
        [SerializeField] private Animator shoesAnimator;

        private void Start()
        {
            ApplySavedAppearance();
            ApplySavedNameAndSkills();
        }

        private void ApplySavedAppearance()
        {
            if (savedData == null)
            {
                Debug.LogWarning("Character Data script is missing from Character Loader!!");
                return;
            }

                AssignController(bodyAnimator, savedData.bodyTypes, savedData.bodyTypeIndex);
                AssignController(torsoAnimator, savedData.torsoOptions, savedData.torsoIndex);
                AssignController(headAnimator, savedData.headOptions, savedData.headIndex);
                AssignController(legsAnimator, savedData.legOptions, savedData.legsIndex);
                AssignController(shoesAnimator, savedData.shoeOptions, savedData.shoeIndex);
                AssignController(handsAnimator, savedData.handsOptions, savedData.handsIndex);
                AssignController(beltAnimator, savedData.beltOptions, savedData.beltIndex);

            ApplyHexCodesToSprite(bodyAnimator, savedData.skinColourHex);
            ApplyHexCodesToSprite(torsoAnimator, savedData.torsoColourHex);
            ApplyHexCodesToSprite(headAnimator, savedData.headColourHex);
            ApplyHexCodesToSprite(shoesAnimator, savedData.shoesColourHex);
            ApplyHexCodesToSprite(legsAnimator, savedData.legsColourHex);
            ApplyHexCodesToSprite(handsAnimator, savedData.handsColourHex);
            ApplyHexCodesToSprite(beltAnimator, savedData.beltColourHex);
            
        }

        private void ApplySavedNameAndSkills()
        {
            if (savedData == null) return;

                // Set character object's name to inputted player name from customisation scene.
                gameObject.name = savedData.characterName;

            Debug.Log($"Spawned {savedData.characterName} | STR: {savedData.strength}. | HRD: {savedData.hardiness}. | RFX: {savedData.reflexes}. | GAB: {savedData.giftOfGab}. | INT: {savedData.intelligence}.");
        }

        private void AssignController(Animator selectAnimator, IReadOnlyList<RuntimeAnimatorController> controllers, int index)
        {
            if(selectAnimator == null || controllers == null || controllers.Count == 0)
            {
                Debug.LogWarning("AssignController function is either missing an animator, an animator controller or there are no customisation options in the list of animation controllers.");
                return;
            }

            int safeIndex = Mathf.Clamp(index, 0, controllers.Count - 1);
            selectAnimator.runtimeAnimatorController = controllers[safeIndex]; 
        }

        private void ApplyHexCodesToSprite(Animator selectAnimator, string hexCode)
        {
            if(selectAnimator == null || hexCode == null) return;

            if(ColorUtility.TryParseHtmlString(hexCode, out Color parsedColor) && selectAnimator.TryGetComponent(out SpriteRenderer spriteRenderer))
            {
                spriteRenderer.color = parsedColor;
            }
        }

    }

}
