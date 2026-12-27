using System.Linq.Expressions;
using Core.Contract.DTOs;
using Core.Contract.DTOs.Door;
using Core.Contract.DTOs.Output;

namespace Core.Infrastructure.Projections;

public static class DoorProjections
{
    // Reusable projection expression for EF Core queries
    public static readonly Expression<Func<Persistences.Entities.Door, DoorDto>> ToDto = 
        x => new DoorDto(
  x.guid,
  x.name,
  x.type,
  new BaseDto(
    x.device.guid,
    x.device.name,
    x.device.vendor
  ),
  x.metadata,
  x.readers.Select(
    r => new ReaderDto(
      r.slot_no,
      r.mode,
      r.metadata,
      r.reader_direction,
      new BaseDto(
        r.device_module.guid,
        r.device_module.name,
        r.device_module.device.vendor
      )
    )
  ).ToList(),
  x.buzzer == null ? null : new BuzzerDto(
    x.buzzer.slot_no,
    x.buzzer.metadata,
    new BaseDto(
        x.buzzer.device_module.guid,
        x.buzzer.device_module.name,
        x.buzzer.device_module.device.vendor
      ),
      new BaseDto(
        x.buzzer.timezone.guid,
        x.buzzer.timezone.name
      ),
      x.buzzer.guid
  ),
  x.rexes.Select(x => new RexDto(
    x.slot_no,
    x.metadata,
    new BaseDto(
        x.device_module.guid,
        x.device_module.name,
        x.device_module.device.vendor
      ),
     x.timezone == null ? null : new BaseDto(
        x.timezone.guid,
        x.timezone.name,
        null
      )
  )).ToList(),
  x.sensor == null ? null : new SensorDto(
    x.sensor.slot_no,
    x.sensor.metadata,
    new BaseDto(
        x.sensor.device_module.guid,
        x.sensor.device_module.name,
        x.sensor.device_module.device.vendor
      )
  ),
  x.relay == null ? null : new RelayDto(
    x.relay.slot_no,
    x.relay.metadata,
    new BaseDto(
      x.relay.device_module.guid,
      x.relay.device_module.name,
      x.relay.device_module.device.vendor
    )
  ),
  x.follower_relay == null ? null : new RelayDto(
    x.follower_relay.slot_no,
    x.follower_relay.metadata,
    new BaseDto(
      x.follower_relay.device_module.guid,
      x.follower_relay.device_module.name,
      x.follower_relay.device_module.device.vendor
    )
  ),
   x.bg == null ? null : new BGDto(
    x.bg.slot_no,
    x.metadata,
    new BaseDto(
      x.bg.device_module.guid,
      x.bg.device_module.name,
      x.bg.device_module.device.vendor
    ),
    x.bg.guid
  ),
  x.extended_feature_type,
  x.interior_push_button == null ? null : new InteriorPushButtonDto(
    x.interior_push_button.slot_no,
    new BaseDto(
      x.interior_push_button.device_module.guid,
      x.interior_push_button.device_module.name,
      x.interior_push_button.device_module.device.vendor
    ),
    x.interior_push_button.metadata,
    x.interior_push_button.guid
  ),
  x.interior_push_button_output == null ? null : new InteriorPushButtonOutputDto(
    x.interior_push_button_output.slot_no,
    new BaseDto(
      x.interior_push_button_output.device_module.guid,
      x.interior_push_button_output.device_module.name,
      x.interior_push_button_output.device_module.device.vendor
    ),
    x.interior_push_button_output.metadata,
    x.interior_push_button_output.guid
  ),
  x.location == null ? null : new BaseDto(
    x.location.guid,
    x.location.name,
    null
  )
  ,
  x.is_active,
  x.is_default
);

    public static readonly Expression<Func<Persistences.Entities.Door,CommandDetailDto>> ToCommand = 
    x => new DoorCommandDetailDto(
        x.device.id,
        x.device.external_id ?? -1,
        x.device.mac,
        x.device.ip,
        -1,
        -1,
        x.device.vendor,
        x.location_id,
        x.id,
        x.external_id,
        x.altr_external_id,
        x.bg == null ? -1 : x.bg.external_id,
        x.buzzer == null ? -1 : x.buzzer.external_id
    );
}