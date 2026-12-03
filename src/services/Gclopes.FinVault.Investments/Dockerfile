FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["src/services/Gclopes.FinVault.Investments/Gclopes.FinVault.Investments.csproj", "src/services/Gclopes.FinVault.Investments/"]

RUN dotnet restore "src/services/Gclopes.FinVault.Investments/Gclopes.FinVault.Investments.csproj"

COPY . .
WORKDIR "/src/src/services/Gclopes.FinVault.Investments"

RUN dotnet build "Gclopes.FinVault.Investments.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Gclopes.FinVault.Investments.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
# Run as non-root user
USER app
ENTRYPOINT ["dotnet", "Gclopes.FinVault.Investments.dll"]