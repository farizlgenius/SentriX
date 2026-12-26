using Adapter.Contract.Interfaces;
using Core.Application.Interfaces;
using Core.Contract.DTOs.CardFormat;
using Core.Contract.Interfaces;
using Core.Domain.Entities;
using SharedKernel.Domain;
using SharedKernel.Enums;
using SharedKernel.Exceptions;

namespace Core.Application.Services;

public sealed class CardFormatService(
      IDeviceRepository device,
      ICardFormatRepository card,
      IAdapterFactory adapter
      ) : ICardFormat
{
      public async Task<Guid> CreateAsync(CreateCardFormatDto dto, CancellationToken ct = default)
      {
            // Check the duplicate name
            if(await card.IsAnyByNameAsync(dto.Name,ct))
                  throw new DuplicateException(EntityType.CARDFORMAT.ToString(),"Name");

            var externalId = await card.GetFreeExternalIdAsync(8,[],ct);

            var d = new CardFormat(
                  dto.Name,
                  dto.Fac,
                  dto.Offset,
                  dto.Flag,
                  dto.Bits,
                  dto.EvenParityLen,
                  dto.EvenParityLoc,
                  dto.OddParityLen,
                  dto.OddParityLoc,
                  dto.FacLen,
                  dto.FacLoc,
                  dto.CardNoLen,
                  dto.CardNoLoc,
                  dto.IssueCodeLen,
                  dto.IssueCodeLoc,
                  externalId
            );

            if(await card.IsAnyAsync(d,ct))
                  throw new DuplicateException(EntityType.CARDFORMAT.ToString(),"Card detail");

            var devs = await device.GetAllCommandDetailListAsync(ct);

            // Get 

            foreach(var dev in devs)
            {
                  await adapter.GetAdapter(dev.Vendor).Cardformat.AddAsync(
                        dev.DeviceMac,
                        dev.DeviceIp,
                        (short)dev.DeviceId,
                        d.ExternalId ?? -1,
                        d.Fac,
                        d.Offset,
                        d.Flag,
                        d.Bits,
                        d.EvenParityLen,
                        d.EvenParityLoc,
                        d.OddParityLen,
                        d.OddParityLoc,
                        d.FacLen,
                        d.FacLoc,
                        d.CardNoLen,
                        d.CardNoLoc,
                        d.IssueCodeLen,
                        d.IssueCodeLoc,
                        ct
                  );
            }

            await card.AddAsync(d,ct);

            return d.Guid;

      }

      public async Task<bool> DeleteByGuidAsync(Guid guid, CancellationToken ct = default)
      {
            var d = await card.GetAsync(guid,ct);

            var c = await card.GetCommandDetailAsync(guid,ct);

            var devs = await device.GetAllCommandDetailListAsync(ct);

            foreach(var dev in devs)
            {
                  await adapter.GetAdapter(dev.Vendor).Cardformat.DeleteAsync(
                        dev.DeviceMac,
                        dev.DeviceIp,
                        (short)dev.DeviceId,
                        c.ComponentExternalId ?? -1,
                        d.Fac,
                         d.Offset,
                        d.Flag,
                        d.Bits,
                        d.EvenParityLen,
                        d.EvenParityLoc,
                        d.OddParityLen,
                        d.OddParityLoc,
                        d.FacLen,
                        d.FacLoc,
                        d.CardNoLen,
                        d.CardNoLoc,
                        d.IssueCodeLen,
                        d.IssueCodeLoc,
                        ct
                  );
            }

            await card.DeleteAsync(guid,ct);

            return true;
      }

      public async Task<IEnumerable<Guid>> DeleteListAsync(IEnumerable<Guid> guids, CancellationToken ct = default)
      {
            // Check if guids is empty 
            if (!guids.Any())
                  throw new NotFoundException(EntityType.CARDFORMAT.ToString());

            var devs = await device.GetAllCommandDetailListAsync(ct);

            foreach (var guid in guids)
            {
                  // Check is any location with guid
                  if (!await card.IsAnyGuidAsync(guid, ct))
                  throw new NotFoundException(EntityType.CARDFORMAT.ToString(), guid.ToString());

                  // Check relate object here
                  if (await card.IsAnyRelatedEntitiesAsync(guid, ct))
                  throw new FoundRelateException(EntityType.CARDFORMAT.ToString(), guid.ToString(), EntityType.DEPARTMENT.ToString());

            }

            foreach(var guid in guids)
            {
                  var d = await card.GetAsync(guid,ct);

                  var c = await card.GetCommandDetailAsync(guid,ct);

                  foreach(var dev in devs)
                  {
                        await adapter.GetAdapter(dev.Vendor).Cardformat.AddAsync(
                              dev.DeviceMac,
                              dev.DeviceIp,
                              (short)dev.DeviceId,
                              c.ComponentExternalId ?? -1,
                              d.Fac,
                               d.Offset,
                        d.Flag,
                              d.Bits,
                              d.EvenParityLen,
                              d.EvenParityLoc,
                              d.OddParityLen,
                              d.OddParityLoc,
                              d.FacLen,
                              d.FacLoc,
                              d.CardNoLen,
                              d.CardNoLoc,
                              d.IssueCodeLen,
                              d.IssueCodeLoc,
                              ct
                        );
                  }
            }

            await card.DeleteRangeAsync(guids, ct);

            return guids;
      }

      public async Task<bool> DisabledAsync(Guid guid, CancellationToken ct = default)
      {
            throw new NotImplementedException();
      }

      public async Task<bool> EnabledAsync(Guid guid, CancellationToken ct = default)
      {
            throw new NotImplementedException();
      }

      public async Task<CardFormatDto> GetByGuidAsync(Guid guid, CancellationToken ct = default)
      {
            return await card.GetAsync(guid,ct);
      }

      public async Task<IEnumerable<CardFormatDto>> GetByLocationAsync(Guid guid, CancellationToken ct = default)
      {
            throw new NotImplementedException();
      }

      public async Task<Pagination<CardFormatDto>> GetPaginationAsync(PaginationParams param, CancellationToken ct = default)
      {
            return await card.GetPaginationAsync(param,ct);
      }

      public async Task<Guid> UpdateAsync(UpdateCardFormatDto dto, CancellationToken ct = default)
      {
            throw new NotImplementedException();
      }
}