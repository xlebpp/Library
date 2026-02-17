FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["LibrarySol/LibrarySol.csproj", "LibrarySol/"]
COPY ["Services/Services.csproj", "Services/"]
COPY ["Data/Data.csproj", "Data/"]
COPY ["Tests/Tests.csproj", "Tests/"]

RUN dotnet restore "LibrarySol/LibrarySol.csproj"

COPY . .

WORKDIR "/src/LibrarySol"
RUN dotnet publish -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "LibrarySol.dll"]
