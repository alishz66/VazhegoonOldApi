using System;
using System.Collections.Generic;
using System.Text;

namespace Vazhegoon.Business.Interop.Models
{
    public class UserModel
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string Email { get; set; }
        public string LastName { get; set; }
        public string Mobile { get; set; }
        public string Username { get; set; }
        public string PasswordStr { get; set; }
        public int Coin { get; set; }
        public int WinPoint { get; set; }

        public bool IsBot { get; set; }
    }
}
