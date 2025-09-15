FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
USER $APP_UID
WORKDIR /app
#EXPOSE 8080
#EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Modules/Notification/Notification.App/Notification.App.csproj", "Modules/Notification/Notification.App/"]
COPY ["Modules/Ordering/Ordering.Contracts/Ordering.Contracts.csproj", "Modules/Ordering/Ordering.Contracts/"]
RUN dotnet restore "Modules/Notification/Notification.App/Notification.App.csproj"
COPY . .
WORKDIR "/src/Modules/Notification/Notification.App"
RUN dotnet build "./Notification.App.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./Notification.App.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Notification.App.dll"]
