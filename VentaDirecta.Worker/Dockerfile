FROM mcr.microsoft.com/dotnet/runtime:8.0 AS base
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["VentaDirecta.Worker/VentaDirecta.Worker.csproj", "VentaDirecta.Worker/"]
COPY ["VentaDirecta.Application/VentaDirecta.Application.csproj", "VentaDirecta.Application/"]
COPY ["VentaDirecta.Domain/VentaDirecta.Domain.csproj", "VentaDirecta.Domain/"]
COPY ["VentaDirecta.Infrastructure/VentaDirecta.Infrastructure.csproj", "VentaDirecta.Infrastructure/"]

RUN dotnet restore "VentaDirecta.Worker/VentaDirecta.Worker.csproj"

COPY . .
RUN dotnet publish "VentaDirecta.Worker/VentaDirecta.Worker.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "VentaDirecta.Worker.dll"]