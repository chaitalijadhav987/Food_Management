using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodMgmt.Domain.Entity
{
    public class Brand : BaseAuditEntity
    {
        [Key]
        public int BrandId { get; set; }
        public string BrandName { get; set; } = null!;
        public string DisplayName { get; set; } = null!;
        public string Description { get; set; }
    }
}