using UnityEngine;
using UnityEngine.InputSystem;

public class EffectsManager
{
    readonly Camera _camLidar;
    readonly Camera _camEffects;
    readonly Scanner _scanner;
    readonly GameObject _container;

    public EffectsManager()
    {
        GlobalVariables gv = GlobalVariables.Instance;
        _camLidar = gv.camLidar;
        _camEffects = gv.camEffects;
        
        _scanner = gv.scanner;
        _container = gv.container;
        gv.OnScannerChanged += ScannerChangeHandle;
        //jump is space
        gv.Input.Player.Jump.Enable();
        gv.Input.Player.Jump.performed += ChangeScannerState;
        gv.ScannerEnabled = gv.ScannerEnabled;
    }

    void ChangeScannerState(InputAction.CallbackContext context)
    {
        GlobalVariables gv = GlobalVariables.Instance;
        gv.ScannerEnabled = !gv.ScannerEnabled;
    }

    void ScannerChangeHandle(bool state)
    {
        if (state) EnableScanner();
        else DisableScanner();
    }

    void EnableScanner()
    {
        _scanner.enabled = true;
        _container.SetActive(true);
        
        _camLidar.enabled = true;
        _camEffects.enabled = false;
    }

    void DisableScanner()
    {
        _scanner.enabled = false;
        _container.SetActive(false);
        
        _camLidar.enabled = false;
        _camEffects.enabled = true;
    }
}