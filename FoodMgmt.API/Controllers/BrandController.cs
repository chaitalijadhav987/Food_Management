using FoodMgmt.Application.Interface;
using FoodMgmt.Application.Services;
using FoodMgmt.Domain.Entity;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FoodMgmt.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BrandController : ControllerBase
    {
        private  readonly IBrandService _brandService;
        public BrandController(IBrandService brandService)
        {
            _brandService = brandService;
        }

        [HttpGet("GetAllBrands")]
        public ActionResult GetAllBrands()
        {
            return Ok(_brandService.GetBrands());
        }
        [HttpPost("Create")]
        public ActionResult Create(Brand brand)
        {
            return Ok(_brandService.Create(brand));
        }

        [HttpGet("GetById/{brandId}")]
        public ActionResult GetById(int brandId)
        {
            return Ok(_brandService.GetById(brandId));
        }

        [HttpPut("Update")]
        public ActionResult Update(Brand brand)
        {
            return Ok(_brandService.Create(brand));
        }
    }
}
