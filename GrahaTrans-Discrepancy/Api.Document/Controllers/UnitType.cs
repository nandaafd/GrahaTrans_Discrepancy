using App.Api.Services.Masters;
using Entities.Domain;
using Entities.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Api.Document.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UnitType : ControllerBase
    {
        private ImsUnitTypeService _unitService;
        public UnitType(ImsUnitTypeService unitTypeService) { _unitService = unitTypeService; }
        [HttpGet]
        public Task<VMResponse> GetAll() => _unitService.GetData();
        [HttpPost("[action]")]
        public Task<VMResponse> GetByFilter(VMMasterSearchForm crit) => _unitService.GetData(crit);
        [HttpGet("[action]/{id?}")]
        public Task<VMResponse> GetById(long id) => _unitService.GetID(id);
        [HttpPost] 
        public Task<VMResponse> Create(Entities.Domain.UnitType request) => _unitService.Create(request);
        [HttpPut]
        public Task<VMResponse> Update(Entities.Domain.UnitType request) => _unitService.Update(request);
        [HttpDelete]
        public Task<VMResponse> Delete(long id, string uname) => _unitService.Delete(id, uname);


    }
}
