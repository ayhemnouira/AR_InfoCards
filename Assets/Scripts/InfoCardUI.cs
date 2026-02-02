using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class InfoCardUI : MonoBehaviour
{
    [Header("UI References")]
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI subtitleText;
    public TextMeshProUGUI descriptionText;
    public TextMeshProUGUI difficultyText;
    public Image badgeImage;

    [Header("Difficulty Colors")]
    public Color beginnerColor = Color.green;
    public Color intermediateColor = Color.yellow;
    public Color advancedColor = Color.red;

    private ConceptInfo currentConcept;

    public void SetConcept(ConceptInfo info)
    {
        currentConcept = info;

        if (titleText != null) titleText.text = info.Title;
        if (subtitleText != null) subtitleText.text = info.Category;
        if (difficultyText != null) difficultyText.text = info.Difficulty.ToString();

        UpdateDifficultyColor(info.Difficulty);
        ShowSummary(); // default view
    }

    void UpdateDifficultyColor(DifficultyLevel level)
    {
        if (badgeImage == null) return;

        switch (level)
        {
            case DifficultyLevel.Beginner:
                badgeImage.color = beginnerColor;
                break;
            case DifficultyLevel.Intermediate:
                badgeImage.color = intermediateColor;
                break;
            case DifficultyLevel.Advanced:
                badgeImage.color = advancedColor;
                break;
        }
    }

    public void ShowSummary()
    {
        if (currentConcept != null && descriptionText != null)
            descriptionText.text = currentConcept.Summary;
    }

    public void ShowDetails()
    {
        if (currentConcept != null && descriptionText != null)
            descriptionText.text = currentConcept.Details;
    }

    public void ShowExample()
    {
        if (currentConcept != null && descriptionText != null)
            descriptionText.text = currentConcept.Example;
    }
}