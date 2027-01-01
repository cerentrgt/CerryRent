namespace Core.Utilities.Security
{
    public interface ICurrentUser
    {
        // Giriş yapılmamışsa null döner.
        int? Id { get; }
        bool IsInRole(string role);
    }
}
