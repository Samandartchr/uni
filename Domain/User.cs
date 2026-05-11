using Google.Cloud.Firestore;

namespace Domain.User;

[FirestoreData]
public class UserRegister
{
    [FirestoreProperty]
    public required string Name { get; set; }
    [FirestoreProperty]
    public required string Email { get; set; }
}

[FirestoreData]
public class UserPublic: UserRegister
{
    [FirestoreProperty]
    public string? ProfileImageLink {get; set;} = default;
    [FirestoreProperty]
    public required string ID { get; set; }
    [FirestoreProperty]
    public string? Specialization { get; set; }
    [FirestoreProperty]
    public int? Grade { get; set; }
}

[FirestoreData]
public class User: UserPublic
{
    [FirestoreProperty]
    public string? Bio { get; set; }
    [FirestoreProperty]
    public List<string>? Goals { get; set; }
    [FirestoreProperty]
    public List<string>? Interests { get; set; }
    [FirestoreProperty]
    public List<string>? VisitersIDs { get; set; }
    [FirestoreProperty]
    public List<string>? Requests { get; set; }
    [FirestoreProperty]
    public List<string>? Friends { get; set; }
    [FirestoreProperty]
    public List<string>? Chats { get; set; }
    [FirestoreProperty]
    public List<string>? Posts { get; set; }
}