using Domain.User;
using Google.Cloud.Firestore;
using FirebaseAdmin;
using FirebaseAdmin.Auth;

namespace Infrastructure.UserRepo;

public class UserRepo
{
    private readonly FirestoreDb _firestoreDb;
    private readonly FirebaseAuth _auth;
    public UserRepo(FirestoreDb firestoreDb, FirebaseAuth auth)
    {
        _firestoreDb = firestoreDb;
        _auth = auth;
    }
    public async Task<bool> CreateUserAsync(UserRegister user, string id)
    {
        DocumentReference docRef = _firestoreDb.Collection("users").Document(id);
        UserPublic userPublic = new UserPublic
        {
            ID = id,
            Name = user.Name,
            Email = user.Email
        };
        await docRef.SetAsync(userPublic);
        return true;
    }
    public async Task<string> GetIdAsync(string token)
    {
        FirebaseToken decodedToken = await _auth.VerifyIdTokenAsync(token);
        return decodedToken.Uid;
    }
    public async Task<UserPublic?> GetUserPublicAsync(string id)
    {
        DocumentReference docRef = _firestoreDb.Collection("users").Document(id);
        DocumentSnapshot snapshot = await docRef.GetSnapshotAsync();
        if (snapshot.Exists)
        {
            UserPublic user = snapshot.ConvertTo<UserPublic>();
            return user;
        }
        else
        {
            return null;
        }
    }
    public async Task<User?> GetUserAsync(string id)
    {
        DocumentReference docRef = _firestoreDb.Collection("users").Document(id);
        DocumentSnapshot snapshot = await docRef.GetSnapshotAsync();
        if (snapshot.Exists)
        {
            User user = snapshot.ConvertTo<User>();
            return user;
        }
        else
        {
            return null;
        }
    }
    public async Task<User?> PostUserAsync(User user, string uid)
    {
        DocumentReference docRef = _firestoreDb.Collection("users").Document(uid);
        await docRef.SetAsync(user);
        return user;
    }
}