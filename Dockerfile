# --- Etapa 1: Build ---
# Usamos la imagen oficial del SDK de .NET como base para compilar la aplicación.
# Asegúrate de que la versión (ej. 8.0) coincida con la de tu proyecto.
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# CORRECCIÓN 1: Copia el archivo .csproj desde la raíz del contexto a la raíz de /src
COPY ["CrudCloud.csproj", "."]
RUN dotnet restore "./CrudCloud.csproj"

# Copia el resto de los archivos del código fuente.
COPY . .

# CORRECCIÓN 2: El directorio de trabajo ya es /src, no necesitamos cambiarlo.
WORKDIR "/src"

# CORRECCIÓN 3: La ruta al proyecto es directa, sin la subcarpeta.
RUN dotnet build "CrudCloud.csproj" -c Release -o /app/build

# --- Etapa 2: Publish ---
FROM build AS publish
# CORRECCIÓN 4: La ruta al proyecto es directa.
RUN dotnet publish "CrudCloud.csproj" -c Release -o /app/publish /p:UseAppHost=false

# --- Etapa 3: Final ---
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
EXPOSE 8080
COPY --from=publish /app/publish .


ENTRYPOINT ["dotnet", "CrudCloud.dll"]