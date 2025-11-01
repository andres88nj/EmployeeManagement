Imports MediatR
Imports Microsoft.Extensions.DependencyInjection

Namespace My
    Partial Friend Class MyApplication
        ' Use the VB Application Framework entry point and create the main form via DI.
        Protected Overrides Sub OnCreateMainForm()
            If Program.ServiceProvider Is Nothing Then
                Program.ConfigureServices()
            End If

            Dim mediator = Program.ServiceProvider.GetRequiredService(Of IMediator)()
            Me.MainForm = New Main(mediator)
        End Sub

        Protected Overrides Function OnInitialize(commandLineArgs As _
            ObjectModel.ReadOnlyCollection(Of String)) As Boolean
            System.Windows.Forms.Application.EnableVisualStyles()
            System.Windows.Forms.Application.SetCompatibleTextRenderingDefault(False)
            Return MyBase.OnInitialize(commandLineArgs)
        End Function
    End Class
End Namespace