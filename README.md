# Wide World Importers API

Este proyecto implementa una API REST sobre la base de datos Wide World Importers, una base de Datos oficial de Microsoft que simula una empresa ficticia de importación y distribución de artículos de regalo y novedades.

## 🚀 Características
- CRUD completo para la entidad **Countries**.
- Validaciones de unicidad (no se permiten nombres de país duplicados).
- Manejo de claves foráneas (ej. `LastEditedBy` debe existir en `Application.People`).
- Endpoints de **filtrado** y **ordenamiento**:
  - Filtrar países por nombre.
  - Ordenar países ascendente/descendente por nombre.
- Paginación configurable en todos los listados.

## 🛠️ Tecnologías
- **ASP.NET Core 8**
- **Entity Framework Core**
- **SQL Server** (Wide World Importers DB)
- **Swagger/OpenAPI** para documentación interactiva

## 📂 Estructura del proyecto
- `Repository` → Acceso a datos con EF Core.
- `Service` → Lógica de negocio y mapeo a DTOs.
- `Controllers` → Endpoints REST.
- `DTOS` → Objetos de transferencia (Request/Response).
- `Pagination` → Soporte de paginación.

## 📌 Endpoints principales
- `GET /api/country` → Lista paginada de países.
- `GET /api/country/{id}` → Obtener país por ID.
- `POST /api/country` → Crear país nuevo.
- `PUT /api/country/{id}` → Actualizar país existente.
- `DELETE /api/country/{id}` → Eliminar país.
- `GET /api/country/filtrar?filtro=Arg` → Filtrar países por nombre.
- `GET /api/country/ordenar/asc` → Ordenar países ascendente.
- `GET /api/country/ordenar/desc` → Ordenar países descendente.

## ⚙️ Instalación
1. Clonar el repositorio:
   ```bash
   git clone https://github.com/juuanmelgarl/WideWorldImportersAPI.git
