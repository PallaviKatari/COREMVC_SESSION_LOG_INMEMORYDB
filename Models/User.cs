namespace COREMVC_SESSION_LOG_INMEMORYDB.Models
{
    namespace YourApp.Models
    {
        public class User
        {
            public int Id { get; set; }
            public string Username { get; set; } = "";
            public string Password { get; set; } = ""; // plaintext here for demo only — hash in production
            public string Role { get; set; } = "User";
            public string FullName { get; set; } = "";
        }
    }
}
