using System.Data;
using DAL;
using Microsoft.EntityFrameworkCore;
using Model;
using Model.Enums;
using Services.DTO.Posts;
using Services.Exceptions;
using Services.Interfaces;

namespace Services.Services
{
    public class ForumService : IForumService
    {
        private readonly IDbContextFactory<AppDbContext> _contextFactory;
        private readonly IAuthService _authService;

        public ForumService(IDbContextFactory<AppDbContext> contextFactory, IAuthService authService)
        {
            _contextFactory = contextFactory;
            _authService = authService;
        }

        private const ModerationStatus Accepted = ModerationStatus.Accepted;
        private const ModerationStatus Pending = ModerationStatus.Pending;

        private static string Validate(string text)
        {
            text = text.Trim();
            if (text.Length < 1 || text.Length > 4000 || text.Any(char.IsControl))
            {
                throw new BusinessException("Wpis powinien mieć od 1 do 4000 znaków w jednej linii.");
            }

            return text;
        }

        private void CheckReview(int? grade)
        {
            if (!_authService.SignedIn().IsReviewer)
            {
                throw new BusinessException("Tylko recenzent może ocenić film.");
            }

            if (grade == null || grade < 1 || grade > 10)
            {
                throw new BusinessException("Ocena musi być liczbą od 1 do 10.");
            }
        }

        private static IQueryable<Post> Published(AppDbContext context)
        {
            return context.Posts.Where(p => p.ModerationStatus == Accepted && p.Movie.IsActiveInCatalog);
        }

        private static IQueryable<Comment> VisibleComments(AppDbContext context)
        {
            return context.Comments.Where(c => c.ModerationStatus == Accepted
                && c.Post.ModerationStatus == Accepted && c.Post.Movie.IsActiveInCatalog);
        }

        public async Task<List<ForumEntry>> ReadAsync(int? movieId = null)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            var posts = Published(context);
            var comments = VisibleComments(context);
            if (movieId.HasValue)
            {
                posts = posts.Where(p => p.MovieId == movieId.Value);
                comments = comments.Where(c => c.Post.MovieId == movieId.Value);
            }

            return await QueryAsync(context, posts, comments);
        }

        public async Task<List<ForumEntry>> MyEntriesAsync()
        {
            int userId = _authService.SignedIn().Id;
            await using var context = await _contextFactory.CreateDbContextAsync();
            return await QueryAsync(context, context.Posts.Where(p => p.AuthorId == userId),
                context.Comments.Where(c => c.AuthorId == userId));
        }

        public async Task<List<ForumEntry>> PendingAsync()
        {
            _authService.RequireAdmin();
            await using var context = await _contextFactory.CreateDbContextAsync();
            return await QueryAsync(context, context.Posts.Where(p => p.ModerationStatus == Pending),
                context.Comments.Where(c => c.ModerationStatus == Pending && c.Post.ModerationStatus == Accepted));
        }

        private async Task<List<ForumEntry>> QueryAsync(AppDbContext context,
            IQueryable<Post> posts, IQueryable<Comment> comments)
        {
            int? me = _authService.CurrentUser?.Id;
            var entries = await posts
                .OrderByDescending(p => p.CreatedAt)
                .Select(p => new ForumEntry
                {
                    Type = EntryType.Post,
                    Id = p.Id,
                    PostId = null,
                    Movie = p.Movie.Title,
                    Author = p.Author.Username,
                    Content = p.Content,
                    Grade = p.Grade,
                    CreatedAt = p.CreatedAt,
                    Status = p.ModerationStatus,
                    Likes = context.PostLikes.Count(l => l.PostId == p.Id),
                    Liked = context.PostLikes.Any(l => l.PostId == p.Id && l.UserId == me)
                })
                .ToListAsync();

            var replies = await comments
                .OrderBy(c => c.CreatedAt)
                .Select(c => new ForumEntry
                {
                    Type = EntryType.Comment,
                    Id = c.Id,
                    PostId = c.PostId,
                    Movie = c.Post.Movie.Title,
                    Author = c.Author.Username,
                    Content = c.Content,
                    Grade = null,
                    CreatedAt = c.CreatedAt,
                    Status = c.ModerationStatus,
                    Likes = context.CommentLikes.Count(l => l.CommentId == c.Id),
                    Liked = context.CommentLikes.Any(l => l.CommentId == c.Id && l.UserId == me)
                })
                .ToListAsync();

            entries.AddRange(replies);
            return entries;
        }

        public async Task AddReviewAsync(int movieId, int grade, string content)
        {
            CheckReview(grade);
            int userId = _authService.SignedIn().Id;
            await using var context = await _contextFactory.CreateDbContextAsync();
            await using var transaction = await context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
            if (!await context.Movies.AnyAsync(m => m.Id == movieId && m.IsActiveInCatalog))
            {
                throw new BusinessException("Filmu nie ma w katalogu.");
            }

            if (await context.Posts.AnyAsync(p => p.MovieId == movieId && p.AuthorId == userId && p.Grade != null))
            {
                throw new BusinessException("Masz już recenzję tego filmu. Edytuj ją w swoich wpisach.");
            }

            context.Posts.Add(new Post
            {
                MovieId = movieId,
                AuthorId = userId,
                Grade = grade,
                Content = Validate(content),
                CreatedAt = DateTime.UtcNow,
                ModerationStatus = Pending
            });
            await context.SaveChangesAsync();
            await transaction.CommitAsync();
        }

        public async Task AddCommentAsync(int postId, string content)
        {
            int userId = _authService.SignedIn().Id;
            await using var context = await _contextFactory.CreateDbContextAsync();
            if (!await Published(context).AnyAsync(p => p.Id == postId))
            {
                throw new BusinessException("Recenzja nie jest dostępna.");
            }

            context.Comments.Add(new Comment
            {
                PostId = postId,
                AuthorId = userId,
                Content = Validate(content),
                CreatedAt = DateTime.UtcNow,
                ModerationStatus = Pending
            });
            await context.SaveChangesAsync();
        }

        public async Task EditAsync(EntryType type, int id, string content, int? grade)
        {
            int me = _authService.SignedIn().Id;
            content = Validate(content);
            await using var context = await _contextFactory.CreateDbContextAsync();
            if (type == EntryType.Post)
            {
                CheckReview(grade);
                var post = await context.Posts.SingleOrDefaultAsync(p => p.Id == id && p.AuthorId == me)
                    ?? throw new BusinessException("Nie znaleziono Twojej recenzji.");
                post.Grade = grade;
                post.Content = content;
                post.ModerationStatus = Pending;
            }
            else
            {
                var comment = await context.Comments.SingleOrDefaultAsync(c => c.Id == id && c.AuthorId == me)
                    ?? throw new BusinessException("Nie znaleziono Twojego komentarza.");
                comment.Content = content;
                comment.ModerationStatus = Pending;
            }

            await context.SaveChangesAsync();
        }

        public async Task DeleteAsync(EntryType type, int id)
        {
            var user = _authService.SignedIn();
            await using var context = await _contextFactory.CreateDbContextAsync();
            await using var transaction = await context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
            if (type == EntryType.Post)
            {
                var post = await context.Posts.FindAsync(id);
                if (post == null || (!user.IsAdmin && post.AuthorId != user.Id))
                {
                    throw new BusinessException("Nie możesz usunąć tej recenzji.");
                }

                await context.CommentLikes.Where(l => l.Comment.PostId == id).ExecuteDeleteAsync();
                await context.Comments.Where(c => c.PostId == id).ExecuteDeleteAsync();
                await context.PostLikes.Where(l => l.PostId == id).ExecuteDeleteAsync();
                context.Posts.Remove(post);
            }
            else
            {
                var comment = await context.Comments.FindAsync(id);
                if (comment == null || (!user.IsAdmin && comment.AuthorId != user.Id))
                {
                    throw new BusinessException("Nie możesz usunąć tego komentarza.");
                }

                await context.CommentLikes.Where(l => l.CommentId == id).ExecuteDeleteAsync();
                context.Comments.Remove(comment);
            }

            await context.SaveChangesAsync();
            await transaction.CommitAsync();
        }

        public async Task ModerateAsync(EntryType type, int id, bool approve)
        {
            _authService.RequireAdmin();
            var status = approve ? Accepted : ModerationStatus.Rejected;
            await using var context = await _contextFactory.CreateDbContextAsync();
            int updated;
            if (type == EntryType.Post)
            {
                updated = await context.Posts.Where(p => p.Id == id && p.ModerationStatus == Pending)
                    .ExecuteUpdateAsync(setters => setters.SetProperty(p => p.ModerationStatus, status));
            }
            else
            {
                updated = await context.Comments.Where(c => c.Id == id && c.ModerationStatus == Pending
                    && c.Post.ModerationStatus == Accepted)
                    .ExecuteUpdateAsync(setters => setters.SetProperty(c => c.ModerationStatus, status));
            }

            if (updated != 1)
            {
                throw new BusinessException("Ten wpis nie oczekuje na decyzję.");
            }
        }

        public async Task<bool> ToggleLikeAsync(EntryType type, int id)
        {
            int me = _authService.SignedIn().Id;
            await using var context = await _contextFactory.CreateDbContextAsync();
            bool added;
            if (type == EntryType.Post)
            {
                if (!await Published(context).AnyAsync(p => p.Id == id && p.AuthorId != me))
                {
                    throw new BusinessException("Możesz polubić tylko opublikowaną recenzję innej osoby.");
                }

                var like = await context.PostLikes.FindAsync(id, me);
                added = like == null;
                if (like == null)
                {
                    context.PostLikes.Add(new PostLike
                    {
                        PostId = id,
                        UserId = me
                    });
                }
                else
                {
                    context.PostLikes.Remove(like);
                }
            }
            else
            {
                if (!await VisibleComments(context).AnyAsync(c => c.Id == id && c.AuthorId != me))
                {
                    throw new BusinessException("Możesz polubić tylko opublikowany komentarz innej osoby.");
                }

                var like = await context.CommentLikes.FindAsync(id, me);
                added = like == null;
                if (like == null)
                {
                    context.CommentLikes.Add(new CommentLike
                    {
                        CommentId = id,
                        UserId = me
                    });
                }
                else
                {
                    context.CommentLikes.Remove(like);
                }
            }

            await context.SaveChangesAsync();
            return added;
        }
    }
}
