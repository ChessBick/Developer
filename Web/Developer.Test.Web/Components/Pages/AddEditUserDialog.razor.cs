using Developer.Test.Web.Helper;
using Developer.Test.Web.Models;
using Developer.Test.Web.Services;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace Developer.Test.Web.Components.Pages
{
    public partial class AddEditUserDialog
    {
        [CascadingParameter]
        private IMudDialogInstance MudDialog { get; set; }
        [Parameter]
        public string Title { get; set; } = string.Empty;
        [Parameter]
        public Guid Id { get; set; }
        [Parameter]
        public bool IsSavedUpdated { get; set; }
        [Inject]
        private IUserService _userSvc { get; set; } = default!;

        private bool _success;
        private MudForm _form;
        private User User = new();
        private UserValidation ValidationRules = new();

        protected override async Task OnInitializedAsync()
        {
            if (Id != Guid.Empty)
            {
                User = await _userSvc.GetUserById(Id);
            }
        }

        private async Task Submit()
        {
            await _form.ValidateAsync();

            if (_form.IsValid)
            {
                if (Id != Guid.Empty)
                {
                    IsSavedUpdated = await _userSvc.UpdateUser(User);
                }
                else
                {
                    IsSavedUpdated = await _userSvc.AddUser(User);
                }
                MudDialog.Close(DialogResult.Ok(IsSavedUpdated));
            }

        }

        private void Cancel() => MudDialog.Cancel();

    }

}
