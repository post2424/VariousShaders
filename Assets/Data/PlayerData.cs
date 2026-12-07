using UnityEngine;

namespace Data.config
{
    [CreateAssetMenu(fileName = "", menuName = "config/Player", order = 0)]
    public class PlayerData : ScriptableObject
    {
        public float MaxHealth;
        public float horizontalSpeed;
        public float verticalSpeed;
        public PlayerState state;

    }
}
public enum PlayerState{
    Grounded,
    Swimming
}

