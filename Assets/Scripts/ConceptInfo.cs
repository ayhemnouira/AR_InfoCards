using UnityEngine;

public enum DifficultyLevel
{
    Beginner,
    Intermediate,
    Advanced
}

public class ConceptInfo
{
    public string Title;
    public string Category;
    public string Summary;
    public string Details;
    public string Example;
    public DifficultyLevel Difficulty;

    public ConceptInfo(string title, string category, string summary,
                      string details, string example, DifficultyLevel difficulty)
    {
        Title = title;
        Category = category;
        Summary = summary;
        Details = details;
        Example = example;
        Difficulty = difficulty;
    }
}