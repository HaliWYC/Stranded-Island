using UnityEngine;

namespace Character
{
    public class CharacterData
    {
        public string Name;
        public Sprite CharacterIcon;
        
        [Header("States")]
        public int currentHealth;
        public int maxHealth;
        public int currentHunger;
        public int maxHunger;
        public int currentVigor;
        public int maxVigor;
        public int currentInnerInjury;
        public int maxInnerInjury;
        public int currentExternalInjury;
        public int maxExternalInjury;
        public int currentSleep;
        public int maxSleep;
    }
}