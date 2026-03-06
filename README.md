# Solución Prueba Técnica - Gestión de Inventario Dinet

Esta solución implementa un sistema de Gestión de Movimientos de Inventario utilizando una arquitectura en capas (N-Layer) con .NET Framework 4.7.2 y SQL Server.

## 🚀 Tecnologías Utilizadas

- **Backend:** C# ASP.NET MVC (.NET Framework 4.7.2).
- **Acceso a Datos:** ADO.NET (Pure ADO.NET con Stored Procedures).
- **Frontend:** Bootstrap 5, jQuery, SweetAlert2.
- **Base de Datos:** SQL Server.

## 📂 Estructura del Proyecto

- **Dinet.Web:** Capa de presentación (MVC).
- **Dinet.BLL:** Capa de Lógica de Negocio (Business Logic Layer).
- **Dinet.DAL:** Capa de Acceso a Datos (Data Access Layer).
- **Dinet.Entidades:** Clases de entidad que representan la tabla `MOV_INVENTARIO`.

## 🛠️ Configuración e Instalación

### 1. Base de Datos
Ejecute el script SQL ubicado en la carpeta de base de datos para crear la estructura necesaria:
- **Archivo:** `Database/script.sql`
- El script creará la base de datos `InventarioDB`, la tabla con su clave primaria compuesta de 7 campos y los procedimientos almacenados de CRUD.

### 2. Conexión SQL
Actualice la cadena de conexión en el archivo `Web.config` del proyecto **Dinet.Web**:
```xml
<connectionStrings>
  <add name="InventarioDBCon" connectionString="Data Source=TU_SERVIDOR;Initial Catalog=InventarioDB;Integrated Security=True" providerName="System.Data.SqlClient" />
</connectionStrings>
```

### 3. Ejecución
1. Abra la solución `Dinet.sln` en Visual Studio.
2. Restaure los paquetes NuGet (Clic derecho en la solución -> Restaurar Paquetes NuGet).
3. Establezca **Dinet.Web** como Proyecto de Inicio.
4. Presione ejecutar. El sistema abrirá el Dashboard principal en el puerto `55555`.

## ✨ Características Implementadas

- **CRUD Completo:** Listado, Creación, Edición y Eliminación mediante AJAX (sin recarga de página).
- **Validaciones:** Cantidad entera mayor o igual a 1, límites de caracteres según esquema DB.
- **UI Premium:** Diseño profesional con modales, fuentes modernas (Inter) y alertas interactivas.
- **Localización:** Configurado para la zona horaria y cultura de Perú (`es-PE`).
- **Campos de Referencia:** Soporte completo para los 5 documentos de referencia solicitados.

---
*Desarrollado por José Luis Bayona García, 2026*
