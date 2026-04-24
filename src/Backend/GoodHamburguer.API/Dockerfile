# syntax=docker/dockerfile:1.7

# ---------- Build ----------
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copia apenas os .csproj primeiro — aproveita cache do restore
COPY src/Backend/GoodHamburguer.Domain/GoodHamburguer.Domain.csproj                 src/Backend/GoodHamburguer.Domain/
COPY src/Backend/GoodHamburguer.Application/GoodHamburguer.Application.csproj       src/Backend/GoodHamburguer.Application/
COPY src/Backend/GoodHamburguer.InfraStructure/GoodHamburguer.InfraStructure.csproj src/Backend/GoodHamburguer.InfraStructure/
COPY src/Backend/GoodHamburguer.API/GoodHamburguer.API.csproj                       src/Backend/GoodHamburguer.API/

RUN dotnet restore src/Backend/GoodHamburguer.API/GoodHamburguer.API.csproj

# Copia o restante do código fonte
COPY src/Backend/ src/Backend/

RUN dotnet publish src/Backend/GoodHamburguer.API/GoodHamburguer.API.csproj \
    -c Release -o /app/publish --no-restore /p:UseAppHost=false

# ---------- Runtime ----------
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS="http://+:5136" \
    ASPNETCORE_ENVIRONMENT=Development

EXPOSE 5136

ENTRYPOINT ["dotnet", "GoodHamburguer.API.dll"]
