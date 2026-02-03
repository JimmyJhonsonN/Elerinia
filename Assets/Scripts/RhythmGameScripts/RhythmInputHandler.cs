using UnityEngine;
using UnityEngine.InputSystem;
using System;

public class RhythmInputHandler : MonoBehaviour
{
    public static event Action<string> OnHitInput; // "Paper", "Plastic", "Glass"

    private Controls inputActions;

    private void Awake()
    {
        inputActions = new Controls();
    }

    private void OnEnable()
    {
        inputActions.Enable();
        inputActions.RhythmGame.Enable();

        inputActions.RhythmGame.HitPaper.performed += OnHitPaper;
        inputActions.RhythmGame.HitPlastic.performed += OnHitPlastic;
        inputActions.RhythmGame.HitGlass.performed += OnHitGlass;
    }

    private void OnDisable()
    {
        inputActions.RhythmGame.HitPaper.performed -= OnHitPaper;
        inputActions.RhythmGame.HitPlastic.performed -= OnHitPlastic;
        inputActions.RhythmGame.HitGlass.performed -= OnHitGlass;

        inputActions.RhythmGame.Disable();
        inputActions.Disable();
    }

    private void OnHitPaper(InputAction.CallbackContext ctx)
    {
        OnHitInput?.Invoke("Paper");
    }

    private void OnHitPlastic(InputAction.CallbackContext ctx)
    {
        OnHitInput?.Invoke("Plastic");
    }

    private void OnHitGlass(InputAction.CallbackContext ctx)
    {
        OnHitInput?.Invoke("Glass");
    }
}
