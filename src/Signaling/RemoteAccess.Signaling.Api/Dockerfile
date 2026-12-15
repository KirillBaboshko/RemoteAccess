FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY nuget.config ./
COPY src/Common/ src/Common/
COPY src/Contracts/ src/Contracts/
COPY src/Signaling/ src/Signaling/
RUN dotnet publish src/Signaling/RemoteAccess.Signaling.Api/RemoteAccess.Signaling.Api.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0.16
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 5100 5101
ENTRYPOINT ["dotnet", "RemoteAccess.Signaling.Api.dll"]
