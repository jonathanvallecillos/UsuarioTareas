# 🧪 Prueba Técnica – API de Usuarios y Tareas (.NET)

## 📌 Descripción
Esta aplicación es una **API REST desarrollada en .NET 10 (C#)** que permite la gestión de **usuarios y tareas**, cumpliendo con los requerimientos funcionales y técnicos solicitados en la prueba técnica.

La API permite:
- Crear, consultar, actualizar y eliminar usuarios.
- Crear tareas asociadas a un usuario.
- Listar tareas por usuario.
- Actualizar el estado de una tarea (completada / no completada).
- Eliminar tareas.

El proyecto utiliza **Entity Framework Core**, **SQL Server**, **Docker** y **Swagger** para la documentación de los endpoints.

---

## 🛠 Tecnologías utilizadas
- **.NET 10**
- **C#**
- **Entity Framework Core**
- **SQL Server**
- **Docker & Docker Compose**
- **Swagger / OpenAPI**

---

## 📁 Estructura del proyecto
```
UsuarioTareasAPI
│
├── Controllers
│   ├── UsuariosController.cs
│   └── TareasController.cs
│
├── Data
│   └── AppDbContext.cs
│
├── Models
│   ├── Usuario.cs
│   └── UsuarioTareas.cs
│
├── DTOs
│   ├── UsuarioDto.cs
│   ├── TareaDto.cs
│   ├── CrearUsuarioDto.cs
│   ├── CrearTareaDto.cs
│   └── ActualizarEstadoTareaDto.cs
│
├── Migrations
│
├── Program.cs
├── appsettings.json
├── Dockerfile
├── docker-compose.yml
└── README.md
```

---

## 🚀 Ejecución del proyecto

### ▶️ Opción 1: Ejecutar con Docker (recomendado)

#### Requisitos
- Docker
- Docker Compose

#### Pasos
```bash
docker-compose up --build
```

La API estará disponible en:
```
http://localhost:5010
```

Swagger:
```
http://localhost:5010/api-docs
```

---

### ▶️ Opción 2: Ejecutar localmente (sin Docker)

#### Requisitos
- .NET SDK 10
- SQL Server

#### Pasos
1. Configurar la cadena de conexión en `appsettings.json`

2. Crear la base de datos y aplicar migraciones:
```bash
dotnet ef migrations add InitialCreate # opcional, ya que existe la migración del proyecto
dotnet ef database update
```

3. Ejecutar el proyecto:
```bash
dotnet run
```

Swagger:
```
https://localhost:{puerto}/api-docs
```

---


## ⚠️ Nota sobre puertos y ejecución en local

Si al levantar los contenedores con Docker Compose recibe un error similar a:

```
Error response from daemon: ports are not available: exposing port TCP 0.0.0.0:5000 -> 127.0.0.1:0: listen tcp 0.0.0.0:5000: bind: address already in use
```

significa que el puerto **5010** ya está siendo utilizado en su máquina. Puede solucionarlo de dos maneras:

### Opción 1: Cambiar el puerto en `docker-compose.yml`
Abre el archivo `docker-compose.yml` y modifica el puerto externo de la API. Por ejemplo:

```yaml
services:
  api:
    ports:
      - "5001:5000"  # Cambié el puerto externo a 5001
```

Luego ejecute:

```bash
docker-compose up --build
```

La API estará disponible en:

```
http://localhost:5001
```

### Opción 2: Liberar el puerto 5000
Si quiere mantener el puerto 5000, identifiquw qué proceso lo está usando y terminw el proceso:

```bash
lsof -i :5000
kill -9 <PID>
```

Después vuelve a levantar los contenedores:

```bash
docker-compose up --build
```

💡 **Tip:** Esto es normal al compartir proyectos y no afecta la funcionalidad de la API.

---

## 📄 Documentación (Swagger)

La documentación de la API está disponible mediante **Swagger** en la ruta:

```
/api-docs
```

Desde ahí se pueden probar todos los endpoints disponibles.

---

## 🔗 Endpoints principales

### 👤 Usuarios
- `POST /api/usuarios` → Crear usuario
- `GET /api/usuarios/{id}` → Obtener usuario
- `PUT /api/usuarios/{id}` → Actualizar usuario
- `DELETE /api/usuarios/{id}` → Eliminar usuario

### 📝 Tareas
- `POST /api/tareas/{usuarioId}` → Crear tarea para un usuario
- `GET /api/tareas/usuario/{usuarioId}` → Listar tareas de un usuario
- `PATCH /api/tareas/{tareaId}` → Actualizar estado de la tarea
- `DELETE /api/tareas/{tareaId}` → Eliminar tarea

---

## 🧩 Base de datos
- **Motor:** SQL Server
- **ORM:** Entity Framework Core
- **Relación:** Un usuario puede tener muchas tareas

---

## 🐳 Docker
El proyecto incluye:
- `Dockerfile` para la API
- `docker-compose.yml` para levantar la API y SQL Server

---

## 🧪 Buenas prácticas aplicadas
- Uso de DTOs para entrada y salida
- Inyección de dependencias
- Separación de responsabilidades
- Código limpio y comentado
- Swagger para documentación de endpoints

---

## ✍️ Autor
**Jonathan Vallecillos**  
Desarrollador .NET  

---

## ✅ Cumplimiento de requerimientos
✔ CRUD Usuarios  
✔ CRUD Tareas  
✔ SQL Server  
✔ Entity Framework Core  
✔ Docker  
✔ Swagger  

