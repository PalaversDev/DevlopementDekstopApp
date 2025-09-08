namespace Palavers.Desktop.Ref;

public class ApiEndpoint
{
    public static string BaseUrl = "https://api.palavers.app/";
    public static string SignUp = "Account/CreateAccount";
    public static string SignIn = "Account/Signin";
    public static string SignInToken = "Account/GetNewToken";
    public static string MeFriends = "User/@me/friends";
    public static string MePrivateChannels = "User/@me/privateChannels";
    public static string MeServers = "User/@me/servers";
    public static string Me = "User/@me/@";
    public static string AddFriend = "User/Friends/add";
    public static string GetMessage = "TextChannel/GetMessagesById/";
    public static string SendMessage = "TextChannel/SendMessage";
    public static string GetServer = "Server/GetServer/";
    public static string GetUsers = "Server/GetUsers/";
    public static string GetRoles = "Server/GetRoles/";
    public static string GetCategories = "Server/GetCategories/";
}
}