namespace Poker.Domain;

public class KafkaNotification
{
    public string Key { get; set; } = null!;

    public int Type { get; set; }
}
