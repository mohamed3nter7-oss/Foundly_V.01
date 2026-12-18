namespace Foundly_V._01.Models
{
    // Role names in one place, so [Authorize(Roles = Roles.Admin)] can't be misspelled.
    public static class Roles
    {
        public const string Admin = "Admin";
        public const string User = "User";
    }
}
