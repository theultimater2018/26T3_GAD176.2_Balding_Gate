using UnityEngine;
using System;

namespace RyanBH.Progression.Manager
{
    public class EventsProgression
    {
        /// <summary> Invoke for when the player completes a quest. The int is the amount of XP you want the player to gain </summary>
        public static Action<int> onQuestComplete;
        /// <summary> Invoke for when the player completes customization. 
        /// The first int is the index of the stat you want to assign to. 
        /// The second int is the amount you want to assign it to. </summary>
        public static Action<int, int> onCustomizeComplete;
    }
}
