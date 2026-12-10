using ChattApp.Models;
using MongoDB.Driver;

namespace ChattApp.Repository;

public class ChatRepository : IChatRepository
{
    private readonly IMongoCollection<MessageData> _messageData;

    public ChatRepository(IMongoDatabase database)
    {
        _messageData = database.GetCollection<MessageData>("Messages");
    }

    // Save Message
    public async Task SavedMessageAsync(MessageData message)
    {
        await _messageData.InsertOneAsync(message);
    }

    // Get Recent Messages
    public async Task<List<MessageData>> GetRecentMessagesAsync(int count)
    {
        return await _messageData
            .Find(_ => true)
            .SortByDescending(x => x.Timestamp)
            .Limit(count)
            .ToListAsync();
    }

    // Get Chat History
    public async Task<List<MessageData>> GetChatHistoryAsync(string user1, string user2)
    {
        var filter = Builders<MessageData>.Filter.Or(
            Builders<MessageData>.Filter.And(
                Builders<MessageData>.Filter.Eq(x => x.Sender, user1),
                Builders<MessageData>.Filter.Eq(x => x.Receiver, user2)
            ),
            Builders<MessageData>.Filter.And(
                Builders<MessageData>.Filter.Eq(x => x.Sender, user2),
                Builders<MessageData>.Filter.Eq(x => x.Receiver, user1)
            )
        );

        return await _messageData
            .Find(filter)
            .SortBy(x => x.Timestamp)
            .ToListAsync();
    }
}