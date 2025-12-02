# Sistema de Registro de Estudiantes - Examen Oliver

Sistema simplificado de registro de estudiantes desarrollado en Windows Forms con .NET Framework 4.7.2.

## Características

- **Menú lateral con 3 secciones:**
  - 📚 Estudiantes: Gestión completa de estudiantes (Agregar, Editar, Eliminar)
  - 📖 Materias: Gestión de materias/asignaturas
  - 📊 Reportes: Visualización de estadísticas e inscripciones

- **Base de datos simple:**
  - Tabla Estudiantes
  - Tabla Materias
  - Tabla Inscripciones

## Requisitos

- Visual Studio 2017 o superior
- .NET Framework 4.7.2
- SQL Server LocalDB o SQL Server Express

## Instalación

### 1. Crear la base de datos

Ejecutar el archivo `CreateDatabase.sql` en SQL Server Management Studio o en Visual Studio:

```sql
-- Abre el archivo CreateDatabase.sql y ejecuta todo el script
```

### 2. Verificar la cadena de conexión

Asegúrate de que la cadena de conexión en `App.config` apunte a tu instancia de SQL Server:

```xml
<connectionStrings>
  <add name="RegistroEstudiantesDB" 
       connectionString="Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=RegistroEstudiantesDB;Integrated Security=True" 
       providerName="System.Data.SqlClient"/>
</connectionStrings>
```

### 3. Compilar y ejecutar

1. Abre `ExamenOliver.sln` en Visual Studio
2. Presiona F5 o haz clic en "Iniciar"
3. La aplicación iniciará directamente en la pantalla principal

> **Nota:** El sistema NO requiere login, inicia directamente en el menú principal.

## Estructura del proyecto

```
examen oliver/
├── CreateDatabase.sql         # Script de base de datos
├── ExamenOliver.csproj       # Archivo de proyecto
├── App.config                # Configuración y connection string
├── Program.cs                # Punto de entrada
├── DataService.cs            # Servicio de conexión a BD
├── LoginForm.cs              # Formulario de login
├── MainForm.cs               # Formulario principal con menú
├── EstudiantesForm.cs        # Gestión de estudiantes
├── MateriasForm.cs           # Gestión de materias
├── ReportesForm.cs           # Reportes y estadísticas
└── Properties/
    └── AssemblyInfo.cs       # Información del ensamblado
```

## Base de datos

### Tablas

**Estudiantes**
- EstudianteId (PK)
- Nombre
- Apellido
- DNI
- Correo
- FechaNacimiento
- Activo
- FechaRegistro

**Materias**
- MateriaId (PK)
- NombreMateria
- Creditos
- Profesor
- Activo

**Inscripciones**
- InscripcionId (PK)
- EstudianteId (FK)
- MateriaId (FK)
- FechaInscripcion
- Calificacion

## Funcionalidades

### Estudiantes
- Agregar nuevos estudiantes con información completa
- Editar información de estudiantes existentes
- Eliminar estudiantes (eliminación lógica)
- Visualizar lista completa de estudiantes activos

### Materias
- Agregar materias con créditos y profesor asignado
- Editar información de materias
- Eliminar materias (eliminación lógica)
- Ver todas las materias disponibles

### Reportes
- Total de estudiantes activos
- Total de materias activas
- Total de inscripciones
- Lista detallada de inscripciones con estudiante y materia

## Notas

Este sistema fue creado como una versión simplificada de un sistema de gestión escolar, con énfasis en la simplicidad y facilidad de uso.
