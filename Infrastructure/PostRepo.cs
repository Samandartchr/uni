using Domain.Post;
using Google.Cloud.Firestore;
using FirebaseAdmin;
using FirebaseAdmin.Auth;
using Domain.User;

namespace Infrastructure.PostRepo;

public class PostRepo
{
    private readonly FirestoreDb _db;

    public PostRepo(FirestoreDb firestoreDb)
    {
        _db = firestoreDb;
    }

    public async Task<List<Post>> GetPostsAsync(int limit)
    {
        double random = Random.Shared.NextDouble();

        QuerySnapshot snapshot = await _db
            .Collection("posts")
            .OrderBy("RandomValue")
            .StartAt(random)
            .Limit(limit)
            .GetSnapshotAsync();

        List<Post> posts = new();

        foreach (DocumentSnapshot document in snapshot.Documents)
        {
            if (document.Exists)
            {
                Post p = document.ConvertTo<Post>();

                DocumentReference docRef = _db
                    .Collection("users")
                    .Document(p.AuthorID);

                DocumentSnapshot s = await docRef.GetSnapshotAsync();

                if (s.Exists)
                {
                    p.Author = s.ConvertTo<UserPublic>();
                }

                posts.Add(p);
            }
        }

        return posts;
    }

    public async Task<Post> AddPostAsync(Post post, string id)
    {
        post.AuthorID = id;
        DocumentReference docRef = _db.Collection("posts").Document(post.PostID);
        await docRef.SetAsync(post);
        DocumentReference secDocRef = _db.Collection("users").Document(id).Collection("posts").Document(post.PostID);
        await secDocRef.SetAsync(post);
        return post;
    }

    public async Task LikePostAsync(Like like, string userId)
    {
        DocumentReference postRef = _db.Collection("posts").Document(like.PostID);
        DocumentSnapshot postSnap = await postRef.GetSnapshotAsync();
        string authorId = postSnap.GetValue<string>("AuthorID");
        DocumentReference userPostRef = _db.Collection("users").Document(userId).Collection("likes").Document(like.LikeID);
        DocumentReference myPostRef = _db.Collection("users").Document(authorId).Collection("posts").Document(like.PostID);
        like.LikerID = userId;
        await postRef.UpdateAsync("LikesNum", FieldValue.Increment(1));
        await myPostRef.UpdateAsync("LikesNum", FieldValue.Increment(1));
        await userPostRef.SetAsync(like);
    }

    public async Task<List<Comment>> GetCommentsAsync(string postId)
    {
        QuerySnapshot snapshot = await _db
            .Collection("posts")
            .Document(postId)
            .Collection("comments")
            .GetSnapshotAsync();
        List<Comment> comments = new();
        foreach (DocumentSnapshot document in snapshot.Documents)
        {
            if (document.Exists)
            {
                Comment c = document.ConvertTo<Comment>();
                DocumentReference docRef = _db
                    .Collection("users")
                    .Document(c.CommenterID);
                DocumentSnapshot s = await docRef.GetSnapshotAsync();
                if (s.Exists)
                {
                    c.Commenter = s.ConvertTo<UserPublic>();
                }
                comments.Add(c);
            }
        }
        return comments;
    }

    public async Task AddCommentAsync(Comment comment, string userId)
    {
        DocumentReference postRef = _db.Collection("posts").Document(comment.PostID);
        DocumentSnapshot postSnap = await postRef.GetSnapshotAsync();
        string authorId = postSnap.GetValue<string>("AuthorID");
        DocumentReference myPostRef = _db.Collection("users").Document(authorId).Collection("posts").Document(comment.PostID);
        comment.CommenterID = userId;
        await postRef.UpdateAsync("CommentsNum", FieldValue.Increment(1));
        await postRef.Collection("comments").Document(comment.CommentID).SetAsync(comment);
        await myPostRef.Collection("comments").Document(comment.CommentID).SetAsync(comment);
        await myPostRef.UpdateAsync("CommentsNum", FieldValue.Increment(1));
    }

    public async Task<List<Post>> GetMyPostsAsync(string userId)
    {
        QuerySnapshot snapshot = await _db
            .Collection("users")
            .Document(userId)
            .Collection("posts")
            .GetSnapshotAsync();
        List<Post> posts = new();
        foreach (DocumentSnapshot document in snapshot.Documents)
        {
            if (document.Exists)
            {
                Post p = document.ConvertTo<Post>();
                DocumentReference docRef = _db
                    .Collection("users")
                    .Document(p.AuthorID);
                DocumentSnapshot s = await docRef.GetSnapshotAsync();
                if (s.Exists)
                {
                    p.Author = s.ConvertTo<UserPublic>();
                }
                posts.Add(p);
            }
        }
        return posts;
    }

    public async Task<List<Post>> GetLikedPostsAsync(string userId)
    {
        QuerySnapshot snapshot = await _db
            .Collection("users")
            .Document(userId)
            .Collection("likes")
            .GetSnapshotAsync();
        List<Post> posts = new();
        foreach (DocumentSnapshot document in snapshot.Documents)
        {
            if (document.Exists)
            {
                Like l = document.ConvertTo<Like>();
                DocumentReference postRef = _db.Collection("posts").Document(l.PostID);
                DocumentSnapshot postSnap = await postRef.GetSnapshotAsync();
                if (postSnap.Exists)
                {
                    Post p = postSnap.ConvertTo<Post>();
                    DocumentReference docRef = _db
                        .Collection("users")
                        .Document(p.AuthorID);
                    DocumentSnapshot s = await docRef.GetSnapshotAsync();
                    if (s.Exists)
                    {
                        p.Author = s.ConvertTo<UserPublic>();
                    }
                    posts.Add(p);
                }
            }
        }
        return posts;
    }
}