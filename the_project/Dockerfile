# Runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app

USER $APP_UID

ENV PORT=8080
EXPOSE 8080

# Restore and publish
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release

WORKDIR /src

COPY ["ToDo/ToDo.csproj", "ToDo/"]
RUN dotnet restore "./ToDo/ToDo.csproj"

COPY . .
WORKDIR /src/ToDo

RUN dotnet publish "./ToDo.csproj" \
    -c $BUILD_CONFIGURATION \
    -o /app/publish \
    --no-restore \
    /p:UseAppHost=false

# Final image
FROM base AS final
WORKDIR /app

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "ToDo.dll"]
