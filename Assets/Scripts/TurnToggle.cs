using UnityEngine;
using UnityEngine.InputSystem;

public class TurnToggler : MonoBehaviour
{
    [Header("Welcher Knopf soll umschalten?")]
    public InputActionReference toggleKnopf;

    [Header("Die beiden Skripte:")]
    public MonoBehaviour snapTurn;
    public MonoBehaviour continuousTurn;

    void OnEnable()
    {
        if (toggleKnopf != null) toggleKnopf.action.performed += Umschalten;
    }

    void OnDisable()
    {
        if (toggleKnopf != null) toggleKnopf.action.performed -= Umschalten;
    }

    void Umschalten(InputAction.CallbackContext context)
    {
        snapTurn.enabled = !snapTurn.enabled;

        continuousTurn.enabled = !continuousTurn.enabled;
    }
}