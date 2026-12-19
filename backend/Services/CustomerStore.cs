using LearningCRM.Domain.Entities;

namespace LearningCRM.Api.Services
{
    public class CustomerStore
    {
        public readonly List<Customer> Customers = new List<Customer>{
             new Customer
             {
                 Id = 1,
                 FullName = "علی رضایی",
                 PhoneNumber = "09123456789",
                 Email = null,
                 IsActive = true
             },
             new Customer
             {
                 Id = 2,
                 FullName = "سارا احمدی",
                 PhoneNumber = "09121234567",
                 Email = "sara@example.com",
                 IsActive = true
             }

         };
    }
}
