using Api.Document.Controllers;
using Entities.Data;
using Entities.Domain;
using App.Repository;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.IdentityModel.Tokens;
using System.Data;
using Microsoft.Data.SqlClient;

namespace App.Api.Services.Masters
{
    public interface ImsUnitTypeService
    {
        Task<Entities.Domain.VMResponse> GetData();
        Task<VMResponse> GetData(Entities.ViewModels.VMMasterSearchForm crit);
        Task<VMResponse> GetID(long id);
        Task<VMResponse> Create(Entities.Domain.UnitType request);
        Task<VMResponse> Update(Entities.Domain.UnitType request);
        Task<VMResponse> Delete(long id, string userName);
    }
    public class msUnitTypeService : ImsUnitTypeService
    {
        private readonly IRepository<Entities.Domain.UnitType> _unit;
        private VMResponse response = new VMResponse();

        public msUnitTypeService(IRepository<Entities.Domain.UnitType> unit)
        {
            _unit = unit;
        }
        public async Task<VMResponse> GetData()
        {
            try
            {
                var data = await _unit.TableNoTracking.ToListAsync();
                if (data.Count > 0)
                {
                    response.statusCode = System.Net.HttpStatusCode.OK;
                    response.data = data;
                    response.message = "success get data";
                }
                else
                {
                    throw new Exception("product unit type has no data");
                }
            }
            catch(Exception ex)
            {
                response.statusCode = System.Net.HttpStatusCode.NoContent;
                response.message = $"failed to get data, {ex.Message}";
            }
            return response;
        }
        public async Task<VMResponse> GetData(Entities.ViewModels.VMMasterSearchForm crit)
        {
            try
            {
                var data = await _unit.TableNoTracking.ToListAsync();

                var approval = crit.Approval;

                if (!crit.Name.IsNullOrEmpty())
                {
                    data = data.Where(w => w.UnitName.ToLower().Contains((crit.Name + "").ToLower())).ToList();
                }
                if (crit.Approval.HasValue)
                {
                    data = approval == true ? data.Where(w => !w.ApproveBy.IsNullOrEmpty()).ToList()
                            : approval == false ? data.Where(w => w.ApproveBy.IsNullOrEmpty()).ToList()
                            : data;
                }
                if (crit.Status == 11)
                {
                    data = data.Where(w => w.Status == 11).ToList(); // 11 : deleted
                }
                else if(crit.Status == 10)
                {
                    data = data.Where(w => w.Status == 10).ToList(); // 10 : active
                }
                else if (crit.Status == 99)
                {
                    data = data.Where(w => w.Status == 99).ToList(); // 99 : waiting approval
                }

                if (data.Count > 0)
                {
                    response.statusCode = System.Net.HttpStatusCode.OK;
                    response.data = data;
                    response.message = "success get data";
                }
                else
                {
                    throw new Exception("product unit has no data");
                }
            }
            catch (Exception ex)
            {
                response.statusCode = System.Net.HttpStatusCode.NoContent;
                response.message = $"failed to get data, {ex.Message}";
            }
            return response;
        }
        public async Task<VMResponse> GetID(long id)
        {
            try
            {
                var data = await _unit.TableNoTracking.Where(w => w.UnitId == id).FirstOrDefaultAsync();
                if (data != null)
                {
                    response.statusCode = System.Net.HttpStatusCode.OK;
                    response.data = data;
                    response.message = "success get data with name " + data.UnitName;
                }
                else
                {
                    throw new Exception($"unit with id {id} not found or product unit has no data");
                }
            }
            catch (Exception ex)
            {
                response.statusCode = System.Net.HttpStatusCode.NoContent;
                response.message = $"failed to get data, {ex.Message}";
            }
            return response;
        }
        public async Task<VMResponse> Create(Entities.Domain.UnitType request)
        {
            using(var dbTran = await _unit.BeginTransactionAsync())
            {
                try
                {
                    var data = new Entities.Domain.UnitType()
                    {
                        UnitName = request.UnitName,
                        Description = request.Description,
                        CreateBy = request.CreateBy,
                        CreateDt = DateTime.Now,
                        Status = 99,
                    };
                    _unit.Add(data);
                    await _unit.SaveChangesAsync();
                    await dbTran.CommitAsync();

                    response.statusCode = System.Net.HttpStatusCode.Created;
                    response.message = "success create data unit type";
                    response.data = data;
                }
                catch (Exception ex)
                {
                    await dbTran.RollbackAsync(); 
                    response.statusCode = System.Net.HttpStatusCode.InternalServerError;

                    if (ex.InnerException is DbUpdateException sqlEx)
                    {
                        response.message = ex.InnerException.InnerException.Message.ToLower().Contains("unique key constraint")
                            ? $"Product Category {request.UnitName} Already Exists!"
                            : $"SQL Error: Failed to create product unit - {sqlEx.Message}";
                    }
                    else
                    {
                        response.message = $"Unexpected Error: {ex.Message}";
                    }
                }
            }
            return response;
        }
        public async Task<VMResponse> Update(Entities.Domain.UnitType request)
        {
            using(var dbTran = await _unit.BeginTransactionAsync())
            {
                try
                {
                    var apiResponse = await GetID(request.UnitId);
                    object? dataResponse = apiResponse.data;
                    var existingData = (Entities.Domain.UnitType)dataResponse;
                    if (existingData != null)
                    {
                        Entities.Domain.UnitType data = new Entities.Domain.UnitType()
                        {
                            UnitId = existingData.UnitId,
                            UnitName = request.UnitName,
                            Description = request.Description,
                            CreateBy = existingData.CreateBy,
                            CreateDt = existingData.CreateDt,
                            UpdateBy = request.UpdateBy,
                            ApproveBy = request.ApproveBy,
                            ApproveDt = request.ApproveDt,
                            UpdateDt = DateTime.Today,
                            Status = request.Status
                        };
                        await _unit.UpdateAsync(data);
                        await _unit.SaveChangesAsync();
                        await dbTran.CommitAsync();

                        response.statusCode = System.Net.HttpStatusCode.OK;
                        response.message = "success edit data unit type : " + data.UnitName;
                        response.data = data;
                    }
                }
                catch(Exception ex)
                {
                    await dbTran.RollbackAsync();
                    response.statusCode = System.Net.HttpStatusCode.InternalServerError;

                    if (ex.InnerException is DbUpdateException sqlEx)
                    {
                        response.message = ex.InnerException.InnerException.Message.ToLower().Contains("unique key constraint")
                            ? $"Product Unit {request.UnitName} Already Exists!"
                            : $"SQL Error: Failed to update product unit - {sqlEx.Message}";
                    }
                    else
                    {
                        response.message = $"Failed to update product unit type : {ex.Message}";
                    }
                }
            }
            return response;
        }
        public async Task<VMResponse> Delete(long id, string userName)
        {
            using (var dbTran = await _unit.BeginTransactionAsync())
            {
                string title = "";
                try
                {
                    Entities.Domain.UnitType data = new Entities.Domain.UnitType();
                    var apiResponse = await GetID(id);
                    object? dataResponse = apiResponse.data;
                    var existingData = (Entities.Domain.UnitType)dataResponse;
                    if (existingData != null)
                    {
                        if (existingData.Status != 99)
                        {
                            data = new Entities.Domain.UnitType()
                            {
                                UnitId = existingData.UnitId,
                                UnitName = existingData.UnitName,
                                Description = existingData.Description,
                                CreateBy = existingData.CreateBy,
                                CreateDt = existingData.CreateDt,
                                UpdateBy = userName,
                                UpdateDt = DateTime.Now,
                                ApproveBy = existingData.UpdateBy,
                                ApproveDt = existingData.UpdateDt,
                            };
                            data.Status = 11;
                            await _unit.UpdateAsync(data);
                            title = "deactivate";
                        }
                        else
                        {
                            _unit.Delete(existingData);
                            title = "deleted";
                        }
                        await _unit.SaveChangesAsync();
                        await dbTran.CommitAsync();

                        response.statusCode = System.Net.HttpStatusCode.OK;
                        response.message = $"success {title} data product unit type";
                        response.data = data;
                    }
                }
                catch (Exception ex)
                {
                    dbTran.Rollback();
                    response.statusCode = System.Net.HttpStatusCode.InternalServerError;
                    response.message = $"failed to {title} data unit type : {ex.Message}";
                }
            }
            return response;
        }
    }
}
