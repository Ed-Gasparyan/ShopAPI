using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopAPI.Infrastructure.Repository.Interfaces
{
    public interface IProductRepository
    {
        Task<Product?> GetByIdWithCategoriesAsync(int id);
        Task<Product?> GetByIdAsync(int id);
        Task<IEnumerable<Product>> GetPagedWithCategoriesAsync(int pageNumber, int pageSize);
        Task AddAsync(Product product);
        Task<bool> UpdateAsync(Product product);
        Task<bool> DeleteAsync(int id);
        Task<int> CountAsync();
    }
}
