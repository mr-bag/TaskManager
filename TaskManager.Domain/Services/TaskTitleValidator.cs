using FluentValidation;
using TaskManager.Domain.Models;

namespace TaskManager.Domain.Services;

internal static class TaskTitleValidator
{
    private static readonly InlineValidator<string> Rules = new();

    static TaskTitleValidator()
    {
        Rules.RuleFor(value => value)
            .NotEmpty()
            .WithMessage("Введите название задачи.")
            .MaximumLength(TaskItem.TitleLimit)
            .WithMessage($"Название должно содержать до {TaskItem.TitleLimit} символов.");
    }

    public static string GetError(string title)
    {
        var result = Rules.Validate(title);
        return result.IsValid ? string.Empty : result.Errors[0].ErrorMessage;
    }
}
