using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Stores the index values of every chosen character customiser option.
/// </summary>

namespace SAE.GAD176.BaldingGate.CharacterCustomiser
{
    [CreateAssetMenu(fileName = "CharacterData", menuName = "Scriptable Objects/CharacterData")]
    [System.Serializable]
    public class CharacterData : ScriptableObject
    {
        [Header("Character Identity")]
        public string characterName = "Vat"; // reverse Tav. Figured it was appropriate for our bootleg Baldur's Gate theme we got going on, lmao.

        [Header("Cosmetic Animator Controllers")]
        public List<RuntimeAnimatorController> bodyTypes;
        public List<RuntimeAnimatorController> torsoOptions;
        public List<RuntimeAnimatorController> legOptions;
        public List<RuntimeAnimatorController> shoeOptions;
        public List<RuntimeAnimatorController> beltOptions;
        public List<RuntimeAnimatorController> handsOptions;
        public List<RuntimeAnimatorController> headOptions;

        [Header("Appearance Index Variables")]
        public int bodyTypeIndex;
        public int torsoIndex;
        public int handsIndex;
        public int legsIndex;
        public int headIndex;
        public int beltIndex;
        public int shoeIndex;

        [Header("Stored HEX Codes for Customisation Colours Chosen")]
        private string skinColour = "#FFFFFF";
        private string headColour = "#FFFFFF";
        private string legsColour = "#FFFFFF";
        private string shoesColour = "#FFFFFF";
        private string beltColour = "#FFFFFF";
        private string handsColour = "#FFFFFF";
        private string torsoColour = "#FFFFFF";

        public string skinColourHex { get => skinColour; set => skinColour = value; }
        public string headColourHex { get => headColour; set => headColour = value; }
        public string torsoColourHex { get => torsoColour; set => torsoColour = value; }
        public string legsColourHex { get => legsColour; set => legsColour = value; }
        public string beltColourHex { get => beltColour; set => beltColour = value; }
        public string handsColourHex { get => handsColour; set => handsColour = value; }
        public string shoesColourHex { get => shoesColour; set => shoesColour = value; }


        [Header("Character Stats")]
        public int strength = 1;
        public int hardiness = 1;
        public int reflexes = 1;
        public int giftOfGab = 1;
        public int intelligence = 1;

        public int statPointsToSpend = 10;


    }

}
