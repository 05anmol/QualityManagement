# Base runtime image
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

# Build image
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["src/QualityManagement.API/QualityManagement.API.csproj", "QualityManagement.API/"]
RUN dotnet restore "QualityManagement.API/QualityManagement.API.csproj"

COPY src/ .
WORKDIR "/src/QualityManagement.API"
RUN dotnet publish -c Release -o /app/publish

# Final image
FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "QualityManagement.API.dll"]

# SDK image → build app → publish
# Runtime image → run app