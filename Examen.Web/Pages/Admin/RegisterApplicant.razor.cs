using Examen.Models.Requests;
using Examen.Models.Responses;
using Examen.Web.Models;
using Examen.Web.Pages.Shared;
using Examen.Web.Services.Interfaces;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using MudBlazor;

namespace Examen.Web.Pages.Admin;

public partial class RegisterApplicant
{
    [Inject] private IApplicantService ApplicantService { get; set; } = default!;
    [Inject] private IResultService ResultService { get; set; } = default!;
    [Inject] private IExamService ExamService { get; set; } = default!;
    [Inject] private ISnackbar Snackbar { get; set; } = default!;
    [Inject] private IDialogService DialogService { get; set; } = default!;

    // Tab 1
    private MudForm _form = default!;
    private RegisterUserRequest _model = new();
    private int? _questionCount;
    private string? _photoDataUrl;
    private bool _isRegistering;
    private AuthResult? _lastRegistered;
    private string _lastCreatedEmail = string.Empty;
    private string _lastCreatedPassword = string.Empty;

    // Tab 2
    private List<ApplicantRow> _applicants = [];
    private string _searchText = string.Empty;
    private bool _isLoadingUsers;
    private bool _tab2Loaded;

    // Dialog nueva sesión
    private bool _dialogOpen;
    private int _selectedUserId;
    private int _newSessionQuestionCount = 10;
    private bool _isCreatingSession;

    private IEnumerable<ApplicantRow> FilteredApplicants =>
        string.IsNullOrWhiteSpace(_searchText)
            ? _applicants
            : _applicants.Where(a =>
                a.FirstName.Contains(_searchText, StringComparison.OrdinalIgnoreCase) ||
                a.LastName.Contains(_searchText, StringComparison.OrdinalIgnoreCase));

    private void GeneratePassword()
    {
        var rnd     = new Random();
        const string letters = "ABCDEFGHJKLMNPQRSTUVWXYZ";
        const string digits  = "23456789";
        _model.Password = new string(
            Enumerable.Concat(
                Enumerable.Range(0, 4).Select(_ => letters[rnd.Next(letters.Length)]),
                Enumerable.Range(0, 4).Select(_ => digits[rnd.Next(digits.Length)])
            ).OrderBy(_ => rnd.Next()).ToArray());
    }

    private async Task HandlePhotoSelected(IBrowserFile pFile)
    {
        const long maxBytes = 50 * 1024;
        if (pFile.Size > maxBytes)
        {
            Snackbar.Add("La foto no debe superar 50 KB.", Severity.Warning);
            return;
        }
        using var ms = new MemoryStream();
        await pFile.OpenReadStream(maxBytes).CopyToAsync(ms);
        _photoDataUrl  = $"data:{pFile.ContentType};base64,{Convert.ToBase64String(ms.ToArray())}";
        _model.PhotoUrl = _photoDataUrl;
    }

    private async Task RegisterApplicantAsync()
    {
        await _form.ValidateAsync();
        if (!_form.IsValid) return;

        _isRegistering  = true;
        _lastRegistered = null;

        var result = await ApplicantService.RegisterApplicantAsync(_model);

        if (result is null)
        {
            Snackbar.Add("Error al registrar el postulante. Verifica que el email no esté en uso.", Severity.Error);
            _isRegistering = false;
            return;
        }

        if (_questionCount is > 0)
        {
            var session = await ExamService.StartExamAsync(result.EntityId, _questionCount.Value);
            if (session is null)
                Snackbar.Add("Postulante creado, pero no se pudo crear la sesión de examen.", Severity.Warning);
        }

        _lastCreatedEmail    = _model.Email;
        _lastCreatedPassword = _model.Password;
        _lastRegistered      = result;

        _model         = new();
        _questionCount = null;
        _photoDataUrl  = null;
        _isRegistering = false;
    }

    private async Task OnTabChangedAsync(int pIndex)
    {
        if (pIndex != 1 || _tab2Loaded) return;
        await LoadApplicantsAsync();
    }

    private async Task LoadApplicantsAsync()
    {
        _isLoadingUsers = true;
        _tab2Loaded     = true;
        var results     = await ResultService.GetUsersAsync();
        _applicants     = results?
            .GroupBy(r => r.UserId)
            .Select(g =>
            {
                var latest = g.Where(r => r.SesionId.HasValue)
                              .OrderByDescending(r => r.StartedAt)
                              .FirstOrDefault();
                return new ApplicantRow(
                    g.Key,
                    g.First().FirstName,
                    g.First().LastName,
                    g.Count(r => r.SesionId.HasValue),
                    latest?.TotalScore);
            })
            .OrderBy(a => a.LastName)
            .ThenBy(a => a.FirstName)
            .ToList() ?? [];
        _isLoadingUsers = false;
    }

    private void OpenSessionDialog(int pUserId)
    {
        _selectedUserId          = pUserId;
        _newSessionQuestionCount = 10;
        _dialogOpen              = true;
    }

    private async Task CreateSessionAsync()
    {
        _isCreatingSession = true;
        var session = await ExamService.StartExamAsync(_selectedUserId, _newSessionQuestionCount);
        if (session is not null)
        {
            _dialogOpen = false;
            await LoadApplicantsAsync();
            var parameters = new DialogParameters<PopUp>
            {
                { x => x.PopUpModel, new PopUpModel
                    {
                        Type     = PopUpType.Info,
                        Title    = "Sesión creada",
                        Message  = $"Sesión #{session.SessionId} creada con {_newSessionQuestionCount} preguntas.",
                        ButtonText = "OK",
                        Color    = Color.Success
                    }
                }
            };
            await DialogService.ShowAsync<PopUp>(string.Empty, parameters);
        }
        else
        {
            Snackbar.Add("No se pudo crear la sesión.", Severity.Error);
        }
        _isCreatingSession = false;
    }

    private record ApplicantRow(int UserId, string FirstName, string LastName, int SessionCount, decimal? LastScore);
}
