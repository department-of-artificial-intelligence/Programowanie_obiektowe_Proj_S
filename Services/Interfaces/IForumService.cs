using Services.DTO.Posts;

namespace Services.Interfaces
{
    public interface IForumService
    {
        Task<List<ForumEntry>> ReadAsync(int? movieId = null);
        Task<List<ForumEntry>> MyEntriesAsync();
        Task<List<ForumEntry>> PendingAsync();
        Task AddReviewAsync(int movieId, int grade, string content);
        Task AddCommentAsync(int postId, string content);
        Task EditAsync(EntryType type, int id, string content, int? grade);
        Task DeleteAsync(EntryType type, int id);
        Task ModerateAsync(EntryType type, int id, bool approve);
        Task<bool> ToggleLikeAsync(EntryType type, int id);
    }
}
