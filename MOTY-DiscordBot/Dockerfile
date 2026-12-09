FROM mcr.microsoft.com/dotnet/runtime:11.0 AS base
USER $APP_UID
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["MOTY-DiscordBot/MOTY-DiscordBot.csproj", "MOTY-DiscordBot/"]
RUN dotnet restore "MOTY-DiscordBot/MOTY-DiscordBot.csproj"
COPY . .
WORKDIR "/src/MOTY-DiscordBot"
RUN dotnet build "./MOTY-DiscordBot.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./MOTY-DiscordBot.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "MOTY-DiscordBot.dll"]
