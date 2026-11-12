FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build

WORKDIR /src

COPY *.csproj ./

RUN dotnet restore

COPY . .

RUN dotnet publish -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final

LABEL org.opencontainers.image.source="https://github.com/CreCraft-Studios/HunterReborn-Gameserver"

WORKDIR /app

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "Hunter Reborn Gameserver.dll"]
