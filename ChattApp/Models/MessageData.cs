using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.ComponentModel.DataAnnotations;

namespace ChattApp.Models;

public class MessageData
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    [Required]
    [BsonElement("sender")]
    public string Sender { get; set; } = null!;

    [Required]
    [BsonElement("message")]
    public string Message { get; set; } = null!;

    [Required]
    [BsonElement("receiver")]
    public string Receiver { get; set; } = null!;

    [BsonElement("timestamp")]
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}