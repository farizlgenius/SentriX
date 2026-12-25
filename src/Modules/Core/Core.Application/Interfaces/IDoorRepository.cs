using Core.Contract.DTOs.Area;
using Core.Contract.DTOs.Door;
using Core.Domain.Entities;
using SharedKernel.Domain;
using SharedKernel.Enums;

namespace Core.Application.Interfaces;

public interface IDoorRepository : IRepository<DoorDto, Door>
{
      Task<bool> CheckRelationAsync(Guid guid, CancellationToken ct = default);
      Task<Dictionary<Guid, int>> GetDoorIdsMapGuidsAsync(IEnumerable<Guid> guids, CancellationToken ct = default);
     Task<IEnumerable<(Guid guid, int id, string mac, string ip, Vendor vendor,short external_id)>> GetDetailsByGuidAsync(IEnumerable<Guid> guids, CancellationToken ct = default);
      Task<IEnumerable<DoorDto>> GetByMacAsync(string mac,CancellationToken ct = default);
      Task<IEnumerable<int>> GetIdsByGuidsAsync(IEnumerable<Guid> guids,CancellationToken ct = default);
      Task<short> GetFreeExeternalIdByMacAsync(string mac,int max, IEnumerable<short>? exception = null, CancellationToken ct = default);
      Task<IEnumerable<short>> GetExternalIdRangeByGuidAsync(Guid guid,CancellationToken ct = default);
      Task<string> GetNameByExternalIdAndMacAndVendorQuery(short externalId,string mac,Vendor vendor,CancellationToken ct = default);
      Task<string> GetBreakGlassNameByExternalIdAndMacAndVendorQuery(short externalId,string mac,Vendor vendor,CancellationToken ct = default);
      Task<string> GetBuzzerNameByExternalIdAndMacAndVendorQuery(short externalId,string mac,Vendor vendor,CancellationToken ct = default);
      Task<Guid> GetGuidByExternalIdAndMacAndVendorAsync(short externalId,string mac,Vendor vendor,CancellationToken ct = default);
      Task UpdateAreaAndAntipassbackAsync(DoorAreaDto dto,int toArea,int fromArea,CancellationToken ct =default);
      Task<IEnumerable<OptionDto>> GetOptionByLocationAsync(Guid guid,CancellationToken ct = default);
      Task<IEnumerable<OptionDto>> GetOptionByDeviceAsync(Guid guid,CancellationToken ct = default);
      Task AddAsync(Door domain,IEnumerable<Trigger> trigger,CancellationToken ct = default);
     Task<(short? BuzzerExternalId,short? BuzzerOnTriggerExternalId, short? BuzzerOnProcedureExternalId, short? BuzzerOffTriggerExternalId, short? BuzzerOffProcedureExternalId)> GetBuzzerByGuidAsync(Guid guid, CancellationToken ct = default);
     Task<short?> GetBgExternalIdByGuidAsync(Guid guid,CancellationToken ct = default);
     Task<short?> GetBuzzerExternalIdByGuidAsync(Guid guid,CancellationToken ct = default);
}