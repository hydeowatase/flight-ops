FROM mcr.microsoft.com/dotnet/sdk:8.0-alpine AS build
WORKDIR /src

COPY global.json ./
COPY FlightOps.sln ./
COPY src/FlightOps.Domain/FlightOps.Domain.csproj src/FlightOps.Domain/
COPY src/FlightOps.Application/FlightOps.Application.csproj src/FlightOps.Application/
COPY src/FlightOps.Infrastructure/FlightOps.Infrastructure.csproj src/FlightOps.Infrastructure/
COPY src/FlightOps.Api/FlightOps.Api.csproj src/FlightOps.Api/
COPY tests/FlightOps.Tests.Unit/FlightOps.Tests.Unit.csproj tests/FlightOps.Tests.Unit/
COPY tests/FlightOps.Tests.Integration/FlightOps.Tests.Integration.csproj tests/FlightOps.Tests.Integration/

RUN dotnet restore src/FlightOps.Api/FlightOps.Api.csproj

COPY src/ src/

RUN dotnet publish src/FlightOps.Api/FlightOps.Api.csproj \
    -c Release \
    -o /app/publish \
    --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0-alpine AS runtime

WORKDIR /app
COPY --from=build --chown=app:app /app/publish .

USER app

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "FlightOps.Api.dll"]
