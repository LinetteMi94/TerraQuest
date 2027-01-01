using TerraQuest.Enums;

namespace TerraQuest.Models;

/// <summary>
/// Содержит настройки викторины, выбранные пользователем.
/// </summary>
public class QuizSettings
{
    public int QuestionsCount { get; set; } = 10;
    public QuestionsDifficulty Difficulty { get; set; } = QuestionsDifficulty.Normal;
    public QuestionsCategory Category { get; set; } = QuestionsCategory.Mixed;
    public Region Region { get; set; } = Region.All;
}