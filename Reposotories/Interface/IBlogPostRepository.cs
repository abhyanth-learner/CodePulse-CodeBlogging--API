using CodePulse.API.Models.Domain;

namespace CodePulse.API.Reposotories.Interface
{
    public interface IBlogPostRepository
    {
        Task<BlogPost> CreateAsync(BlogPost blogPost);
        Task<IEnumerable<BlogPost>> GetAllAsync();
        Task<BlogPost?> GetByIdAsync(Guid Id);
        Task<BlogPost?> UpdateAsync(BlogPost blogPost);
        Task<BlogPost?> DeleteAsync(Guid Id);
        Task<BlogPost?> GetByUrlHandleAsync(string urlHandle);
    }
}
