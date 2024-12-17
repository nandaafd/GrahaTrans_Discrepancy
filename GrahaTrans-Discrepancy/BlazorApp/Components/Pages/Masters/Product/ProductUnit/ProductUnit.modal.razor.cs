using BlazorApp.Components.Pages.Masters.Product.ProductCategory;
using BlazorApp.Components.Pages.Masters.Product.ProductUnit;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using MudBlazor;
using System.Net;

public partial class ProductUnitBase
{
    
    [Inject] protected IDialogService DialogService { get; set; }
    [Inject] protected ISnackbar Snackbar { get; set; }
    [CascadingParameter] protected MudDialogInstance MudDialog { get; set; }
    protected MudForm form;
    protected bool formInvalid = true;
    protected long _UnitID;
    protected string _UnitName;
    protected string _Description;
    protected byte _Status;
    protected byte _StatusGet;
    protected string _ApproveBy { get; set; }
    protected DateTime _ApproveDt;

    [Parameter] public bool IsEditMode { get; set; }

    [Parameter] public long Id { get; set; }

    
    protected async Task OpenDialog()
    {
        var options = new DialogOptions { CloseOnEscapeKey = true };
        var dialog = DialogService.Show<ProductUnit_modal>("Add Product unit", options);
        var result = await dialog.Result;
        if (!result.Canceled)
        {
            await LoadTable();
        }
    }
    protected override async Task OnParametersSetAsync()
    {
        if (IsEditMode && Id > 0)
        {
            // Load the existing category details
            var unit = await _unitService.GetIdAsync(Id);
            if (unit != null)
            {
                _UnitID = unit.UnitId;
                _UnitName = unit.UnitName;
                _Description = unit.Description;
                _Status = unit.Status;
                _ApproveBy = string.IsNullOrWhiteSpace(unit.ApproveBy) ? "" : unit.ApproveBy;
                _StatusGet = unit.Status;
                //_ApproveDt = category.ApproveDt ?? DateTime.Today;
            }
            else
            {
                Snackbar.Add("Error! Failed to Get Data..", Severity.Error);
                Cancel();
            }
        }
    }
    protected async Task OpenEditDialog(long unitId)
    {
        try
        {
            if (unitId > 0)
            {
                IsEditMode = true;
            }
            var parameters = new DialogParameters { ["Id"] = unitId, ["IsEditMode"] = true }; 
            var options = new DialogOptions { CloseOnEscapeKey = true , CloseButton = true};
            var dialog = DialogService.Show<ProductUnit_modal>("Edit Product Unit", parameters, options);
            await LoadUnit(unitId);
            var result = await dialog.Result;
            if (!result.Canceled)
            {
                await LoadTable();
            }

        }
        catch(Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
    public async Task LoadUnit(long? id)
    {
        IsEditMode = id.HasValue;                                                           
        if (IsEditMode && id.HasValue)
        {
            Id = id.Value;                                                                       
            await LoadUnitDetail(Id);
        }
        else
        {
            _UnitName = string.Empty;
            _Description = string.Empty;
        }
    }
    protected async Task LoadUnitDetail(long id)
    {
        var unit = await _unitService.GetIdAsync(id);
        if (unit != null)
        {
            IsEditMode = true;
            Id = unit.UnitId;
            _UnitName = unit.UnitName;
            _Description = unit.Description;
            _Status = unit.Status;
            _StatusGet = unit.Status;
            _ApproveBy = unit.ApproveBy;
        }
    }
    protected async Task Submit(bool IsApproval)
    {
        await form.Validate();
        if (form.IsValid)
        {
            var data = new Entities.Domain.UnitType();
            Entities.Domain.VMResponse result = new Entities.Domain.VMResponse();
            if (IsEditMode)
            {
                data.UnitId = _UnitID;
                data.UnitName = _UnitName;
                data.Description = _Description;
                data.UpdateBy = "name";
                data.UpdateDt = DateTime.Now;
                if (IsApproval)
                {
                    data.ApproveBy = "name";
                    data.ApproveDt = DateTime.Now;
                    data.Status = 10;
                }
                else
                {
                    data.ApproveBy = null;
                    data.ApproveDt = null;
                    data.Status = _Status;
                }

                result = await _unitService.UpdateAsync(data);
            }
            else
            {
                var newType = new Entities.Domain.UnitType()
                {
                    UnitName = _UnitName,
                    Description = _Description,
                    CreateBy = "name"
                };
                result = await _unitService.StoreAsync(newType);
            }
            if (result.statusCode == System.Net.HttpStatusCode.OK || result.statusCode == HttpStatusCode.Created)
            {
                await JavaScript.InvokeVoidAsync("showSweetAlert", "success", "Success!", result.message, null, null);
                MudDialog.Close(DialogResult.Ok(true));
            }
            else
            {
                await JavaScript.InvokeVoidAsync("showSweetAlert", "error","Failed!", result.message, null, null);
                MudDialog.Cancel();
            }
        }
    }

    protected void Cancel() => MudDialog.Cancel();
}
