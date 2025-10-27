using AIWallet.Contract.Dto;
using AIWallet.Contract.Dto.Category;
using AIWallet.Shared;

namespace AIWallet.Contract.Service;

public interface ICategoryService
{
    Task<ResponseResult<IDDto>> CreateCategory(CategoryDto create);
    Task<ResponseResult<IDDto>> UpdateCategory(long id, CategoryDto update);
    Task<ResponseResult<IDDto>> DeleteCategory(long id);
    Task<ResponseResult<ICollection<CategoryDto>>> GetCategories();
}
