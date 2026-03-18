# См. статью по ссылке https://aka.ms/customizecontainer, чтобы узнать как настроить контейнер отладки и как Visual Studio использует этот Dockerfile для создания образов для ускорения отладки.

# Этот этап используется при запуске из VS в быстром режиме (по умолчанию для конфигурации отладки)
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080


# Этот этап используется для сборки проекта службы
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["src/Admin/Services/AdminCatalog/AdminCatalog.API/AdminCatalog.API.csproj", "src/Admin/Services/AdminCatalog/AdminCatalog.API/"]
COPY ["src/Admin/Services/AdminCatalog/AdminCatalog.Domain/AdminCatalog.Domain.csproj", "src/Admin/Services/AdminCatalog/AdminCatalog.Domain/"]
COPY ["src/Admin/Services/AdminCatalog/AdminCatalog.Infrastructure/AdminCatalog.Infrastructure.csproj", "src/Admin/Services/AdminCatalog/AdminCatalog.Infrastructure/"]
COPY ["src/Admin/Services/AdminCatalog/AdminCatalog.Application/AdminCatalog.Application.csproj", "src/Admin/Services/AdminCatalog/AdminCatalog.Application/"]
RUN dotnet restore "./src/Admin/Services/AdminCatalog/AdminCatalog.API/AdminCatalog.API.csproj"
COPY . .
WORKDIR "/src/src/Admin/Services/AdminCatalog/AdminCatalog.API"
RUN dotnet build "./AdminCatalog.API.csproj" -c $BUILD_CONFIGURATION -o /app/build

# Этот этап используется для публикации проекта службы, который будет скопирован на последний этап
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./AdminCatalog.API.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# Этот этап используется в рабочей среде или при запуске из VS в обычном режиме (по умолчанию, когда конфигурация отладки не используется)
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "AdminCatalog.API.dll"]