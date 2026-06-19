# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app

COPY src/TaskFlow.Core/TaskFlow.Core.csproj src/TaskFlow.Core/
COPY src/TaskFlow.Infrastructure/TaskFlow.Infrastructure.csproj src/TaskFlow.Infrastructure/
COPY src/TaskFlow.API/TaskFlow.API.csproj src/TaskFlow.API/
RUN dotnet restore src/TaskFlow.API/TaskFlow.API.csproj

COPY . .
RUN dotnet publish src/TaskFlow.API/TaskFlow.API.csproj -c Release -o /app/publish

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 80
ENTRYPOINT ["dotnet", "TaskFlow.API.dll"]
