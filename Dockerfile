# Etapa 1: Build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
# Copiar todo el contenido del proyecto
COPY . .
# Restaurar dependencias
RUN dotnet restore GestionMedicamentos.csproj
# Compilar
RUN dotnet build GestionMedicamentos.csproj -c Release -o /app/build
# Etapa 2: Publish
FROM build AS publish
RUN dotnet publish GestionMedicamentos.csproj -c Release -o /app/publish
# Etapa 3: Imagen final
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=publish /app/publish .
# Establecer el punto de entrada
ENTRYPOINT ["dotnet", "GestionMedicamentos.dll"]