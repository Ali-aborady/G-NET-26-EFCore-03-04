using EF_Core_3_4.Models.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace EF_Core_3_4.Models
{
    public class Account
    {
        public int AccountId { get; set; }

        [Required]
        [MaxLength(30)]
        public string AccountNumber { get; set; } = string.Empty;

        public decimal CurrentBalance { get; set; }

        public AccountType AccountType { get; set; }

        public DateTime OpeningDate { get; set; }

        public int BranchId { get; set; }

        public Branch Branch { get; set; } = null!;

        public ICollection<CustomerAccount> CustomerAccounts { get; set; } = new List<CustomerAccount>();

        public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
    }
}
