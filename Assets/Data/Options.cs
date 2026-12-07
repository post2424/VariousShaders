using UnityEngine;

namespace Data
{
    [CreateAssetMenu(fileName = "Options", menuName = "config/Options", order = 0)]
    public class Options : ScriptableObject
    {
        public float sensitivity;
        public int renderDistance;
    }
}