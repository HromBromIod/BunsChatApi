FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["*.sln", "."]
COPY ["BunsChatApi.Core/BunsChatApi.Core.csproj", "BunsChatApi.Core/"]
COPY ["BunsChatApi.Search/BunsChatApi.Search.csproj", "BunsChatApi.Search/"]
COPY ["BunsChatApi.Web/BunsChatApi.Web.csproj", "BunsChatApi.Web/"]

RUN dotnet restore "BunsChatApi.sln"

COPY . .
WORKDIR "/src"
RUN dotnet build "BunsChatApi.sln" -c Release -o /app/build

FROM build AS publisher
WORKDIR "/src/BunsChatApi.Web"
RUN dotnet publish -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publisher /app/publish .
ENTRYPOINT ["dotnet", "BunsChatApi.Web.dll"]