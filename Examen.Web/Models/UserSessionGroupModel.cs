using Examen.Models.Responses;

namespace Examen.Web.Models;

public class UserSessionGroupModel
{
    public int UserId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public IEnumerable<UserExamSummaryResult> Sessions { get; set; } = [];
}
