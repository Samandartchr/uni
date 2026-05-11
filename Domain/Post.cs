using Google.Cloud.Firestore;
using Domain.User;

namespace Domain.Post;

[FirestoreData]
public class Post
{
    [FirestoreProperty]
    public double RandomValue { get; private set; } = Random.Shared.NextDouble();
    [FirestoreProperty]
    public string? AuthorID { get; set; }
    //[FirestoreProperty]
    public required UserPublic Author { get; set; }
    [FirestoreProperty]
    public string PostID { get; private set; } = Guid.NewGuid().ToString();
    [FirestoreProperty]
    public DateTime Timestamp { get; private set; } = DateTime.UtcNow;
    [FirestoreProperty]
    public string? ReplyToPostID { get; set; }
    [FirestoreProperty]
    public int? LikesNum { get; set; }
    [FirestoreProperty]
    public int? CommentsNum { get; set; }
    [FirestoreProperty]
    public required string Text { get; set; }
    //public string? ImageLink { get; set; }
    //public string? VideoLink { get; set; }
    //public string? AudioLink { get; set; }
    //public string? FileLink { get; set; }
}

[FirestoreData]
public class Like
{
    [FirestoreProperty]
    public string LikeID { get; private set; } = Guid.NewGuid().ToString();
    [FirestoreProperty]
    public required string PostID { get; set; }
    //[FirestoreProperty]
    public UserPublic? Liker { get; set; }
    [FirestoreProperty]
    public string? LikerID { get; set; }
}

[FirestoreData]
public class Comment
{
    [FirestoreProperty]
    public string CommentID { get; set; } = Guid.NewGuid().ToString();
    [FirestoreProperty]
    public required string PostID { get; set; }
    //[FirestoreProperty]
    public UserPublic? Commenter { get; set; }
    [FirestoreProperty]
    public string? CommenterID { get; set; }
    [FirestoreProperty]
    public required string Text { get; set; }
}