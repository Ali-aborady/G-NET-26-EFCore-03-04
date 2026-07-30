using EF_Core_3_4.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace EF_Core_3_4.Models
{
    public class Transaction
    {
        public int TransactionId { get; set; }

        [Required]
        [MaxLength(40)]
        public string TransactionNumber { get; set; } = string.Empty;

        public DateTime TransactionDate { get; set; }

        public decimal Amount { get; set; }

        public TransactionType TransactionType { get; set; }

        [MaxLength(300)]
        public string? Note { get; set; }

        public int AccountId { get; set; }

        public Account Account { get; set; } = null!;
    }
}
