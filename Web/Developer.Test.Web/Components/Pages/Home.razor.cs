using Developer.Test.Web.Models;
using Developer.Test.Web.Services;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace Developer.Test.Web.Components.Pages
{
    public partial class Home
    {
        [Inject]
        private IUserService _userSvc { get; set; } = default!;
        [Inject]
        private IDialogService DialogService { get; set; } = default!;
        [Inject]
        private ISnackbar Snackbar { get; set; } = default!;
        private IEnumerable<User> pagedData;
        private MudTable<User> table;
        private async Task<TableData<User>> ServerReload(TableState state, CancellationToken token)
        {
            var data = await _userSvc.GetAllUsers();

            var totalItems = data.Count();
            pagedData = data.Skip(state.Page * state.PageSize).Take(state.PageSize).ToList();
            return new TableData<User>() { TotalItems = totalItems, Items = pagedData };
        }

        private async Task OpenDialogAsync(Guid Id)
        {
            var options = new DialogOptions { CloseOnEscapeKey = true, FullWidth = true, CloseButton = true };
            var parameters = new DialogParameters<AddEditUserDialog>();
            var returnMessage = string.Empty;
            if (Id == Guid.Empty)
            {
                parameters.Add("Title", "Add User");
                returnMessage = "User Added Successful!";
            }
            else
            {
                parameters.Add("Id", Id);
                parameters.Add("Title", "Edit User");
                returnMessage = "Update Successful!";

            }
            var dialog = await DialogService.ShowAsync<AddEditUserDialog>("Simple Dialog", parameters, options);
            var results = await dialog.Result;

            if (!results.Canceled)
            {
                var isSavedUpdated = await dialog.GetReturnValueAsync<bool>();

                if (isSavedUpdated)
                {
                    Snackbar.Add(returnMessage, Severity.Success);
                }
                else
                {
                    Snackbar.Add("An error occured, Try Again", Severity.Error);
                }
            }
            await table.ReloadServerData();
            StateHasChanged();

        }


        private async Task RemoveUser(Guid Id)
        {
            var results = await _userSvc.DeleteUser(Id);
            if (results)
            {
                Snackbar.Add("User was Deleted Successfully", Severity.Success);
            }
            else
            {
                Snackbar.Add("An error occured, Try Again", Severity.Error);

            }
            await table.ReloadServerData();
            StateHasChanged();

        }
    }
}
