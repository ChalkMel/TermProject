using UnityEngine;

namespace _Source.Menu
{
    public class BGMusic : MonoBehaviour
    {
        public static BGMusic Instance { get; private set; }

        private void Awake()
        {
            if (Instance != null)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }
}