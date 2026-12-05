using RyanBH.Progression.Manager;
using UnityEngine;
using UnityEngine.InputSystem;
using RyanBH.Progression.Stats;

namespace QuestFramework
{
    public class StartQ2 : QuestFramework
    {

        public StartQuestOne startQuestOneScript;
        public bool isQuestTwoOver = false; // Checks if the second quest is over, used to start the third quest

        public GameObject questTitleBox; // Unchecked Quest Title Box
        public GameObject completedQuestTitleBox; // Checked Quest Title Box

        public bool speech2finished;

        public Q2FirstObj Q2FirstObjScript;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            completedQuestTitleBox.SetActive(false);
            questTargetPrompt.SetActive(false);
            UIInteractPrompt.SetActive(false);
            speech2finished = false;

            if (startQuestOneScript.isQuestOneOver == true)
            {
                questTargetPrompt.SetActive(true);
            }
        }

        // Update is called once per frame
        void Update()
        {
            if (Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                if (OnSpacePressedInteract != null)
                {
                    OnSpacePressedInteract.Invoke();

                }
            }

            if (hasQuestBeenAccepted == true && Q2FirstObjScript.hasQuestObjectiveBeenCompleted == true && startQuestOneScript.isQuestOneOver == false && isQuestTwoOver == false)
            {
                questTargetPrompt.SetActive(true);
            }
        }

        private void QuestAccepted() // Accepts the quest when the player finishes the dialogue with the quest giver, and sets the quest objective text to the first quest objective
        {

            if (isPlayerTalkingToQuestGiver == true && hasQuestBeenAccepted == false && startQuestOneScript.isQuestOneOver == true)
            {
                hasQuestBeenAccepted = true;

                dialogueText.text = "Now, if you want to meet with the king you need to do a VERY important, SECRECT, special mission "; 

                BoxesOn();
                questTargetPrompt.SetActive(true);
                speech2finished = true;
            }

            else if (speech2finished == true && isPlayerTalkingToQuestGiver == true && startQuestOneScript.isQuestOneOver == true && isQuestTwoOver == false)
            {
                dialogueText.text = "...Find my missing name badge, i think it fell in the murky pool downstairs "; 

                BoxesOn();
            }

            if (isPlayerTalkingToQuestGiver == true && hasQuestBeenAccepted == true && startQuestOneScript.isQuestOneOver == true && isQuestTwoOver == false)
            {
                questObejctiveText.text = "Find the guards missing name badge. It should be in the pool, south west of his location "; 

                BoxesOn();
                questTargetPrompt.SetActive(false);
            }
        }

        private void QuestOnebeenHandedIn()
        {
            if (isPlayerTalkingToQuestGiver == true && Q2FirstObjScript.hasQuestObjectiveBeenCompleted == true && hasQuestOnebeenHandedIn == false)
            {
                questTargetPrompt.SetActive(false);
                dialogueText.text = "You Found it! Ha! They cant put me on overnights anymore, time for steve to do the graveyard shifts "; 

                BoxesOn();
                completedQuestTitleBox.SetActive(true);
                questTitleBox.SetActive(false);
                isQuestTwoOver = true;
                hasQuestOnebeenHandedIn = true;
                questTargetPrompt.SetActive(false);
                EventsProgression.onQuestComplete?.Invoke(20);
            }
        }

        private void OnCollisionEnter2D(Collision2D collision) // Created the prompts for the player to know its an interactable object, and sets the bool for the player talking to the quest giver to true
        {

            if (collision.gameObject.CompareTag("Player"))
            {
                UIInteractPrompt.SetActive(true);

                isPlayerTalkingToQuestGiver = true;
            }
        }

        private void OnCollisionExit2D(Collision2D collision) // Removes the prompts for the player to know its an interactable object when the player leaves the area, and sets the bool for the player talking to the quest giver to false to turn off those interactions 
        {

            if (collision.gameObject.CompareTag("Player"))
            {
                UIInteractPrompt.SetActive(false);

                BoxesOff();

                isPlayerTalkingToQuestGiver = false;
            }
        }


        public void OnEnable()
        {
            OnSpacePressedInteract.AddListener(QuestAccepted);
            OnSpacePressedInteract.AddListener(QuestOnebeenHandedIn);

        }

        public void OnDisable()
        {
            OnSpacePressedInteract.RemoveListener(QuestAccepted);
            OnSpacePressedInteract.RemoveListener(QuestOnebeenHandedIn);
        }
    }
}