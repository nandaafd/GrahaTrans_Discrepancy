
using BlazorApp.Components.Pages.Masters.Product.ProductCategory;
using Entities.Domain;
using Microsoft.AspNetCore.Components;
using Microsoft.IdentityModel.Tokens;
using Microsoft.JSInterop;
using MudBlazor;
using Newtonsoft.Json;
using System.Text;
using BlazorApp.Services;

using static MudBlazor.CategoryTypes;
public partial class ProductCategoryBase : Microsoft.AspNetCore.Components.ComponentBase
{
    [Inject] private ProductCategoryService _productCategoryService { get; set; }
    [Inject] protected ISnackbar Snackbar { get; set; }
    [Inject] protected IJSRuntime JavaScript { get; set; }
    protected bool _loading;
    private DotNetObjectReference<ProductCategoryBase>? _dotNetRef;
    protected List<Entities.Domain.ProductCategory>? productCategories = new List<Entities.Domain.ProductCategory>();
    protected bool _sortNameByLength;
    protected SortMode _sortMode = SortMode.Multiple;
    protected string searchString = string.Empty;
    protected byte _selStatus = 10;
    MudDataGrid<Entities.Domain.ProductCategory> dataGrid;


    protected List<BreadcrumbItem> _items = new List<BreadcrumbItem>
    {
        new BreadcrumbItem("Dashboard", href: "/", icon: Icons.Material.Outlined.Dashboard),
        new BreadcrumbItem("Master Product Category", href: null, disabled:true, icon: Icons.Material.Outlined.TableView),
        // new BreadcrumbItem("Create", href: null, disabled: true, icon: Icons.Material.Filled.Create)
    };
    protected Func<Entities.Domain.ProductCategory, object> _sortBy => x =>
    {
        if (_sortNameByLength)
            return x.CategoryName.Length;
        else
            return x.CategoryName;
    };
    protected override async Task OnInitializedAsync()
    {
        productCategories = _productCategoryService.GetDataAsync().Result.Where(w => w.Status == _selStatus).ToList();
    }
  
    protected async Task LoadTable()
    {
        productCategories = await _productCategoryService.GetDataAsync() ?? new List<Entities.Domain.ProductCategory>();
        if (productCategories != null || productCategories.Count > 0)
        {
            if (!searchString.IsNullOrEmpty() || (_selStatus != null && _selStatus > 0))
            {
                productCategories = productCategories.Where(w => (w.CategoryName.Contains(searchString, StringComparison.OrdinalIgnoreCase)
                    || w.Description.Contains(searchString, StringComparison.OrdinalIgnoreCase)) && w.Status == _selStatus).ToList();
            }
        }
    }
    protected Task OnSearch(string text)
    {
        searchString = text;
        return LoadTable();
    }
    protected void SelStatus(byte value)
    {
        _selStatus = value;
        LoadTable();
    }
   
    protected async Task StatusChange(long id, string name)
    {
        _dotNetRef = DotNetObjectReference.Create(this);
        if (id > 0 && !name.IsNullOrEmpty())
        {
            await JavaScript.InvokeVoidAsync("showSweetAlert", "warning", "Are you sure?","want to delete this", _dotNetRef, id);
        }
    }
    [JSInvokable]
    public async Task DeleteData(long id)
    {
        Entities.Domain.VMResponse result = await _productCategoryService.DeleteAsync(id, "name");
        _loading = true;
        if (result.statusCode == System.Net.HttpStatusCode.OK)
        {
            _loading = false;
            await JavaScript.InvokeVoidAsync("showSweetAlert", "success", "Success", result.message, null, null);
            await LoadTable();
            StateHasChanged();
        }
        else
        {
            await JavaScript.InvokeVoidAsync("showSweetAlert", "error", "Failed", result.message, null, null);
        }
    }
    
}