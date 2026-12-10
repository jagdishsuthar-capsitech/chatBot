using ChattApp.Models;

namespace ChattApp.Repository;

public interface IChatRepository
{
    Task SavedMessageAsync(MessageData message);
    Task<List<MessageData>> GetRecentMessagesAsync(int count);
    Task<List<MessageData>> GetChatHistoryAsync(string user1, string user2);
}