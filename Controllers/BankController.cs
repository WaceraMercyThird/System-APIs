using Microsoft.AspNetCore.Mvc;
using Banking.Application.Services;

namespace Banking.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AccountsController : ControllerBase
    {
        private readonly AccountService _service;

        public AccountsController(AccountService service)
        {
            _service = service;
        }

        [HttpPost("create")]
        public IActionResult Create(string ownerName, decimal initialBalance)
        {
            var account = _service.CreateAccount(ownerName, initialBalance);
            return Ok(account);
        }

        [HttpPost("{id}/deposit")]
        public IActionResult Deposit(Guid id, decimal amount)
        {
            try
            {
                _service.Deposit(id, amount);
                return Ok("Deposit successful");
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }


        [HttpPost("{id}/withdraw")]
        public IActionResult Withdraw(Guid id, decimal amount)
        {
            _service.Withdraw(id, amount);
            return Ok();
        }
    }
}
