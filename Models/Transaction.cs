using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace DeckMaster.Models;

public class Transaction
{
    [Key]
    public int Id { get; set; }

    public string TransactionId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public string? PayerName { get; set; }
    public string? Email { get; set; }
    public decimal Amount { get; set; }
    public string MOP { get; set; }

    // Identity link
    /*public string UserId { get; set; }
    public IdentityUser User { get; set; }*/

}