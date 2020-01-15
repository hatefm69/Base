using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Source.Entities.User;
using System;
using System.Collections.Generic;
using System.Text;

namespace Entities.AccountBank
{
    public class AccountBank : BaseEntity
    {
        public int User_Id { get; set; }
        public Source.Entities.User.User User { get; set; }

        public string AccountNumber { get; set; }
        public string AccountName { get; set; }
        /// <summary>
        /// International Bank Account Number 
        /// </summary>
        public string IBAN { get; set; }
        public string BankName { get; set; }
        public string CVV2 { get; set; }
        public string Exprestion { get; set; }
    }
    public class PostConfiguration : IEntityTypeConfiguration<AccountBank>
    {
        public void Configure(EntityTypeBuilder<AccountBank> builder)
        {
            builder.HasOne(x => x.User).WithOne(z => z.AccountBank).HasForeignKey<User>(c => c.AccountBank_ID);
        }
    }
}
