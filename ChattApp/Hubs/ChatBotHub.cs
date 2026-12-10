using ChattApp.Models;
using ChattApp.Repository;
using Microsoft.AspNetCore.SignalR;

namespace ChattApp.Hubs;

public class ChatBotHub : Hub
{
    private readonly IChatRepository _chatRepository;

    public ChatBotHub(IChatRepository chatRepository)
    {
        _chatRepository = chatRepository;
    }

    // Send Message
    public async Task SendMessage(MessageData messageData)
    {
        if (messageData == null ||
            string.IsNullOrWhiteSpace(messageData.Sender) ||
            string.IsNullOrWhiteSpace(messageData.Receiver) ||
            string.IsNullOrWhiteSpace(messageData.Message))
        {
            throw new HubException("Invalid message data.");
        }

        messageData.Timestamp = DateTime.UtcNow;
        await _chatRepository.SavedMessageAsync(messageData);
        await Clients.All.SendAsync("ReceiveMessage", messageData);
    }

    // Get Recent Messages
    public async Task GetRecentMessages(int count = 20)
    {
        count = Math.Clamp(count, 1, 100);
        var messages = await _chatRepository.GetRecentMessagesAsync(count);
        await Clients.Caller.SendAsync("ReceiveRecentMessages", messages);
    }

    // Get Chat History
    public async Task GetChatHistory(string user1, string user2)
    {
        if (string.IsNullOrWhiteSpace(user1) || string.IsNullOrWhiteSpace(user2))
        {
            throw new HubException("Invalid user names.");
        }

        var history = await _chatRepository.GetChatHistoryAsync(user1, user2);
        await Clients.Caller.SendAsync("ReceiveChatHistory", history);
    }

    // User Connected
    public override async Task OnConnectedAsync()
    {
        await Clients.All.SendAsync("UserConnected", Context.ConnectionId);
        await base.OnConnectedAsync();
    }

    // User Disconnected
    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        await Clients.All.SendAsync("UserDisconnected", Context.ConnectionId);
        await base.OnDisconnectedAsync(exception);
    }
}