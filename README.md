# Challenge BG - API de Inventario

API RESTful para la gestión de inventario con autenticación JWT, desarrollada en .NET 10 y Angular.

## 📋 Requisitos Previos

- [Docker Desktop](https://www.docker.com/products/docker-desktop/) (para ejecutar SQL Server y RabbitMQ)
- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [Node.js 20+](https://nodejs.org/) (para el frontend Angular)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) o [VS Code](https://code.visualstudio.com/)

## 🚀 Inicio Rápido

### 1. Clonar el repositorio

```bash
git clone <url-del-repositorio>
cd challenge-bg
```


## 🚀 Levantar servicios con Docker Compose

```bash
docker-compose up -d
```

Este comando iniciará:

- SQL Server 2022 en el puerto 1433

- RabbitMQ en los puertos 5672 (aplicación) y 15672 (management UI)

Verificar que los servicios están corriendo:

```bash
docker ps
```

Esperar a que SQL Server esté listo (aproximadamente 30 segundos):

```bash
## Ver logs de SQL Server
docker logs sqlserver --tail 20
```

## 🚀 Configurar la conexión a la base de datos

La conexión ya está configurada en appsettings.json:

```bash
{
  "ConnectionStrings": {
    "Connection": "Server=localhost,1433;Database=ChallengeBg;User Id=sa;Password=Strong!Passw0rd;TrustServerCertificate=True;MultipleActiveResultSets=true"
  }
}
```

Nota: Si usas Docker en Linux/Mac, cambia localhost por host.docker.internal

## 🚀 Ejecutar la API

```bash
cd ChallengeBG.API
dotnet run
```

La API estará disponible en:

- HTTP: http://localhost:5198
- HTTPS: https://localhost:7198
- Swagger UI: http://localhost:5198/swagger


# Configuración Docker

## Archivo docker-compose.yml

El proyecto incluye el siguiente docker-compose.yml:

```bash
version: '3'

services:
  sqlserver:
    image: mcr.microsoft.com/mssql/server:2022-latest
    container_name: sqlserver
    ports:
      - "1433:1433"
    environment:
      ACCEPT_EULA: "Y"
      MSSQL_SA_PASSWORD: "Strong!Passw0rd"
      MSSQL_PID: "Developer"
    volumes:
      - sqlserver_data:/var/opt/mssql
    restart: unless-stopped
    healthcheck:
      test: ["CMD-SHELL", "/opt/mssql-tools/bin/sqlcmd -S localhost -U sa -P \"$${MSSQL_SA_PASSWORD}\" -Q \"SELECT 1\" || exit 1"]
      interval: 10s
      timeout: 5s
      retries: 10
      start_period: 30s

  rabbitmq:
    image: rabbitmq:3.13-management
    container_name: rabbitmq
    ports:
      - "5672:5672" # Puerto para conexiones de aplicaciones
      - "15672:15672"    # Puerto para la interfaz web de administración
    environment:
      RABBITMQ_DEFAULT_USER: "admin"
      RABBITMQ_DEFAULT_PASS: "admin123"
      RABBITMQ_DEFAULT_VHOST: "/"
    volumes:
      - rabbitmq_data:/var/lib/rabbitmq
    restart: unless-stopped
    healthcheck:
      test: ["CMD", "rabbitmq-diagnostics", "ping"]
      interval: 10s
      timeout: 5s
      retries: 10
      start_period: 30s

volumes:
  sqlserver_data:
  rabbitmq_data:
```

Comandos útiles de Docker

```bash
# Ver servicios corriendo
docker ps

# Ver logs de SQL Server
docker logs sqlserver

# Ver logs de RabbitMQ
docker logs rabbitmq

# Acceder a SQL Server dentro del contenedor
docker exec -it sqlserver /opt/mssql-tools/bin/sqlcmd -S localhost -U sa -P "Strong!Passw0rd"

# Detener servicios
docker-compose down

# Detener servicios y eliminar volúmenes (borra todos los datos)
docker-compose down -v

# Reiniciar servicios
docker-compose restart

# Reconstruir imágenes
docker-compose build --no-cache
```