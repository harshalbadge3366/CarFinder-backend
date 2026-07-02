FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY Directory.Packages.props ./
COPY backend/CarFinder.Api/CarFinder.Api.csproj backend/CarFinder.Api/
RUN dotnet restore backend/CarFinder.Api/CarFinder.Api.csproj

COPY backend/CarFinder.Api/ backend/CarFinder.Api/
RUN dotnet publish backend/CarFinder.Api/CarFinder.Api.csproj \
    --configuration Release \
    --no-restore \
    --output /app/publish \
    /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

COPY --from=build /app/publish ./

ENV ASPNETCORE_HTTP_PORTS=10000
ENV ConnectionStrings__CarFinderDatabase="Data Source=/tmp/car-finder.db"

EXPOSE 10000

USER $APP_UID

ENTRYPOINT ["dotnet", "CarFinder.Api.dll"]
