FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY RpsGame/RpsGame.csproj RpsGame/
RUN dotnet restore RpsGame/RpsGame.csproj
COPY RpsGame/ RpsGame/
RUN dotnet publish RpsGame/RpsGame.csproj -c Release -o /app

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
ENTRYPOINT ["dotnet", "RpsGame.dll"]