namespace CiviqueAI.API.Models;

public record QuestionRequest(string Topic);

public record QuestionResponse(string QuestionText, string Topic);

public record EvaluationRequest(string Question, string Answer);

public record EvaluationResponse(bool IsCorrect, string Feedback, string ImprovedAnswer);
