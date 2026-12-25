using Adapter.Contract.Interfaces;
using Aero.Application.Interfaces;
using Aero.Application.Metadata.Device;
using Core.Contract.Commands.Events;
using SharedKernel.Helpers;
using SharedKernel.Messaging;

namespace Aero.Application.Services;

public sealed class CardformatService(
      ICardFormatRepository repo,
      IMessageBus bus
) : ICardformatAdapter
{
      public async Task AddAsync(
            string mac, 
            string ip, 
            short deviceId,
            short externalId,
            short fac,
            int offset,
            short flag,
            short bits,
            short peLn,
            short peLoc,
            short poLn,
            short poLoc,
            short fcLn,
            short fcLoc,
            short chLn,
            short chLoc,
            short icLn,
            short icLoc,
            CancellationToken ct = default
            )
      {

                        
            var res = repo.CardFormatterConfiguration(
                  mac,
                  deviceId,
                  externalId,
                  fac,
                  offset,
                  1,
                  flag,
                  bits,
                  peLn,
                  peLoc,
                  poLn,
                  poLoc,
                  fcLn,
                  fcLoc,
                  chLn,
                  chLoc,
                  icLn,
                  icLoc
            );

            await bus.SendAsync(new AdapterEventCommand(res),ct);
      }

      public async Task DeleteAsync(
            string mac, 
            string ip, 
            short deviceId,
            short externalId,
            short fac,
            int offset,
            short flag,
            short bits,
            short peLn,
            short peLoc,
            short poLn,
            short poLoc,
            short fcLn,
            short fcLoc,
            short chLn,
            short chLoc,
            short icLn,
            short icLoc,
            CancellationToken ct = default
      )
      {


            var res = repo.CardFormatterConfiguration(
                  mac,
                  deviceId,
                  externalId,
                  fac,
                  offset,
                  0,
                  flag,
                  bits,
                  peLn,
                  peLoc,
                  poLn,
                  poLoc,
                  fcLn,
                  fcLoc,
                  chLn,
                  chLoc,
                  icLn,
                  icLoc
            );

            await bus.SendAsync(new AdapterEventCommand(res),ct);
      }
}