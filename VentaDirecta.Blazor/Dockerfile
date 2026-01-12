FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# copy project files for restore (context: repo root)
COPY ["VentaDirecta.Blazor/VentaDirecta.Blazor.csproj", "VentaDirecta.Blazor/"]
COPY ["VentaDirecta.Application/VentaDirecta.Application.csproj", "VentaDirecta.Application/"]
COPY ["VentaDirecta.Domain/VentaDirecta.Domain.csproj", "VentaDirecta.Domain/"]
COPY ["VentaDirecta.Infrastructure/VentaDirecta.Infrastructure.csproj", "VentaDirecta.Infrastructure/"]

RUN dotnet restore "VentaDirecta.Blazor/VentaDirecta.Blazor.csproj"

# copy sources and publish
COPY . .
RUN dotnet publish "VentaDirecta.Blazor/VentaDirecta.Blazor.csproj" -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENTRYPOINT ["dotnet", "VentaDirecta.Blazor.dll"]
