#See https://aka.ms/containerfastmode to understand how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:7.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/nightly/sdk:7.0 AS build
WORKDIR /src
COPY ["src/Services/Poker/Poker.API/Poker.API.csproj", "src/Services/Poker/Poker.API/"]
COPY ["src/BuildingBlocks/Audit/Audit.csproj", "src/BuildingBlocks/Audit/"]
COPY ["src/Services/LobbyManager/LobbyManager.App/LobbyManager.App.csproj", "src/Services/LobbyManager/LobbyManager.App/"]
COPY ["src/BuildingBlocks/GridQueries/Bh.GridQueries.GetRows/Bh.GridQueries.GetRows.csproj", "src/BuildingBlocks/GridQueries/Bh.GridQueries.GetRows/"]
COPY ["src/BuildingBlocks/GridQueries/Bh.GridQueries/Bh.GridQueries.csproj", "src/BuildingBlocks/GridQueries/Bh.GridQueries/"]
COPY ["src/BuildingBlocks/AutoMapper.Infrastructure/Bh.AutoMapper.Infrastructure/Bh.AutoMapper.Extensions.csproj", "src/BuildingBlocks/AutoMapper.Infrastructure/Bh.AutoMapper.Infrastructure/"]
COPY ["src/BuildingBlocks/Kafka.Infrastructure/Kafka.Infrastructure.csproj", "src/BuildingBlocks/Kafka.Infrastructure/"]
COPY ["src/BuildingBlocks/VolgaNamingConvention/VolgaNamingConvention.csproj", "src/BuildingBlocks/VolgaNamingConvention/"]
COPY ["src/Services/LobbyManager/LobbyManager.Domain/LobbyManager.Domain.csproj", "src/Services/LobbyManager/LobbyManager.Domain/"]
COPY ["src/Services/Poker/Poker.Persistence/Poker.Persistence.csproj", "src/Services/Poker/Poker.Persistence/"]
COPY ["src/Services/Poker/Poker.App/Poker.App.csproj", "src/Services/Poker/Poker.App/"]
COPY ["src/Services/Poker/Poker.Domain/Poker.Domain.csproj", "src/Services/Poker/Poker.Domain/"]
RUN dotnet restore "src/Services/Poker/Poker.API/Poker.API.csproj"
COPY ["src/Services/Poker/", "src/Services/Poker/"]
COPY ["src/BuildingBlocks/", "src/BuildingBlocks/"]
WORKDIR "/src/src/Services/Poker/Poker.API"
RUN dotnet build "Poker.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Poker.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Poker.API.dll"]
