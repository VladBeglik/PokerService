namespace Poker.Domain;
public class UserAssociation
{
    public int Id { get; set; }
    public string UserId { get; set; } = null!;

    public int? AssociationId { get; set; }

    public double VpipPercent { get; set; }
}
