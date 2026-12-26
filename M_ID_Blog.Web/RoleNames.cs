namespace M_ID_Blog.Web
{
    public static class RoleNames
    {
        public static string Display(string role) => role switch
        {
            "Admin" => "Yönetici",
            "Manager" => "Editör",
            "User" => "Üye",
            _ => role
        };
    }
}
