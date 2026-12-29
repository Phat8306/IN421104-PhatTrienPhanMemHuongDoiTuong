# Stage 1: build & publish
FROM mcr.microsoft.com/dotnet/sdk:10.0-alpine AS build
WORKDIR /src

# Copy project files first to leverage Docker layer caching
COPY EduHub.API/EduHub.API.csproj EduHub.API/
COPY EduHub.Application/EduHub.Application.csproj EduHub.Application/
COPY EduHub.Domain/EduHub.Domain.csproj EduHub.Domain/
COPY EduHub.Infrastructure/EduHub.Infrastructure.csproj EduHub.Infrastructure/
RUN dotnet restore EduHub.API/EduHub.API.csproj

# Copy source code and publish release output
COPY . .
RUN dotnet publish EduHub.API/EduHub.API.csproj -c Release -o /app/publish --no-restore

# Stage 2: lightweight runtime image
FROM mcr.microsoft.com/dotnet/aspnet:10.0-alpine AS runtime
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
ENTRYPOINT ["dotnet", "EduHub.API.dll"]
