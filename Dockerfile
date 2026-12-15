
# ===== BUILD =====
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY FunkoPages/FunkoPages.csproj FunkoPages/
RUN dotnet restore FunkoPages/FunkoPages.csproj

COPY . .
RUN dotnet publish FunkoPages/FunkoPages.csproj \
    -c Release \
    -o /app/publish \
    --no-restore

# ===== RUNTIME =====
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime

WORKDIR /app

# Dependencias nativas
RUN apt-get update \
    && apt-get install -y --no-install-recommends libgssapi-krb5-2 \
    && rm -rf /var/lib/apt/lists/*

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

EXPOSE 8080

ENTRYPOINT ["dotnet", "FunkoPages.dll"]