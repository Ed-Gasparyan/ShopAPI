using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopAPI.Application.Validators.Interfaces
{
    public interface ICategoryInput
    {
        public string Name { get; set; }
        public string Description { get; set; }
    }
}
