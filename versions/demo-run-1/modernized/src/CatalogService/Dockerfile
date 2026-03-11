# SECURITY FIX: Multi-stage build, Alpine base, non-root user
FROM mcr.microsoft.com/dotnet/sdk:10.0-preview AS build
WORKDIR /src
COPY ["src/Shared/eShop.Shared.csproj", "src/Shared/"]
COPY ["src/CatalogService/CatalogService.csproj", "src/CatalogService/"]
RUN dotnet restore "src/CatalogService/CatalogService.csproj"
COPY src/Shared/ src/Shared/
COPY src/CatalogService/ src/CatalogService/
WORKDIR /src/src/CatalogService
RUN dotnet publish -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0-preview-alpine AS runtime
RUN addgroup -S appgroup && adduser -S appuser -G appgroup
WORKDIR /app
COPY --from=build /app/publish .
USER appuser
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
ENTRYPOINT ["dotnet", "CatalogService.dll"]
