using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrderManagement.Api.Data;
using OrderManagement.Api.DTOs;
using OrderManagement.Api.DTOs.Common;
using OrderManagement.Api.Models;

namespace OrderManagement.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomersController(ApplicationDbContext dbContext) : ControllerBase
    {
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<CustomerResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<PagedResponse<CustomerResponseDto>>> GetCustomers(int? lastCustomerId=null, int pageSize=10,     //Get all customers
            CancellationToken cancellationToken = default)      
        {
            if(pageSize <= 0 || pageSize > 100)
            {
                return BadRequest("Invalid pagination parameters.");
            }

            var query = dbContext.Customers.AsNoTracking();
            if (lastCustomerId.HasValue)
            {
                query = query.Where(c => c.CustomerId > lastCustomerId.Value);
            }

            var customers = await query
                .OrderBy(c => c.CustomerId)
                .Take(pageSize+1)   //to check if another page exists
                .Select(c => new CustomerResponseDto (
                    c.CustomerId,
                    c.Name,
                    c.Email
                ))
                .ToListAsync(cancellationToken);  //SQL starts executing now

            bool hasMore = customers.Count > pageSize;  //true => then next page exists
            var items = customers.Take(pageSize).ToList();
            int? nextCursor = hasMore ? items.Last().CustomerId : null;

            var response = new PagedResponse<CustomerResponseDto>
            {
                Items = items,
                PageSize = pageSize,
                NextCursor = nextCursor
            };

            return Ok(response);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> CreateCustomer(CreateCustomerRequestDto customer, CancellationToken cancellationToken=default)  //Add new customer
        {
            var newCustomer = new Customer
            {
                Name = customer.Name,
                Email = customer.Email
            };

            await dbContext.AddAsync(newCustomer, cancellationToken);
            await dbContext.SaveChangesAsync(cancellationToken);

            return CreatedAtAction(
                nameof(GetCustomerById),
                new { id = newCustomer.CustomerId},
                new CustomerResponseDto
                    (
                       newCustomer.CustomerId, 
                       newCustomer.Name, 
                       newCustomer.Email
                    ));
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<CustomerResponseDto>> GetCustomerById(int id, CancellationToken cancellationToken=default)   //Get a customer by ID
        {
            var customer = await dbContext.Customers
                    .AsNoTracking()
                    .Where(c=>c.CustomerId==id)
                    .Select(c=> new CustomerResponseDto
                    (
                       c.CustomerId,
                       c.Name,
                       c.Email
                    ))
                    .FirstOrDefaultAsync(cancellationToken);

            if (customer == null) return NotFound();
            return Ok(customer);
        }
    }
}