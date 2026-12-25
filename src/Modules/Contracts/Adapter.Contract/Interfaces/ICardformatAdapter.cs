using System;
using System.Text.Json;
using SharedKernel.Enums;

namespace Adapter.Contract.Interfaces;

public interface ICardformatAdapter
{
      Task AddAsync(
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
      );

      Task DeleteAsync(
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
      );
}