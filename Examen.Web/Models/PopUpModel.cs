using Examen.Models.Responses;
using MudBlazor;

namespace Examen.Web.Models;

public class PopUpModel
{
    public PopUpType Type { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public Color Color { get; set; }
    public string ButtonText { get; set; } = string.Empty;
    public SessionResult? SessionResult { get; set; }
}
