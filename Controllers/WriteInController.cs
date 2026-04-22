using System.Text.Json.Nodes;
using MassTransit;
using Microsoft.AspNetCore.Mvc;
using MyMessages;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace RabbitTest.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class WriteInController : ControllerBase
    {
        private readonly IPublishEndpoint _publishEndpoint;

        // 通过构造函数注入 MassTransit 的发布端点
        public WriteInController(IPublishEndpoint publishEndpoint)
        {
            _publishEndpoint = publishEndpoint;
        }

        [HttpPost]
        public async Task<IActionResult> Save([FromBody] JsonObject Jobt)
        {
            string formcode = Jobt["formcode"]?.GetValue<string>() ?? string.Empty;

            var message = new Message
            {
                Code = formcode,
                Timestamp = DateTime.UtcNow,
                Id = Guid.NewGuid()
            };
            await _publishEndpoint.Publish(message);

            Guid id = Guid.NewGuid();
            DateTime timestamp = DateTime.UtcNow;

            var response = new JsonObject
            {
                ["Id"] = message.Id,
                ["Timestamp"] = message.Timestamp,
                ["Code"] = message.Code
            };
            return Ok(response);
        }

    }
}
