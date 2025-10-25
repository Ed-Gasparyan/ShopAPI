using ShopAPI.Application.DTOs.CategoryDTO;
using ShopAPI.Application.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopAPI.Application.Services.Interfaces
{
    public interface ICategoryService
    {
        Task<CategoryDto> CreateCategoryAsync(CategoryCreateDto dto);
        Task<PaginatedList<CategoryDto>> GetCategoriesAsync(int pageNumber, int pageSize);
        Task<CategoryDto> GetByIdAsync(int id);
        Task UpdateCategoryAsync(int id, CategoryUpdateDto dto);
        Task DeleteCategoryAsync(int id);
    }
}
