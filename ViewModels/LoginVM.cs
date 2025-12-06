using System.ComponentModel.DataAnnotations;

namespace COREMVC_SESSION_LOG_INMEMORYDB.ViewModels
{
    public class LoginVM
    {
        [Required(ErrorMessage = "Username required")]
        public string Username { get; set; } = "";

        [Required(ErrorMessage = "Password required")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = "";

        public bool RememberMe { get; set; }
    }
}
