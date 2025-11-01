Imports EmployeeManagement.Application
Imports EmployeeManagement.Domain
Imports EmployeeManagement.Infrastructure
Imports Microsoft.Extensions.DependencyInjection
Imports Microsoft.Extensions.Hosting

Module Program
    Public Property ServiceProvider As IServiceProvider

    Public Sub ConfigureServices()
        Dim appHost As IHost = Host.CreateDefaultBuilder() _
            .ConfigureServices(Sub(context As HostBuilderContext, services As IServiceCollection)
                                   ' Register MediatR by scanning the assembly that contains our handlers
                                   services.AddMediatR(Sub(cfg)
                                                           cfg.RegisterServicesFromAssemblyContaining(Of CreateEmployeeCommand)()
                                                       End Sub)

                                   ' Register EF DbContext using App.config
                                   services.AddSingleton(Of EmployeeDbContext)(New EmployeeDbContext())

                                   ' Register repository
                                   services.AddSingleton(Of IEmployeeRepository, EmployeeRepository)
                               End Sub) _
            .Build()

        ServiceProvider = appHost.Services
    End Sub
End Module