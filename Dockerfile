
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY . .
RUN dotnet restore "MinhaVidaEmDia.Api/MinhaVidaEmDia.Api.csproj"
RUN dotnet publish "MinhaVidaEmDia.Api/MinhaVidaEmDia.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false


FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "MinhaVidaEmDia.Api.dll"]
