# ASP.NET Core Web Api

Ejemplo de aplicaciónn **API Rest** Para crear Departamentos y Empleados para la empresa PERFILES, S.A.

---

## 🚀 Requisitos
- [Visual Studio](https://visualstudio.microsoft.com/) o [Visual Studio Code](https://code.visualstudio.com/)  
- [.NET SDK 8](https://dotnet.microsoft.com/en-us/download/dotnet/8.0) instalado localmente para compilar y publicar el proyecto  
- [.NET Runtime 8](https://dotnet.microsoft.com/en-us/download/dotnet/8.0) instalado en el servidor IIS para ejecutar la aplicación  

---

## 📌 Configuración inicial
Para crear la tabla, los **Stored Procedures** y poder hacer rollback, ejecuta los siguientes scripts en este orden:

1. **Creación de tabla y procedimientos almacenados**  
   Ejecutar los scripts uno por uno:  Database\01_Perfiles_Create_Table_And_Sp.sql

2. **Rollback (eliminar tabla y procedimientos almacenados)**  
	Ejecutar el archivo:  Database\02_Perfiles_Rollback.sql

2. **Seed (Si desea carga inicial de datos para Departamentos y Empleados )**  
	Ejecutar el archivo:  Database\03_Perfiles_Seed.sql

---

## 🔧 Configuración en entorno local
Para probar la aplicaciónn en **Visual Studio** o **Visual Studio Code**:

1. Localiza el archivo `launchSettings.json` en el proyecto WebApi.
2. Agrega o modifica la variable de entorno:

```json
"DB_HOST": "localhost"
"DB_USER": "your-user"
"DB_PASS": "your-pass"
"DB_PORT": "port-of-sqlserver"
"DB_DATABASE": "your-database"
"DB_PROVIDER": "SqlServer|Oracle"
```

## 🌐 Despliegue en IIS
Si deseas montar la aplicación en un servidor IIS:
Crea una variable de entorno de sistema con la siguiente configuración:
Clave (Key): API_PERFILES
Valor (Value): la URL generada por el IIS donde esta publicado el proyecto WebApi.

```json
DB_HOST = localhost 
DB_USER = your-user 
DB_PASS = your-pass 
DB_PORT = port-of-sqlserver 
DB_DATABASE = your-database 
DB_PROVIDER = SqlServer|Oracle
```