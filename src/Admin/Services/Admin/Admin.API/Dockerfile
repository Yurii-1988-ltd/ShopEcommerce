FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# копируем csproj файлы
COPY ["src/Admin/Services/Admin/Admin.API/Admin.API.csproj", "src/Admin/Services/Admin/Admin.API/"]
COPY ["src/Admin/Services/Admin/Admin.Application/Admin.Application.csproj", "src/Admin/Services/Admin/Admin.Application/"]
COPY ["src/Admin/Services/Admin/Admin.Domain/Admin.Domain.csproj", "src/Admin/Services/Admin/Admin.Domain/"]
COPY ["src/Admin/Services/Admin/Admin.Infrastructure/Admin.Infrastructure.csproj", "src/Admin/Services/Admin/Admin.Infrastructure/"]

# restore
RUN dotnet restore "src/Admin/Services/Admin/Admin.API/Admin.API.csproj"

# копируем весь код
COPY . .

WORKDIR "/src/src/Admin/Services/Admin/Admin.API"
RUN dotnet build "Admin.API.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "Admin.API.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Admin.API.dll"]
