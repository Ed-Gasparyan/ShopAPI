using ShopAPI.Application.DTOs.ProductDTO;
using ShopAPI.Application.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopAPI.Application.Services.Interfaces
{
    public interface IProductService
    {
        Task<ProductDto> CreateProductAsync(ProductCreateDto dto);
        Task<ProductDto> GetByIdAsync(int id);
        Task<PaginatedList<ProductDto>> GetProductsAsync(int pageNumber, int pageSize);
        Task UpdateProductAsync(int id, ProductUpdateDto dto);
        Task DeleteProductAsync(int id);
    }
}
