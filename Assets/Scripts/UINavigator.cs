using UnityEngine;
using UnityEngine.UIElements;

public class UINavigator : MonoBehaviour
{
    private UIDocument uiDocument;
    public VisualTreeAsset homeScreen;
    public VisualTreeAsset arStepScreen; 
    public GameObject assemblyModel;
    
    private AssemblyStep assemblyLogic;

    void OnEnable()
    {
        uiDocument = GetComponent<UIDocument>();
        EnsureAssemblyLogic();
        
        Invoke("SetupHomeScreen", 0.1f);
    }

    private void EnsureAssemblyLogic()
    {
        if (assemblyLogic == null && assemblyModel != null)
        {
            assemblyLogic = assemblyModel.GetComponentInChildren<AssemblyStep>(true);
        }
    }

    void SetupHomeScreen()
    {
        var root = uiDocument.rootVisualElement;
        if (root == null) return;
        
        var totalStepsLabel = root.Q<Label>("TotalStepsLabel");
        if (totalStepsLabel != null)
        {
            EnsureAssemblyLogic();
            if (assemblyLogic != null)
                totalStepsLabel.text = $"{assemblyLogic.GetTotalSteps()} steps";
        }

        var card = root.Q<Button>("Card1");
        if (card != null) card.clicked += JumpToAR;
    }

    void JumpToAR()
    {
        uiDocument.visualTreeAsset = arStepScreen;
        if (assemblyModel != null) assemblyModel.SetActive(true);
        EnsureAssemblyLogic();
        
        Invoke("SetupARStepScreen", 0.1f);
    }

    void SetupARStepScreen()
    {
        var root = uiDocument.rootVisualElement;
        if (root == null) return;
        
        var btnNext = root.Q<Button>("BtnNext");
        var btnPrev = root.Q<Button>("BtnPrev");
        var btnBack = root.Q<Button>("BtnBack");
        var popup = root.Q<VisualElement>("FinishPopup");

        if (btnNext != null) btnNext.clicked += () => { 
            if (assemblyLogic != null)
            {
                if (assemblyLogic.GetCurrentStep() + 1 >= assemblyLogic.GetTotalSteps())
                {
                    if (popup != null) popup.style.display = DisplayStyle.Flex;
                }
                else
                {
                    assemblyLogic.NextStep(); 
                    UpdateARStepUI(); 
                }
            }
        };

        if (btnPrev != null) btnPrev.clicked += () => { 
            if (assemblyLogic != null)
            {
                assemblyLogic.PrevStep(); 
                UpdateARStepUI(); 
            }
        };
        
        if (btnBack != null) btnBack.clicked += () => {
            uiDocument.visualTreeAsset = homeScreen;
            Invoke("SetupHomeScreen", 0.1f);
        };

        // Popup Buttons
        var btnRestart = root.Q<Button>("BtnRestart");
        var btnGoHome = root.Q<Button>("BtnGoHome");

        if (btnRestart != null) btnRestart.clicked += () => {
            if (popup != null) popup.style.display = DisplayStyle.None;
            if (assemblyLogic != null) assemblyLogic.RestartAssembly();
            UpdateARStepUI();
        };

        if (btnGoHome != null) btnGoHome.clicked += () => {
            uiDocument.visualTreeAsset = homeScreen;
            Invoke("SetupHomeScreen", 0.1f);
        };

        UpdateARStepUI();
    }

    void UpdateARStepUI()
    {
        EnsureAssemblyLogic();
        if (assemblyLogic == null) return;
        
        var root = uiDocument.rootVisualElement;
        if (root == null) return;

        int current = assemblyLogic.GetCurrentStep() + 1;
        int total = assemblyLogic.GetTotalSteps();

        var counter = root.Q<Label>("StepCounter");
        if (counter != null) counter.text = $"Step {current} / {total}";

        var btnNext = root.Q<Button>("BtnNext");
        if (btnNext != null) 
        {
            btnNext.text = (current >= total) ? "Finished" : "Next Step";
        }

        var compIcon = root.Q<VisualElement>("CompIcon");
        if (compIcon != null)
        {
            Sprite s = assemblyLogic.GetCurrentComponentImage();
            if (s != null)
            {
                compIcon.style.backgroundImage = new StyleBackground(s);
                compIcon.style.display = DisplayStyle.Flex;
            }
            else
            {
                compIcon.style.display = DisplayStyle.None;
            }
        }
    }
}
