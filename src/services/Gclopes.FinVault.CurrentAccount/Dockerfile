# Base runtime image for .NET 10 REST APIs
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080

# SDK image used to build the application binaries
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy the csproj file using the global context path mapping
COPY ["src/services/Gclopes.FinVault.CurrentAccount/Gclopes.FinVault.CurrentAccount.csproj", "src/services/Gclopes.FinVault.CurrentAccount/"]

# Restore NuGet dependencies
RUN dotnet restore "src/services/Gclopes.FinVault.CurrentAccount/Gclopes.FinVault.CurrentAccount.csproj"

# Copy the rest of the application source code files
COPY . .
WORKDIR "/src/src/services/Gclopes.FinVault.CurrentAccount"

# Compile the application project in Release mode
RUN dotnet build "Gclopes.FinVault.CurrentAccount.csproj" -c Release -o /app/build

# Publish the compiled assembly to a deployment folder
FROM build AS publish
RUN dotnet publish "Gclopes.FinVault.CurrentAccount.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Final layer: bundle everything together using the runtime base environment
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
# Run as non-root user
USER app
ENTRYPOINT ["dotnet", "Gclopes.FinVault.CurrentAccount.dll"]