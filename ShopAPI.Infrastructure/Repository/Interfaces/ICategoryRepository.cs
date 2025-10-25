using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopAPI.Infrastructure.Repository.Interfaces
{
    public interface ICategoryRepository
    {
        Task<Category?> GetByIdAsync(int id);
        Task<IEnumerable<Category>> GetPagedAsync(int pageNumber, int pageSize);
        Task AddAsync(Category category);
        Task UpdateAsync(Category category);
        Task<bool> DeleteAsync(int id);
        Task<int> CountAsync();
        Task<bool> CategoryExistsByNameExceptIdAsync(string name, int id);
        Task<bool> CategoryExistsByNameAsync(string name);
        Task<bool> IsCategoryUsedAsync(int categoryId);
        Task<List<Category>> GetByIdsAsync(IEnumerable<int> categoryIds);
    }
}
