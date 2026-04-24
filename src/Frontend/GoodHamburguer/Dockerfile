# syntax=docker/dockerfile:1.7

# ---------- Build ----------
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY src/Frontend/GoodHamburguer/GoodHamburguer.csproj src/Frontend/GoodHamburguer/
RUN dotnet restore src/Frontend/GoodHamburguer/GoodHamburguer.csproj

COPY src/Frontend/GoodHamburguer/ src/Frontend/GoodHamburguer/

RUN dotnet publish src/Frontend/GoodHamburguer/GoodHamburguer.csproj \
    -c Release -o /app/publish --no-restore

# ---------- Runtime (nginx alpine — leve) ----------
FROM nginx:alpine AS final

COPY src/Frontend/GoodHamburguer/nginx.conf /etc/nginx/nginx.conf
COPY --from=build /app/publish/wwwroot /usr/share/nginx/html

EXPOSE 80
