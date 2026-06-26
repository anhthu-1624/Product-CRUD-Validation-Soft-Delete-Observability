using AspNetWeek5.Mvc.ViewModels;

namespace AspNetWeek5.Mvc.Services;

public interface IBookService
{
    Task<List<BookListItemViewModel>>   GetActiveBooksAsync();
    Task<BookDetailViewModel?>          GetDetailAsync(int id);
    Task                                CreateAsync(BookCreateViewModel model);
    Task<BookEditViewModel?>            GetEditAsync(int id);
    Task                                UpdateAsync(BookEditViewModel model);
    Task<bool>                          SoftDeleteAsync(int id);
    Task<List<BookTrashItemViewModel>>  GetTrashAsync();
    Task<bool>                          RestoreAsync(int id);
    Task<List<BookListItemViewModel>> GetBookListAsync();
    Task<PagedResult<BookListItemViewModel>> GetBookListAsync(
    string keyword, string genre, string stock, string sortBy, int page, int pageSize);
}