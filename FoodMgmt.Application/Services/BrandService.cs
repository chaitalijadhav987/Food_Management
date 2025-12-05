using FoodMgmt.Application.Interface;
using FoodMgmt.Domain.Entity;
using FoodMgmt.Infrastructure.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodMgmt.Application.Services
{
     
    public class BrandService : IBrandService
    {
        private readonly AppDBContext _appDBContext;
        public BrandService(AppDBContext appDBContext)
        {
            _appDBContext = appDBContext;
        }
        public List<Brand> GetBrands()
        {
            var Brand = _appDBContext.Brand.ToList();
            return Brand;
        }
        public int Create(Brand brand) 
        {
            _appDBContext.Add(brand);
            brand.CreatedBy = 1;
            brand.CreatedOn = DateTime.Now;
            brand.ModifiedOn = DateTime.Now;
            brand.ModifiedBy = 1;
            var result = _appDBContext.SaveChanges();
            return result;
        }
        public Brand GetById(int brandId)
        {
            var Brand = _appDBContext.Brand.Find(brandId);
            return Brand;
        }
        public int Update(Brand brandDto)
        {
            var brand = _appDBContext.Brand.Find(brandDto.BrandId);
            if (brand == null)
                return 0;
            brand.BrandName = brand.BrandName;
            brand.DisplayName = brand.DisplayName;
            brand.Description = brand.Description;
            brand.IsActive = brand.IsActive;
       
            brand.CreatedBy = 1;
            brand.CreatedOn = DateTime.Now;
            brand.ModifiedOn = DateTime.Now;
            brand.ModifiedBy = 1;
            var result = _appDBContext.SaveChanges();
            return result;
        }
    }
}
