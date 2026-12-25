using System.Threading.Channels;
using Adapter.Contract.Interfaces;
using Aero.Application.Helpers;
using Aero.Application.Interfaces;
using Aero.Application.Mapper;
using Aero.Application.Services;
using Aero.Application.ValueObjects;
using Aero.Domain.Entities;
using Aero.Infrastructure.Adapter;
using Aero.Infrastructure.Listener;
using Aero.Infrastructure.Repositories;
using Aero.Infrastructure.Workers;
using Core.Contract.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Aero.Infrastructure;

public static class AeroDependencyInjection
{
  public static IServiceCollection AddAero(
    this IServiceCollection services,
    IConfiguration configuration)
  {

    services.AddOptions<ScpDeviceSpecification>()
    .Bind(configuration.GetSection("Aero:ScpDeviceSpecification"))
    .ValidateOnStart();

    services.AddSingleton<IScpDeviceSpecification>(sp =>
        sp.GetRequiredService<IOptions<ScpDeviceSpecification>>().Value);

    services.AddOptions<ScpDeviceSpecification>()
    .Bind(configuration.GetSection("Aero:CreateChannel"))
    .ValidateOnStart();

    services.AddSingleton<ICreateChannel>(sp =>
        sp.GetRequiredService<IOptions<CreateChannel>>().Value);

    //       services.AddHttpClient<AeroHttpClient>(c =>
    //   {
    //       c.BaseAddress = new Uri("https://aero-api/");
    //       c.Timeout = TimeSpan.FromSeconds(30);
    //   });

    services.AddHostedService<ReplyWorker>();
    services.AddSingleton<ReplyMessageListener>();
    services.AddScoped<IObjectMapper, ReplyMapper>();

    services.AddScoped<IBaseRepository,BaseRepository>();

    services.AddScoped<IAdapter, AeroAdapter>();

    // IdReport
    services.AddScoped<IIdReportService,IdReportService>();

    // Device
    services.AddScoped<IDeviceRepository,DeviceRepostory>();
    services.AddScoped<IDeviceAdapter,DeviceService>();

    // DeviceModule
    services.AddScoped<IDeviceModuleRepository,DeviceModuleRepository>();

    // Door
    services.AddScoped<IDoorRepository,DoorRepository>();
    services.AddScoped<IDoorAdapter,DoorService>();

    // Module 
    services.AddScoped<IModuleRepository,ModuleRepository>();
    services.AddScoped<IModuleAdapter,ModuleService>();

    // Output 
    services.AddScoped<IOutputAdapter,OutputService>();
    services.AddScoped<IOutputRepository,OutputRepository>();

    // Input
    services.AddScoped<IInputAdapter,InputService>();
    services.AddScoped<IInputRepository,InputRepository>();

    // Time
    services.AddScoped<ITimeRepository,TimeRepository>();
    services.AddScoped<ITimeAdapter,TimeService>();

    // CardFormat
    services.AddScoped<ICardformatAdapter,CardformatService>();
    services.AddScoped<ICardFormatRepository,CardFormatRepository>();


    // Group
    services.AddScoped<IGroupAdapter,GroupService>();
    services.AddScoped<IGroupRepository,GroupRepository>();

    // User
    services.AddScoped<IUserAdapter,UserService>();
    services.AddScoped<IUserRepository,UserRepository>();

    // Area 
    services.AddScoped<IAreaAdapter,AreaService>();
    services.AddScoped<IAreaRepository,AreaRepository>();

    // Monitor Group
    services.AddScoped<IMonitorGroupAdapter,MonitorGroupService>();
    services.AddScoped<IMonitorGroupRepository,MonitorGroupRepository>();

    // Trigger 
    services.AddScoped<ITriggerAdapter,TriggerService>();
    services.AddScoped<ITriggerRepository,TriggerRepository>();

    // Procedure
    services.AddScoped<IProcedureAdapter,ProcedureService>();
    services.AddScoped<IProcedureRepository,ProcedureRepository>();


    // Utility
    services.AddScoped<IUtilityAdapter,UtilityService>();
    services.AddScoped<CommandDecoder>();
    // services.AddScoped<IDeviceAdapter,DeviceService>();


    // ==========================
    // Worker
    // ==========================
    services.AddSingleton(
        Channel.CreateBounded<ReplyMessage>(
         new BoundedChannelOptions(10_000)
         {
           FullMode = BoundedChannelFullMode.DropOldest,
           SingleReader = true,
           SingleWriter = false
         }
        )
     );


    return services;
  }
}
