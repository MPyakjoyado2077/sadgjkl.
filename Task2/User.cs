public class User
{
    public string FirstName{get;set;} = string.Empty;
    public string LastName{get;set;} = string.Empty;
    public string UserName{get;set;} = string.Empty;
    public string Password{get;set;} = string.Empty;
    public bool IsLoggedIn{get;set;}

    public void Login(string username , string password)
    {
        if (username == password)
        {IsLoggedIn = true;
        System.Console.WriteLine("User true");}
        else
        {System.Console.WriteLine("User false");}
    }
    public void LogOut()
    {IsLoggedIn = false;}
    public string GetFullInfo()
    {return $"{FirstName} {LastName} - {IsLoggedIn}";}
}