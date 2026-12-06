using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

namespace QuestFramework
{
    public class Q2FirstObj : QuestFramework
    {

        public StartQ2 questTwoScriptNPC;

        public bool isPlayerAtThePool = false;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            UIInteractPrompt.SetActive(false);
            questTargetPrompt.SetActive(false);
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

            if (questTwoScriptNPC.hasQuestBeenAccepted == true && hasQuestObjectiveBeenCompleted == false)
            {
                questTargetPrompt.SetActive(true);
            }

            if (hasQuestObjectiveBeenCompleted== true)
            {
                questTwoScriptNPC.questTargetPrompt.SetActive(true);
            }
        }

        private void OnEnable()
        {
            OnSpacePressedInteract.AddListener(questObjectiveCompleted);
        }

        private void OnDisable()
        {
            OnSpacePressedInteract.RemoveListener(questObjectiveCompleted);
        }

        private void questObjectiveCompleted()
        {
            if (hasQuestObjectiveBeenCompleted == false && questTwoScriptNPC.hasQuestBeenAccepted == true && isPlayerAtThePool == true)
            {
                dialogueText.text = "Ew this water is disguting, its full of rotten fruit *Digs around in the murkt water* AHA! Found it, lets go back quickly "; 
                hasQuestObjectiveBeenCompleted = true;
                questObejctiveText.text = "Rerurn to the guard with his missing name badge "; 

                dialogueBox.SetActive(true);
                UIInteractPrompt.SetActive(false);
                questTargetPrompt.SetActive(false);
            }

        }


        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.gameObject.CompareTag("Player") && questTwoScriptNPC.hasQuestBeenAccepted == true && hasQuestObjectiveBeenCompleted == false)
            {
                UIInteractPrompt.SetActive(true);
                questTargetPrompt.SetActive(false);
                isPlayerAtThePool = true;
                BoxesOff();
            }

            else if (collision.gameObject.CompareTag("Player"))
            {
                UIInteractPrompt.SetActive(false);
                questTargetPrompt.SetActive(false);
                isPlayerAtThePool = true;
            }
        }

        private void OnTriggerExit2D(Collider2D collision)
        {
            if (collision.gameObject.CompareTag("Player"))
            {
                UIInteractPrompt.SetActive(false);
                questTargetPrompt.SetActive(false);
                isPlayerAtThePool = false;
                BoxesOff();
            }

            if (collision.gameObject.CompareTag("Player") && questTwoScriptNPC.hasQuestBeenAccepted == true && hasQuestObjectiveBeenCompleted == false)
            {
                UIInteractPrompt.SetActive(false);
                questTargetPrompt.SetActive(true);
                isPlayerAtThePool = false;
                BoxesOff();
            }
        }
    }
}
