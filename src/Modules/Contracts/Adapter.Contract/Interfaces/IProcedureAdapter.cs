using SharedKernel.Enums;

namespace Adapter.Contract.Interfaces;

public interface IProcedureAdapter
{
     Task AddBuzzerOnAsync(
          string mac,
          string ip,
          short deivceId,
          short procId,
          short componentExternalId,
          CancellationToken ct = default
     );

     Task AddBuzzerOffAsync(
          string mac,
          string ip,
          short deivceId,
          short procId,
          short componentExternalId,
          CancellationToken ct = default
     );
     Task AddProcedureAsync(
          string mac, 
          string ip,
          short deviceId,
          short procId, 
          IEnumerable<(ActionType type,string? metadata,short? externalId,short sequence)> actions,
          CancellationToken ct = default
     );
     Task DeleteProcedureAsync(
          string mac,
          string ip,
          short deviceId,
          short procId,
          CancellationToken ct = default
     );


}