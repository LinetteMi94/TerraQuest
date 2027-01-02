namespace TerraQuest.Models;

/// <summary>
/// Содержит информацию об одном вопросе викторины.
/// </summary>
public class QuizQuestion
{
    public string QuestionText { get; set; }
    public string CorrectAnswer { get; set; }
    public List<string> Options { get; set; } = [];
}