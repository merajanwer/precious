namespace Precious.Domain.Entities;

public sealed class StateRecord
{
    public int Id { get; set; }
    public string State { get; set; } = string.Empty;
}

public sealed class CityRecord
{
    public int Cid { get; set; }
    public string CityName { get; set; } = string.Empty;
    public int StateId { get; set; }
    public string StateName { get; set; } = string.Empty;
}

public sealed class VillageRecord
{
    public int Vid { get; set; }
    public string VillageName { get; set; } = string.Empty;
    public int CityId { get; set; }
    public string CityName { get; set; } = string.Empty;
    public int StateId { get; set; }
    public string StateName { get; set; } = string.Empty;
}
