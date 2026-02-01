using CodePulse.API.Data;
using CodePulse.API.Models.Domain;
using CodePulse.API.Reposotories.Interface;
using Microsoft.EntityFrameworkCore;

namespace CodePulse.API.Reposotories.Implementation
{
    public class BlogPostRepository : IBlogPostRepository
    {
        private readonly ApplicationDbContext dbContext;

        public BlogPostRepository(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public async Task<BlogPost> CreateAsync(BlogPost blogPost)
        {
            await dbContext.BlogPosts.AddAsync(blogPost);
            await dbContext.SaveChangesAsync();
            return blogPost;
        }

        public async Task<BlogPost?> DeleteAsync(Guid Id)
        {
            var existingBlogPost = await dbContext.BlogPosts.Include(rec => rec.Categories).FirstOrDefaultAsync(rec => rec.Id == Id);
            if (existingBlogPost != null)
            {
               dbContext.BlogPosts.Remove(existingBlogPost);
                await dbContext.SaveChangesAsync();
                return existingBlogPost;
            }
            return null;
            
        }

        public async Task<IEnumerable<BlogPost>> GetAllAsync()
        {
            return await dbContext.BlogPosts.Include(rec=>rec.Categories).ToListAsync();
        }

        public async Task<BlogPost?> GetByIdAsync(Guid Id)
        {
            return await dbContext.BlogPosts.Include(rec=>rec.Categories).FirstOrDefaultAsync(rec=>rec.Id==Id);
        }

        public async Task<BlogPost?> GetByUrlHandleAsync(string urlHandle)
        {
            return await dbContext.BlogPosts.Include(rec => rec.Categories).FirstOrDefaultAsync(rec => rec.UrlHandle == urlHandle);
        }

        public async Task<BlogPost?> UpdateAsync(BlogPost blogPost)
        {
            var existingBlogPost =await dbContext.BlogPosts.Include(rec=>rec.Categories).FirstOrDefaultAsync(rec=>rec.Id==blogPost.Id);
            if (existingBlogPost == null)
            {
                return null;
            }
            dbContext.Entry(existingBlogPost).CurrentValues.SetValues(blogPost);
            existingBlogPost.Categories=blogPost.Categories;
            await dbContext.SaveChangesAsync();
            return blogPost;
        }
    }
}
