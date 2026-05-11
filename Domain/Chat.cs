using Domain.User;
using Google.Cloud.Firestore;

namespace Domain.Chat;

[FirestoreData]
public class Message
{
    [FirestoreProperty]
    public required string MessageID {get; set;} = Guid.NewGuid().ToString();
    [FirestoreProperty]
    public required string ChatID {get; set;}
    [FirestoreProperty]
    public required string SenderID {get; set;}
    [FirestoreProperty]
    public required DateTime Timestamp {get; set;}
    [FirestoreProperty]
    public required string Text {get; set;}
    //public string? ImageLink {get; set;}
    //public string? VideoLink {get; set;}
    //public string? AudioLink {get; set;}
    //public string? FileLink {get; set;}
}

[FirestoreData]
public class Chat
{
    [FirestoreProperty]
    public required string ChatID {get; set;} = Guid.NewGuid().ToString();
    [FirestoreProperty]
    public required List<string> Participants {get; set;}
    [FirestoreProperty]
    public required Dictionary<string, UserPublic> ParticipantDetails {get; set;}
    [FirestoreProperty]
    public Message? LastMessage {get; set;}
}