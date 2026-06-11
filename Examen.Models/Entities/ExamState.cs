using Examen.Models.Responses;

namespace Examen.Models.Entities
{
    public class ExamState
    {
        public int? CurrentSessionId { get; set; }
        public List<QuestionForExamResult> CurrentQuestions { get; set; } = [];
        public Dictionary<int, string> Answers { get; set; } = [];
        public List<AnswerEvaluationResult> LastEvaluations { get; set; } = [];

        public void Reset()
        {
            CurrentSessionId = null;
            CurrentQuestions = [];
            Answers = [];
            LastEvaluations = [];
        }
    }
}
