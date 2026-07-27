# Etap budowania aplikacji
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["Inzynierka/Inzynierka.csproj", "Inzynierka/"]
RUN dotnet restore "Inzynierka/Inzynierka.csproj"
COPY . .
WORKDIR "/src/Inzynierka"
RUN dotnet publish -c Release -o /app/publish

# Etap uruchomieniowy
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "Inzynierka.dll"]