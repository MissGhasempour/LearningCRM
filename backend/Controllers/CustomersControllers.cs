using LearningCRM.Api.Contracts;
using LearningCRM.Api.Data;
using LearningCRM.Api.Models;
using LearningCRM.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using Microsoft.AspNetCore.Authorization;

namespace LearningCRM.Api.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/customers")]
    public class CustomersControllers : ControllerBase
    {
        /* private readonly List<Customer> _Cusotmers = new List<Customer>{ 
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

         };*/


        private readonly CustomerStore _store;

        /*  public CustomersControllers(CustomerStore store)
          {
              _store = store;
          }
        */

        private readonly AppDbContext _db;

        public CustomersControllers(AppDbContext db)
        {
            _db = db;
            _store = new CustomerStore();
        }

        /* [HttpGet]
         public async Task <ActionResult<List<Customer>>> GetAllCustomers() 
         {
             var customers = await _db.Customers.AsNoTracking().OrderBy(customer => customer.Id).ToListAsync();

             return Ok(customers);
         }*/

        [Route("api/customers")]
        [HttpGet("{id:int}")]
        public async Task<ActionResult<Customer>> GetCustomerById(int id)
        {
            var customer = await _db.Customers.AsNoTracking().FirstOrDefaultAsync(Customer => Customer.Id == id);

            if (customer == null) {
                return NotFound(new
                {
                    message = "Not customer found. "
                });
            }

            return Ok(customer);
        }


        [HttpPost]
        public async Task<ActionResult<Customer>> Creat([FromBody] CreateCustomerRequest request) {
            // var nextId = _store.Customers.Count == 0  ? 1 : _store.Customers.Max(Customer => Customer.Id) + 1;
            var phoneNumber = request.PhoneNumber.Trim();

            var phoneExists = await _db.Customers.AnyAsync(customer => customer.PhoneNumber == phoneNumber);

            if (phoneExists) {

                return Conflict(
                    new { message = "مشتری دیگری با این شماره تمماس ثبت شده هست ." }
                    );
            };
            var customer = new Customer {

                FullName = request.FullName.Trim(),
                PhoneNumber = request.PhoneNumber.Trim(),
                Email = request.Email?.Trim(),
                IsActive = true,
            };

            _db.Customers.Add(customer);
            try
            {
                await _db.SaveChangesAsync();
            }
            catch (DbUpdateException ex) when (
    ex.InnerException is SqlException sqlException
    && (sqlException.Number == 2601 || sqlException.Number == 2627)
)

            {

                return Conflict(new
                {
                    message = "مشتری دیگری با این شماره تماس ثبت شده است."
                });
            }

            return CreatedAtAction(
              nameof(GetCustomerById),
              new { id = customer.Id },
              customer);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<Customer>> Update(
    int id,
    [FromBody] UpdateCustomerRequest request)
        {
            var customer = await _db.Customers.FirstOrDefaultAsync(customer => customer.Id == id);

            if (customer == null)
            {
                return NotFound(
                    new {
                        message = "مشتری پیدا نشد."
                    });
            }

            var phoneNumber = request.PhoneNumber.Trim();

            var phoneExists = await _db.Customers.AnyAsync(
                other => other.PhoneNumber == phoneNumber
                    && other.Id != id
            );

            if (phoneExists)
            {
                return Conflict(new
                {
                    message = "مشتری دیگری با این شماره تماس ثبت شده است."
                });
            }

            customer.FullName = request.FullName.Trim();

            customer.Email = string.IsNullOrWhiteSpace(request.Email)
                ? null
                : request.Email.Trim();

            customer.PhoneNumber = phoneNumber;

            customer.IsActive = request.IsActive!.Value;

            try
            {
                await _db.SaveChangesAsync();
            }
            catch (DbUpdateException ex) when (
   ex.InnerException is SqlException sqlException
   && (sqlException.Number == 2601 || sqlException.Number == 2627)
)
            {
                return Conflict(new
                {
                    message = "مشتری دیگری با این شماره تماس ثبت شده است."
                });
            }
            return Ok(customer);

        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id) {

            var customer = await _db.Customers.FirstOrDefaultAsync(customer => customer.Id == id);

            if (customer == null)
            {
                return NotFound(new { message = "Customer not found." });
            }

            _db.Customers.Remove(customer);

            await _db.SaveChangesAsync();

            return NoContent();
        }


        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] string? search = null, int page = 1, int pageSize = 10) {

            if (page < 1)
            {
                page = 1;
                //return BadRequest(new
                //{
                //    message = "شماره صفحه باید حداقل 1 باشد."
                //});
            }

            if (pageSize < 1 || pageSize > 100) {
                
                return BadRequest(new
                {
                    message = "تعداد رکوردهای هر صفحه بین 10 تا 100 هست ."
                });
            }

            var skip = ((long)page - 1) * pageSize;

            if (skip > int.MaxValue) {
                return BadRequest(new
                {
                    message = "شماره صفحه بیش از حد بزرگ هست ."
                });
            }
            var query = _db.Customers.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var searchText = search.Trim();

                query = query.Where(customer => customer.FullName.Contains(searchText) || customer.PhoneNumber.Contains(searchText));
                
            }

            var totalCount = await query.CountAsync();

            var customers = await query.OrderBy(customer => customer.Id).Skip((int)skip).Take(pageSize).ToListAsync();
            
            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

            return Ok(new{
                items = customers,
                totalCount,
                page,
                pageSize,
                totalPages
            });

        }
    }
}
