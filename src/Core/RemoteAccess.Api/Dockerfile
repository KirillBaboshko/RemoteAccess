FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY nuget.config ./
COPY src/Common/ src/Common/
COPY src/Contracts/ src/Contracts/
COPY src/Core/ src/Core/
RUN dotnet publish src/Core/RemoteAccess.Api/RemoteAccess.Api.csproj \
    -c Release \
    -o /app/publish \
    /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0.16 AS final
WORKDIR /app
COPY --from=build /app/publish .

# aspnet base image listens on 8080 by default (non-root port)
EXPOSE 8080
ENTRYPOINT ["dotnet", "RemoteAccess.Api.dll"]
