using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.Events;

public enum ProcedureStep
{
    Intro,
    Greeting,
    Examination,
    PlaqueRemoval,
    CavityDrilling,
    Filling,
    Completed
}

public class ProcedureManager : MonoBehaviour
{
    public static ProcedureManager Instance;

    public ProcedureStep CurrentStep { get; private set; }
    
    [Header("Managers")]
    public UIManager uiManager;
    public ScoreManager scoreManager;
    public PatientController patient;

    private const int TOTAL_STEPS = 7;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        StartProcedure();
    }

    public void StartProcedure()
    {
        SetStep(ProcedureStep.Intro);
    }

    public void SetStep(ProcedureStep newStep)
    {
        CurrentStep = newStep;
        
        switch (CurrentStep)
        {
            case ProcedureStep.Intro:
                uiManager.ShowInstructionWithStep(
                    "Welcome, Doctor.\nWalk towards the patient to begin the procedure.", 1, TOTAL_STEPS);
                break;

            case ProcedureStep.Greeting:
                uiManager.ShowInstructionWithStep(
                    "The patient is ready.\nGreeting in progress...", 2, TOTAL_STEPS);
                StartCoroutine(GreetingRoutine());
                break;

            case ProcedureStep.Examination:
                uiManager.ShowInstructionWithStep(
                    "Pick up the MIRROR from the tray.\nExamine the patient's teeth carefully.", 3, TOTAL_STEPS);
                break;

            case ProcedureStep.PlaqueRemoval:
                uiManager.ShowInstructionWithStep(
                    "Pick up the SCALER from the tray.\nRemove plaque from the highlighted area.", 4, TOTAL_STEPS);
                break;

            case ProcedureStep.CavityDrilling:
                uiManager.ShowInstructionWithStep(
                    "Pick up the DRILL from the tray.\nCarefully drill the cavity area.", 5, TOTAL_STEPS);
                break;

            case ProcedureStep.Filling:
                uiManager.ShowInstructionWithStep(
                    "Pick up the FILLING TOOL from the tray.\nApply filling material to the drilled cavity.", 6, TOTAL_STEPS);
                break;

            case ProcedureStep.Completed:
                uiManager.ShowInstructionWithStep(
                    "Excellent work, Doctor!\nProcedure Complete!", 7, TOTAL_STEPS);
                uiManager.ShowCompletionScreen(scoreManager.CurrentScore);
                AudioManager.Instance.PlayCompletionSound();
                break;
        }

        Debug.Log($"[DENTAVERSE] Step changed to: {CurrentStep}");
    }

    private IEnumerator GreetingRoutine()
    {
        yield return new WaitForSeconds(2f);
        
        // Open mouth
        if (patient != null)
        {
            patient.OpenMouth();
        }

        yield return new WaitForSeconds(2f);
        
        uiManager.ShowInstruction("The patient has opened their mouth.\nProceeding to examination...");
        
        yield return new WaitForSeconds(2f);
        
        SetStep(ProcedureStep.Examination);
    }

    public void OnToolUsed(ToolType toolUsed, bool isCorrectLocation)
    {
        if (CheckCorrectTool(toolUsed))
        {
            if (isCorrectLocation)
            {
                scoreManager.AddScore(10);
                uiManager.ShowInstruction("Great work! Moving to next step...");
                ProgressProcedure(toolUsed);
            }
            else
            {
                scoreManager.DeductScore(5);
                AudioManager.Instance.PlayMistakeSiren();
                patient.ReactToPain();
                uiManager.ShowWarning("Wrong location! Be more careful.");
            }
        }
        else
        {
            scoreManager.DeductScore(10);
            AudioManager.Instance.PlayMistakeSiren();
            uiManager.ShowWarning("Wrong tool for this step!");
        }
    }

    private bool CheckCorrectTool(ToolType toolUsed)
    {
        return (CurrentStep == ProcedureStep.Examination && toolUsed == ToolType.Mirror) ||
               (CurrentStep == ProcedureStep.PlaqueRemoval && toolUsed == ToolType.Scaler) ||
               (CurrentStep == ProcedureStep.CavityDrilling && toolUsed == ToolType.Drill) ||
               (CurrentStep == ProcedureStep.Filling && toolUsed == ToolType.Filling);
    }

    private void ProgressProcedure(ToolType toolUsed)
    {
        if (CurrentStep == ProcedureStep.Examination && toolUsed == ToolType.Mirror)
            SetStep(ProcedureStep.PlaqueRemoval);
        else if (CurrentStep == ProcedureStep.PlaqueRemoval && toolUsed == ToolType.Scaler)
            SetStep(ProcedureStep.CavityDrilling);
        else if (CurrentStep == ProcedureStep.CavityDrilling && toolUsed == ToolType.Drill)
            SetStep(ProcedureStep.Filling);
        else if (CurrentStep == ProcedureStep.Filling && toolUsed == ToolType.Filling)
            SetStep(ProcedureStep.Completed);
    }
}
