
# Estágio 1: Build
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY . .
RUN dotnet restore "MinhaVidaEmDia.Api/MinhaVidaEmDia.Api.csproj"
RUN dotnet publish "MinhaVidaEmDia.Api/MinhaVidaEmDia.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Estágio 2: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "MinhaVidaEmDia.Api.dll"]
