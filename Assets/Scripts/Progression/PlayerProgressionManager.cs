using RyanBH.Progression.Stats;
using UnityEngine;


namespace RyanBH.Progression.Manager
{
    /// <summary>
    /// Manages the interaction between the player's stats and the player's level.
    /// </summary>
    public class PlayerProgressionManager : MonoBehaviour
    {
        /// <summary> This is the player's level bar. </summary>
        [SerializeField] private LevelBar.PlayerLevelBar levelMeter;
        /// <summary> This array holds all the stats you want to use. </summary>
        [SerializeField] private Stat[] statsList;


        /// <summary> Checks the stat if it is a Resource stat and fully restores it if it is. </summary>
        /// <param name="statIndexToCheck"> Index of the stat you want to check from the statsList.</param>
        private void FullyRestoreIfResource(int statIndexToCheck)
        {
            if (statsList[statIndexToCheck] is ResourceStat)
            {
                ResourceStat resource;
                resource = (ResourceStat)statsList[statIndexToCheck];
                resource.FullyRestoreResource();
            }
        }
        
        /// <summary> Calculates all stats at the current level. </summary>
        private void CalculateAllStats()
        {
            // This for loop goes through each stat in the list (including resources) and calculates them at that certain level
            for (int i = 0; i < statsList.Length; i++)
            {
                statsList[i].CalculateCurrentValue(levelMeter.GetLevel());
                FullyRestoreIfResource(i);
            }
        }

        /// <summary> Assigns the AssignValue to the stat of that index. </summary>
        /// <param name="statIndex"> Index of the stat you want to assign the value of</param>
        /// <param name="valueAssigned"> value</param>
        private void AssignValueToStat(int statIndex, int valueAssigned)
        {
            statsList[statIndex].AssignValue(valueAssigned);
            Debug.Log(valueAssigned + " was assigned to " + statsList[statIndex].GetStatName());
            statsList[statIndex].CalculateBaseValue();
            statsList[statIndex].CalculateCurrentValue(levelMeter.GetLevel());
            FullyRestoreIfResource(statIndex);
        }

        /// <summary> Call this to gain experience and level up if possible.</summary>
        private void GainExperienceAndLevelUp(int amountOfExperienceGained)
        {
            levelMeter.GainExperience(amountOfExperienceGained);
            if (levelMeter.LevelUpCheck())
            {
                CalculateAllStats();
            }
        }

        #region OnEnable & OnDisable
        private void OnEnable()
        {
            EventsProgression.onQuestComplete += GainExperienceAndLevelUp;
            EventsProgression.onCustomizeComplete += AssignValueToStat;
        }

        private void OnDisable()
        {
            EventsProgression.onQuestComplete -= GainExperienceAndLevelUp;
            EventsProgression.onCustomizeComplete -= AssignValueToStat;
        }

        #endregion

        #region Unity Functions

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        private void Start()
        {
            levelMeter.ResetLevelUpBar(30);
        }

        #endregion
    }
}
