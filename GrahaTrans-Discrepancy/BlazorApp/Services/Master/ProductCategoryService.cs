using Entities.Domain;
using Newtonsoft.Json;
using System.Text;
namespace BlazorApp.Services;
public class ProductCategoryService
{
    private readonly string _apiUrl;
    private readonly HttpClient _httpClient = new HttpClient();
    private VMResponse? _apiResponse;
    private HttpContent _content;
    private string _jsonData;

    public ProductCategoryService(IConfiguration config)
    {
        _apiUrl = config["ApiUrl"];
    }
    #region api connection
    public async Task<List<Entities.Domain.ProductCategory>>? GetDataAsync()
    {
        List<Entities.Domain.ProductCategory>? data = null;
        try
        {
            _apiResponse = JsonConvert.DeserializeObject<VMResponse>(_httpClient.GetStringAsync(_apiUrl + "ProductCategory").Result);
            if (_apiResponse != null)
            {
                if (_apiResponse.statusCode == System.Net.HttpStatusCode.OK)
                {
                    data = JsonConvert.DeserializeObject<List<Entities.Domain.ProductCategory>?>
                        (JsonConvert.SerializeObject(_apiResponse.data));
                }
                else
                {
                    throw new Exception(_apiResponse.message);
                }
            }
            else
            {
                throw new Exception(_apiResponse.message);
            }
        }
        catch (Exception ex)
        {
            data = null;
        }
        return data;
    }
    public async Task<List<Entities.Domain.ProductCategory>?> GetByFilterAsync(Entities.ViewModels.VMMasterSearchForm crit)
    {
        List<Entities.Domain.ProductCategory>? data = null;
        try
        {

            _jsonData = JsonConvert.SerializeObject(crit);
            _content = new StringContent(_jsonData, Encoding.UTF8, "application/json");
            _apiResponse = JsonConvert.DeserializeObject<VMResponse?>(
                await _httpClient.PostAsync(_apiUrl + "ProductCategory/GetByFilter", _content).Result.Content.ReadAsStringAsync()
            );
            if (_apiResponse != null)
            {
                if (_apiResponse.statusCode == System.Net.HttpStatusCode.OK || _apiResponse.statusCode == System.Net.HttpStatusCode.Created)
                {
                    data = JsonConvert.DeserializeObject<List<Entities.Domain.ProductCategory>?>(
                        JsonConvert.SerializeObject(_apiResponse.data));
                }
                else
                {
                    throw new Exception(_apiResponse.message);
                }
            }
            else
            {
                throw new Exception("Product Category API cannot be reached");
            }
        }
        catch (Exception ex)
        {
        }
        return data;
    }
    public async Task<Entities.Domain.VMResponse>? StoreAsync(Entities.Domain.ProductCategory data)
    {
        try
        {
            _jsonData = JsonConvert.SerializeObject(data);
            _content = new StringContent(_jsonData, Encoding.UTF8, "application/json");
            _apiResponse = JsonConvert.DeserializeObject<VMResponse?>(
                await _httpClient.PostAsync(_apiUrl + "ProductCategory", _content).Result.Content.ReadAsStringAsync()
            );
            if (_apiResponse != null)
            {
                if (_apiResponse.statusCode == System.Net.HttpStatusCode.OK || _apiResponse.statusCode == System.Net.HttpStatusCode.Created)
                {
                    _apiResponse.data = JsonConvert.DeserializeObject<Entities.Domain.ProductCategory?>(
                        JsonConvert.SerializeObject(_apiResponse.data));
                }
                else
                {
                    throw new Exception(_apiResponse.message);
                }
            }
            else
            {
                throw new Exception("Product Category API cannot be reached");
            }
        }
        catch (Exception ex)
        {
        }
        return _apiResponse;
    }
    public async Task<Entities.Domain.ProductCategory> GetIdAsync(long id)
    {
        var data = new Entities.Domain.ProductCategory();
        try
        {
            _apiResponse = JsonConvert.DeserializeObject<VMResponse>(_httpClient.GetStringAsync(_apiUrl + "ProductCategory/GetIbD/" + id).Result);
            if (_apiResponse != null)
            {
                if (_apiResponse.statusCode == System.Net.HttpStatusCode.OK)
                {
                    data = JsonConvert.DeserializeObject<Entities.Domain.ProductCategory?>(JsonConvert.SerializeObject(_apiResponse.data));
                }
                else
                {
                    throw new Exception(_apiResponse.message);
                }
            }
            else
            {
                throw new Exception("Product Category API cannot be reached!");
            }
        }
        catch (Exception ex)
        {
            data = null;
        }
        return data;
    }
    public async Task<Entities.Domain.VMResponse> UpdateAsync(Entities.Domain.ProductCategory data)
    {
        try
        {
            _jsonData = JsonConvert.SerializeObject(data);
            _content = new StringContent(_jsonData, Encoding.UTF8, "application/json");
            _apiResponse = JsonConvert.DeserializeObject<VMResponse?>(
                await _httpClient.PutAsync(_apiUrl + "ProductCategory", _content).Result.Content.ReadAsStringAsync()
            );
            if (_apiResponse != null)
            {
                if (_apiResponse.statusCode == System.Net.HttpStatusCode.OK || _apiResponse.statusCode == System.Net.HttpStatusCode.Created)
                {
                    _apiResponse.data = JsonConvert.DeserializeObject<Entities.Domain.ProductCategory?>(
                        JsonConvert.SerializeObject(_apiResponse.data));
                }
                else
                {
                    throw new Exception(_apiResponse.message);
                }
            }
            else
            {
                throw new Exception("Product Category API cannot be reached");
            }
        }
        catch (Exception ex)
        {
        }
        return _apiResponse;
    }
    public async Task<Entities.Domain.VMResponse> DeleteAsync(long id, string DeletedBy)
    {
        try
        {
            _apiResponse = JsonConvert.DeserializeObject<VMResponse?>(
                    await _httpClient.DeleteAsync($"{_apiUrl}ProductCategory?id={id}&userName={DeletedBy}").Result.Content.ReadAsStringAsync()
                );

            if (_apiResponse == null)
            {
                throw new Exception("ProductCategory API cannot be reached !");
            }
        }
        catch (Exception ex)
        {
            _apiResponse.message += $" {ex.Message}";
        }
        return _apiResponse;
    }
    #endregion
}