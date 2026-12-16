FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY nuget.config ./
COPY src/Common/ src/Common/
COPY src/Contracts/RemoteAccess.Contracts.Notification/ src/Contracts/RemoteAccess.Contracts.Notification/
COPY src/Notification/ src/Notification/
RUN dotnet publish src/Notification/RemoteAccess.Notification.Worker/RemoteAccess.Notification.Worker.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0.16
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "RemoteAccess.Notification.Worker.dll"]
