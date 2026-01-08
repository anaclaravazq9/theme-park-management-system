# Guía de Instalación (Windows)

## 🧩 1. Requisitos previos
Antes de comenzar, asegurarse de tener:

- IIS habilitado
- ASP.NET Core Hosting Bundle (incluye AspNetCoreModuleV2) instalado
- URL Rewrite Module instalado
- Microsoft SQL Server Express y SQL Server Management Studio (SSMS) instalados

## 🗄️ 2. Configuración inicial de la Base de Datos
### 🔗 2.1 Conectarse al servidor SQL
1. Abrir SSMS.
2. Ir a Archivo → Conectar explorador de objetos
3. Completar
    - Servidor: ````localhost, 1433````
    - Autenticación: Autenticación de Windows
4. Hacer click en Conectar.

### 🏗️ 2.2 Crear la base de datos
1. En el panel lateral izquierdo, click derecho en Bases de datos → Nueva base de datos.
2. Nombre: ParqueDb.
3. Aceptar

## 📥 3. Cargar la Base de Datos
1. En el panel lateral, clic derecho en ParqueDb → Nueva consulta.
2. Copiar uno de los scripts disponibles:

    | Script | Contenido |
    | --- | --- |
    | [````bdd-vacía.sql````](./bdd-vacía.sql) | Tablas + admin inicial |
    | [````bdd-con-datos.sql````](./bdd-con-datos.sql) | Tablas + datos de prueba + admin inicial |

3. Ejecutar con Alt + X.
4. Verificar la creación de las tablas.:
    - Navegar a ParqueDb → Tablas.
    - Si no aparecen, presionar F5.

**📌 Notas:**
- Usuario administrador por defecto: admin@sistema.com, contraseña Admin123$
- [````bdd-con-datos.sql````](./bdd-con-datos.sql) incluye datos de prueba detallados en el Anexo 7 de la documentación.

## 🖥️ 4. Deploy del Backend (WebAPI) en IIS
### 📁 4.1 Preparar carpetas
Crear en ````C:\inetpub````:
- ````parque-back````: pegar dentro el contenido de [Aplicación/parque-back](../Aplicación/parque-back/)
- ````Plugins````: pegar dentro el contenido de [Aplicación/Plugins](../Aplicación/Plugins/)
- (Opcional) ````Interfaces```` : pegar dentro el contenido de [Aplicación/Interfaces](../Aplicación/Interfaces/). Para facilitar el desarrollo de plugins externos (acceso a los dlls que se deben importar).

### 🔐 4.2 Asignar permisos a IIS
Para cada carpeta:
1. Clic derecho → Propiedades
2. Ir a Seguridad → Editar → Agregar
3. Agregar:
    - ````IUSR````
    - ```IIS_IUSRS```
4. Asignar Control total a ambos usuarios.
5. Aplicar y aceptar.

### 🌐 4.3 Crear el sitio WebAPI en IIS
1. Abrir IIS: ````Windows + R```` → escribir ````inetmgr```` → ````Enter````.
2. Panel izquierdo → Sitios → Agregar sitio web
3. Completar:
    | Campo       | Valor                    |
    | ----------- | ------------------------ |
    | Nombre      | `parque-webapi`          |
    | Ruta física | `C:\inetpub\parque-back` |
    | Puerto      | **8000**                 |
4. Confirmar
5. Verificar que exista un Application Pool llamado **parque-webapi** (en el panel izquierdo, en Grupos de aplicaciones). Si no existe, crearlo manualmente.

### 🛡️ 4.4 Dar permisos de Base de Datos al AppPool
1. Abrir SSMS.
2. En el menú lateral, ir a Seguridad → Inicios de sesión → Nuevo inicio de sesión.
4. En Nombre de inicio de sesión escribir: `IIS APPPOOL\parque-webapi`
5. Ir a Roles del servidor → marcar sysadmin.
6. Confirmar.
---
✔️ Ahora el backend debería funcionar en: 👉 [**http://localhost:8000/**](http://localhost:8000/). Se puede probar utilizando Postman.

## 🎨 5. Deploy del Frontend en IIS
### 📁 5.1 Preparar carpeta del frontend
1. `Ir a C:\inetpub\wwwroot`.
2. Crear la carpeta: `parque-front`
3. Copiar dentro el contenido de [Aplicación/parque-front](../Aplicación/parque-front/)

### 🌐 5.2 Crear el sitio del frontend en IIS
1. En IIS → Sitios → Agregar sitio web
2. Completar:
    | Campo       | Valor                             |
    | ----------- | --------------------------------- |
    | Nombre      | `parque-front`                    |
    | Ruta física | `C:\inetpub\wwwroot\parque-front` |
    | Puerto      | **8081**                          |
3. Confirmar.

---
El frontend queda disponible en:👉 [**http://localhost:8081/**](http://localhost:8081/)


## ⚙️ 6. Notas importantes
### 🔌 6.1 Puertos y URLs
| Componente         | Puerto | URL                                            |
| ------------------ | ------ | ---------------------------------------------- |
| Backend (.NET)     | 8000   | [http://localhost:8000](http://localhost:8000) |
| Frontend (Angular) | 8081   | [http://localhost:8081](http://localhost:8081) |

Si se cambian puertos o máquinas, actualizar:

#### 🟦 Backend — `parque-back/appsettings.json`
```
"AllowedOrigins": "http://NUEVA-URL-FRONT,http://localhost:4200"
```

#### 🟧 Frontend — archivo compilado (`main-FFMIYWWH...`)

Buscar `"localhost"` y reemplazar:
```
apiUrl: "http://NUEVA-URL-BACKEND"
```

### 🐳 6.2. Uso con Docker (Opcional)
Si se desea usar SQL Server en Docker:
1. Usar el archivo [**`docker-compose.yml`**](./docker-compose.yml)
2. En parque-back/appsettings.json modificar:
    ```
    "UseDockerDb": true
    ```
Los permisos de carpeta y AppPools en IIS dependen del entorno local.