using ChattApp.Repository;
using Microsoft.AspNetCore.Http;
using ZstdSharp.Unsafe;
using Microsoft.AspNetCore.Mvc;

namespace ChattApp.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChatController : ControllerBase
    {
        private readonly IChatRepository _chatRepository;

        public ChatController(IChatRepository chatRepository)
        {
            _chatRepository = chatRepository;
        }

        [HttpGet("recent")]
        public async Task<IActionResult> GetRecent([FromQuery] int count = 10)
        {
            var messages = await _chatRepository.GetRecentMessagesAsync(count);
            return Ok(messages);
        }

        [HttpGet("history")]
        public async Task<IActionResult> GetHistory([FromQuery] string user1, [FromQuery] string user2)
        {
            var history = await _chatRepository.GetChatHistoryAsync(user1, user2);
            return Ok(history);
        }
    }
}
