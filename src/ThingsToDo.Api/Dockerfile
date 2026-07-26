FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY Directory.Build.props Directory.Packages.props global.json ./
COPY src/ThingsToDo.Domain/ThingsToDo.Domain.csproj src/ThingsToDo.Domain/
COPY src/ThingsToDo.Application/ThingsToDo.Application.csproj src/ThingsToDo.Application/
COPY src/ThingsToDo.Infrastructure/ThingsToDo.Infrastructure.csproj src/ThingsToDo.Infrastructure/
COPY src/ThingsToDo.Api/ThingsToDo.Api.csproj src/ThingsToDo.Api/
RUN dotnet restore src/ThingsToDo.Api/ThingsToDo.Api.csproj --disable-parallel

COPY src/ src/
RUN dotnet publish src/ThingsToDo.Api/ThingsToDo.Api.csproj \
    --configuration Release \
    --output /app/publish \
    --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
USER $APP_UID
ENTRYPOINT ["dotnet", "ThingsToDo.Api.dll"]
