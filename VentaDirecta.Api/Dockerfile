FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["VentaDirecta.Api/VentaDirecta.Api.csproj", "VentaDirecta.Api/"]
COPY ["VentaDirecta.Application/VentaDirecta.Application.csproj", "VentaDirecta.Application/"]
COPY ["VentaDirecta.Domain/VentaDirecta.Domain.csproj", "VentaDirecta.Domain/"]
COPY ["VentaDirecta.Infrastructure/VentaDirecta.Infrastructure.csproj", "VentaDirecta.Infrastructure/"]

RUN dotnet restore "VentaDirecta.Api/VentaDirecta.Api.csproj"

COPY . .
RUN dotnet publish "VentaDirecta.Api/VentaDirecta.Api.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "VentaDirecta.Api.dll"]
