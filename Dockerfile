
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

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:5135
ENV ASPNETCORE_ENVIRONMENT=Production

EXPOSE 5135

ENTRYPOINT ["dotnet", "FunkoPages.dll"]
