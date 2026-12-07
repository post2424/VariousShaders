using Data.config;
using UnityEngine;

public class GlobalVariables : MonoBehaviour
{
    #region SingletonPattern
    public static GlobalVariables Instance { get; private set; }
    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        Input = new InputSystem_Actions();
        Input.Enable();
        DontDestroyOnLoad(gameObject);
    }
    #endregion
    void OnDisable()
    {
        Input.Disable();
    }

    public InputSystem_Actions Input { get; private set; }
    public Options options;
}