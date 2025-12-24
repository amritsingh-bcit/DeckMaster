using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace DeckMaster.Models;

    public sealed class RegisteredUser
    {
        [Key]
        public string Id { get; set; }
        [Microsoft.Build.Framework.Required] public string FirstName { get; set; } = string.Empty;
        [Microsoft.Build.Framework.Required] public string LastName { get; set; } = string.Empty;
        [Microsoft.Build.Framework.Required] public string Email { get; set; } = string.Empty;
    }