# Instituto Técnico 2 de Agosto — ASP.NET Core MVC

Sistema web completo para el Instituto Técnico 2 de Agosto con 2 carreras técnicas (Agropecuaria e Industria de Alimentos), 3 años de duración, **entrada GRATUITA**.

## 🧱 Stack Técnico
- ASP.NET Core 8.0 MVC
- C# / Entity Framework Core 8
- SQLite (un solo archivo `InstitutoTecnico.db`, sin servidor externo ni contraseñas)
- Bootstrap 5.3 + Bootstrap Icons
- Autenticación por Cookies con 2 roles (Administrador / Estudiante) — incluida en el framework de .NET 8, sin paquetes extra

## 📁 Estructura del Proyecto
```
InstitutoTecnico/
├── InstitutoTecnico.csproj
├── Program.cs                       ← Entry point / DI / Auth / Seed
├── appsettings.json                 ← Cadena de conexión
├── appsettings.Development.json
├── Properties/launchSettings.json
│
├── Models/
│   ├── Usuario.cs
│   ├── Estudiante.cs
│   ├── Carrera.cs
│   ├── Materia.cs                   ← Plan de estudios
│   ├── Pago.cs
│   ├── Noticia.cs
│   ├── Contacto.cs
│   └── Configuracion.cs             ← Misión, Visión, Imágenes
│
├── Data/
│   ├── ApplicationDbContext.cs      ← EF Core DbContext
│   └── SeedData.cs                  ← Datos iniciales (carreras, admin)
│
├── Repositories/                    ← Patrón Repository
│   ├── IUsuarioRepository.cs / UsuarioRepository.cs
│   ├── IEstudianteRepository.cs / EstudianteRepository.cs
│   ├── ICarreraRepository.cs / CarreraRepository.cs
│   ├── IPagoRepository.cs / PagoRepository.cs
│   ├── INoticiaRepository.cs / NoticiaRepository.cs
│   └── IContactoRepository.cs / ContactoRepository.cs
│
├── ViewModels/
│   ├── LoginVM.cs
│   ├── RegistroVM.cs
│   ├── AdminDashboardVM.cs
│   └── ReportesVM.cs
│
├── Controllers/
│   ├── HomeController.cs            ← Inicio, Nosotros, Carreras, Noticias, Contacto
│   ├── AccountController.cs         ← Login, Registro, Logout, ForgotPassword
│   ├── AdminController.cs           ← Panel admin completo (CRUD)
│   ├── EstudianteController.cs      ← Panel del estudiante
│   └── ContactoController.cs        ← Recibe mensajes del sitio
│
├── Views/
│   ├── _ViewStart.cshtml / _ViewImports.cshtml
│   ├── Shared/
│   │   ├── _Layout.cshtml           ← Layout principal (verde/blanco)
│   │   └── _AdminLayout.cshtml      ← Layout del panel admin
│   ├── Home/
│   │   ├── Index.cshtml             ← Banner + Historia + Misión + Visión + Carreras + Noticias
│   │   ├── Nosotros.cshtml          ← Historia, Misión, Visión, Autoridades, Galería
│   │   ├── Carreras.cshtml          ← Plan de estudios completo (3 tablas)
│   │   ├── Admisiones.cshtml        ← Requisitos + ENTRADA GRATUITA
│   │   ├── Noticias.cshtml          ← Filtrable por categoría
│   │   └── Contacto.cshtml          ← Formulario + Mapa
│   ├── Account/
│   │   ├── Login.cshtml
│   │   ├── Register.cshtml
│   │   ├── ForgotPassword.cshtml
│   │   └── AccessDenied.cshtml
│   ├── Admin/                       ← Panel administrativo completo
│   │   ├── Index.cshtml             ← Dashboard
│   │   ├── Estudiantes.cshtml / EditarEstudiante.cshtml
│   │   ├── Carreras.cshtml / EditarCarrera.cshtml
│   │   ├── Pagos.cshtml / EditarPago.cshtml / CrearPago.cshtml
│   │   ├── Noticias.cshtml / EditarNoticia.cshtml / CrearNoticia.cshtml
│   │   ├── Usuarios.cshtml
│   │   ├── Contactos.cshtml
│   │   ├── Configuracion.cshtml     ← Editar Misión/Visión/Imágenes
│   │   └── Reportes.cshtml          ← Exportación Excel
│   └── Estudiante/
│       ├── Dashboard.cshtml
│       ├── Perfil.cshtml
│       └── Pagos.cshtml             ← Registrar pago + descargar comprobante
│
├── wwwroot/
│   ├── css/site.css                 ← Estilos personalizados verde/blanco
│   └── js/site.js                   ← Scripts (alertas, confirmar eliminar, preview)
│
└── ViewModels/, Repositories/        ← Patrón repository / view models

El esquema de la base SQLite se crea automáticamente al arrancar
(Database.EnsureCreatedAsync en Program.cs) — no hay carpeta Migrations.
```

## ⚙️ Instalación y ejecución

### 1) Requisitos
- .NET 8 SDK
- La herramienta `dotnet-ef` (una sola vez, si no la tienes):
  ```bash
  dotnet tool install --global dotnet-ef
  ```

### 2) Generar la migración inicial (solo la primera vez)
```bash
dotnet ef migrations add InitialCreate
```
Esto crea la carpeta `Migrations/` con el esquema completo a partir de los modelos (`Usuario`, `Estudiante`, `Carrera`, `Materia`, `Pago`, `Noticia`, `Contacto`, `Configuracion`).

### 3) Ejecutar
```bash
dotnet run
```
o, si estás desarrollando:
```bash
dotnet watch
```
Al arrancar, `Program.cs` aplica automáticamente las migraciones pendientes (`Database.MigrateAsync()`), creando `InstitutoTecnico.db` (SQLite) y cargando los datos iniciales (carreras, materias, usuario admin). No hace falta ningún servidor de base de datos ni `dotnet ef database update` manual.

### 4) Si cambias algún modelo más adelante
```bash
dotnet ef migrations add NombreDelCambio
dotnet run
```
La nueva migración se aplica sola al arrancar.

Si en algún momento quieres reiniciar los datos desde cero, borra `InstitutoTecnico.db` y vuelve a correr `dotnet run` (las migraciones ya existentes se vuelven a aplicar).

## 🔐 Credenciales del Admin (creadas automáticamente)
- **Usuario:** `admin`
- **Contraseña:** `Admin123*`

## ✨ Funcionalidades implementadas
- 2 roles (Administrador / Estudiante) con autorización por políticas
- Registro/Login/Logout/Forgot Password
- CRUD completo para Estudiantes, Carreras, Pagos, Noticias, Usuarios, Contactos, Configuración
- Plan de estudios (Malla curricular) precargado para ambas carreras
- Dashboard con estadísticas + gráficos
- Buscador de estudiantes (tiempo real)
- Reportes imprimibles + Exportación CSV (Excel) para Estudiantes y Pagos
- Bandeja de mensajes de contacto
- Editor de Misión, Visión, Objetivos, Valores, Autoridades, Imágenes
- Comprobante descargable (HTML imprimible)
- Confirmaciones visuales con Bootstrap alerts
- Diseño 100% responsivo, paleta verde (#0d6e3a) + blanco
- **Entrada al Instituto GRATUITA** destacada en banners

## 🎨 Stack visual
- Bootstrap 5.3.2
- Bootstrap Icons 1.11.1
- Paleta verde institucional: `#0d6e3a` / `#1e8e4a` / `#084d27`
- Cards con hover, badges de carrera, secciones con `section-title`
- Banner "ENTRADA GRATUITA" en el header de todas las páginas publiques
