FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copying the csproj and restoring project dependencies
COPY ["RaceDay.Web.csproj", "./"]
RUN dotnet restore "RaceDay.Web.csproj"

COPY . .
RUN dotnet publish "RaceDay.Web.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

# Exposing port 8080 & configuring ASP.NET Core to listen on 8080
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

# Copying published output from build stage
COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "RaceDay.Web.dll"]