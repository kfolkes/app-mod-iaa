# SECURITY FIX: Multi-stage build, Alpine base, non-root user
FROM mcr.microsoft.com/dotnet/sdk:10.0-preview AS build
WORKDIR /src
COPY ["src/MediaService/MediaService.csproj", "src/MediaService/"]
RUN dotnet restore "src/MediaService/MediaService.csproj"
COPY src/MediaService/ src/MediaService/
WORKDIR /src/src/MediaService
RUN dotnet publish -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0-preview-alpine AS runtime
RUN addgroup -S appgroup && adduser -S appuser -G appgroup
WORKDIR /app
COPY --from=build /app/publish .
USER appuser
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
ENTRYPOINT ["dotnet", "MediaService.dll"]
