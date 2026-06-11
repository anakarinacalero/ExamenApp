
namespace Examen.Models.Responses;
public class GenerateQuestionsResult
{
    public int Requested { get; set; }

    public int Generated { get; set; }

    public int Failed { get; set; }
}
