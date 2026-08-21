using Microsoft.AspNetCore.Mvc;
using TechnicalQuestions.Application.Common;
using TechnicalQuestions.Application.DTOs.Customers;
using TechnicalQuestions.Application.Interfaces;

namespace TechnicalQuestions.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public sealed class CustomersController(ICustomerService customerService) : ControllerBase
    {
        /// <summary>Returns a paginated, optionally-filtered list of customers.</summary>
        /// <param name="queryParameters">Page number/size and an optional free-text search term.</param>
        [HttpGet]
        [ProducesResponseType(typeof(PagedResult<CustomerDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<PagedResult<CustomerDto>>> GetCustomers(
            [FromQuery] CustomerQueryParameters queryParameters,
            CancellationToken cancellationToken)
        {
            var result = await customerService.GetCustomersAsync(queryParameters, cancellationToken);
            return Ok(result);
        }

        /// <summary>Returns a single customer by id.</summary>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(CustomerDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<CustomerDto>> GetCustomerById(int id, CancellationToken cancellationToken)
        {
            var customer = await customerService.GetCustomerByIdAsync(id, cancellationToken);
            return Ok(customer);
        }

        /// <summary>Creates a new customer.</summary>
        [HttpPost]
        [ProducesResponseType(typeof(CustomerDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<CustomerDto>> CreateCustomer(
            [FromBody] CreateCustomerRequest request,
            CancellationToken cancellationToken)
        {
            var created = await customerService.CreateCustomerAsync(request, cancellationToken);
            return CreatedAtAction(nameof(GetCustomerById), new { id = created.Id }, created);
        }

        /// <summary>Updates an existing customer.</summary>
        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(CustomerDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<CustomerDto>> UpdateCustomer(int id,
            [FromBody] UpdateCustomerRequest request,
            CancellationToken cancellationToken)
        {
            var updated = await customerService.UpdateCustomerAsync(id, request, cancellationToken);
            return Ok(updated);
        }

        /// <summary>Soft-deletes a customer (the record is retained but excluded from all reads).</summary>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteCustomer(int id, CancellationToken cancellationToken)
        {
            await customerService.DeleteCustomerAsync(id, cancellationToken);
            return NoContent();
        }
    }
}
