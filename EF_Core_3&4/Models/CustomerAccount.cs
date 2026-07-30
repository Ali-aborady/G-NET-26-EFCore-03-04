using EF_Core_3_4.Models.Enums;

namespace EF_Core_3_4.Models
{
    public class CustomerAccount
    {
        public int CustomerId { get; set; }

        public Customer Customer { get; set; } = null!;

        public int AccountId { get; set; }

        public Account Account { get; set; } = null!;

        public DateTime OwnershipStartDate { get; set; }

        public OwnershipType OwnershipType { get; set; }

        public AccountStatus AccountStatus { get; set; }
    }
}
