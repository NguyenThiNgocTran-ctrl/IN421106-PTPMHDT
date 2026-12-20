# Giai đoạn 1: Build (chứa SDK)
FROM mcr.microsoft.com/dotnet/sdk:10.0-alpine AS build
WORKDIR /src

# Chép file .sln và các .csproj trước để tận dụng Docker layer cache khi restore
COPY EduHub.sln ./
COPY EduHub.Domain/EduHub.Domain.csproj EduHub.Domain/
COPY EduHub.Application/EduHub.Application.csproj EduHub.Application/
COPY EduHub.Infrastructure/EduHub.Infrastructure.csproj EduHub.Infrastructure/
COPY EduHub.API/EduHub.API.csproj EduHub.API/
COPY EduHub.Tests/EduHub.Tests.csproj EduHub.Tests/

RUN dotnet restore EduHub.API/EduHub.API.csproj

# Chép toàn bộ mã nguồn và publish
COPY . .
RUN dotnet publish EduHub.API/EduHub.API.csproj -c Release -o /app/publish --no-restore

# Giai đoạn 2: Runtime (image nhẹ, không chứa SDK)
FROM mcr.microsoft.com/dotnet/aspnet:10.0-alpine AS runtime
WORKDIR /app
COPY --from=build /app/publish .

EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

ENTRYPOINT ["dotnet", "EduHub.API.dll"]