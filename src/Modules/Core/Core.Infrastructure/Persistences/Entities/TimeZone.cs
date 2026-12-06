using SharedKernel.Interfaces;

namespace Core.Infrastructure.Persistences.Entities;

public sealed class TimeZone : BaseEntity,IAuditableEntity
{
  public ICollection<TimeZoneInterval> timezone_intervals { get; set; } = default!;
  // Relation
  public ICollection<GroupComponent> group_components { get; set; } = default!;
  public ICollection<Rex> rexes {get; set; } = default!;
  public ICollection<Trigger> triggers {get; set; } = default!;
  public ICollection<Trigger> src_triggers {get; set; } = default!;
  public ICollection<ActionTarget> action_targets {get; set; } = default!;
  public ICollection<Buzzer> buzzers {get; set; } = default!;
  public TimeZone() { }
  public TimeZone(Domain.Entities.TimeZone d) : base(d.Guid,d.ExternalId,d.AltrExternalId)
  {
    name = d.Name;
    timezone_intervals = [.. d.IntervalIds.Select(
      x => new TimeZoneInterval(0, x)
    )];
    location_id = d.LocationId;
  }
}