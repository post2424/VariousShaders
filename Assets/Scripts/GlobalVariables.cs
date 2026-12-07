using System;
using System.ComponentModel;
using Data;
using Data.config;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class GlobalVariables : MonoBehaviour
{
    #region SingletonPattern
    public static GlobalVariables Instance { get; private set; }
    void Awake()
    {
        if (Instance != null && Instance != this)
            return;

        Instance = this;

        Input = new InputSystem_Actions();
        Input.Enable();
        
        _effectsManager = new EffectsManager();
        DontDestroyOnLoad(gameObject);
    }
    #endregion
    void OnDisable()
    {
        Input.Disable();
    }
    
    EffectsManager _effectsManager;

    // seda hoian siin, sest seda võib vaja minna mitmes erinevas klassis tulevikus
    bool _scannerEnabled;

    public bool ScannerEnabled
    {
        get => _scannerEnabled;
        set
        {
            _scannerEnabled = value;
            OnScannerChanged?.Invoke(value);
        }
    }

    public event Action<bool> OnScannerChanged;

    public GameObject container;
    public Scanner scanner;
    public GameObject camLidar;
    public GameObject camEffects;
    public InputSystem_Actions Input { get; private set; }
    public Options options;
}