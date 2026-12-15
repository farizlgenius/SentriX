namespace Adapter.Contract.Interfaces;

public interface IUserAdapter
{
     Task AddUserAsync(
      string mac, 
      string ip,
      short deviceId,
      long cardNo,
      string pin,
      List<short> alvl,
      DateTime actTime,
      DateTime dactTime,
      string metadata,
      CancellationToken ct = default
      );

      Task DeleteUserAsync(string mac,string ip,short deviceId,long cardNumber,CancellationToken ct = default);

}