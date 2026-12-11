FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY global.json Directory.Build.props Directory.Build.targets ./
COPY src/ src/

RUN dotnet publish src/tools/Gclopes.FinVault.SyntheticPortfolio/Gclopes.FinVault.SyntheticPortfolio.csproj \
    -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/runtime:10.0 AS final

RUN apt-get update && apt-get install -y --no-install-recommends \
    python3 python3-pip python3-venv poppler-utils \
    && rm -rf /var/lib/apt/lists/*

WORKDIR /app

COPY --from=build /app/publish .
COPY src/services/Gclopes.FinVault.PdfParser/ /app/pdfparser/
COPY Scripts/docker-entrypoint.sh /app/docker-entrypoint.sh

RUN python3 -m venv /app/venv \
    && /app/venv/bin/pip install --no-cache-dir pdfplumber==0.11.1 \
    && chmod +x /app/docker-entrypoint.sh

USER app

ENTRYPOINT ["/app/docker-entrypoint.sh"]