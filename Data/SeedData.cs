using Microsoft.EntityFrameworkCore;
using InstitutoTecnico.Models;

namespace InstitutoTecnico.Data
{
    public static class SeedData
    {
        public static async Task InitializeAsync(IServiceProvider serviceProvider)
        {
            var ctx = serviceProvider.GetRequiredService<ApplicationDbContext>();

            if (!await ctx.Carreras.AnyAsync())
            {
                var agro = new Carrera
                {
                    Nombre = "Agropecuaria",
                    Descripcion = "Forma técnicos superiores con sólidos conocimientos en producción agrícola y pecuaria, manejo sostenible del suelo, cultivo y crianza de animales.",
                    PerfilProfesional = "Profesional competente en producción agrícola y pecuaria, manejo de cultivos, suelo, sanidad animal, maquinaria agrícola y transformación de productos agropecuarios.",
                    CampoLaboral = "Empresas agropecuarias, granjas, cooperativas, organismos públicos, emprendimientos rurales, producción de alimentos.",
                    TituloOtorgado = "Técnico Superior en Agropecuaria",
                    AreaFormacion = "Agrícola y Pecuaria",
                    Duracion = "3 años (modalidad anual)",
                    CargaHoraria = 3600
                };
                var alimentos = new Carrera
                {
                    Nombre = "Industria de Alimentos",
                    Descripcion = "Capacita al estudiante en procesos industriales de alimentos, control de calidad, microbiología, química y técnicas de conservación.",
                    PerfilProfesional = "Técnico competente en procesos de transformación de alimentos, control de calidad, microbiotecnología, análisis bromatológico y gestión de inocuidad.",
                    CampoLaboral = "Industrias alimentarias, laboratorios de control de calidad, plantas procesadoras, empresas de bebidas, lácteos y cárnicos.",
                    TituloOtorgado = "Técnico Superior en Industria de Alimentos",
                    AreaFormacion = "Industria y Transformación",
                    Duracion = "3 años (modalidad anual)",
                    CargaHoraria = 3600
                };
                ctx.Carreras.AddRange(agro, alimentos);
                await ctx.SaveChangesAsync();

                var mAgro = new List<Materia>
                {
                    new(){Codigo="INT-101",Nombre="Inglés Técnico",Horas=2,Anio=1,CarreraId=agro.Id},
                    new(){Codigo="BFV-102",Nombre="Botánica y Fisiología Vegetal",Horas=4,Anio=1,CarreraId=agro.Id},
                    new(){Codigo="MEA-103",Nombre="Matemática y Estadística Aplicada",Horas=4,Anio=1,CarreraId=agro.Id},
                    new(){Codigo="QUA-104",Nombre="Química Aplicada",Horas=2,Anio=1,CarreraId=agro.Id},
                    new(){Codigo="FIA-105",Nombre="Física Aplicada",Horas=2,Anio=1,CarreraId=agro.Id},
                    new(){Codigo="ECS-106",Nombre="Edafología y Conservación de Suelos",Horas=4,Anio=1,CarreraId=agro.Id},
                    new(){Codigo="AFA-107",Nombre="Anatomía y Fisiología Animal",Horas=6,Anio=1,CarreraId=agro.Id},
                    new(){Codigo="SCA-108",Nombre="Sistemas Computacionales Agropecuarios",Horas=2,Anio=1,CarreraId=agro.Id},
                    new(){Codigo="SMA-109",Nombre="Seguridad Ocupacional y Medio Ambiente",Horas=2,Anio=1,CarreraId=agro.Id},
                    new(){Codigo="DCE-110",Nombre="Desarrollo de la Creatividad y Mirada Empresarial",Horas=2,Anio=1,CarreraId=agro.Id},
                    new(){Codigo="INP-201",Nombre="Infraestructuras Productivas",Horas=2,Anio=2,CarreraId=agro.Id},
                    new(){Codigo="SAA-202",Nombre="Sanidad Animal",Horas=4,Anio=2,CarreraId=agro.Id,PrerequisitoCodigo="AFA-107"},
                    new(){Codigo="RID-203",Nombre="Riego y Drenajes",Horas=4,Anio=2,CarreraId=agro.Id},
                    new(){Codigo="PAM-204",Nombre="Producción de Animales Menores",Horas=4,Anio=2,CarreraId=agro.Id},
                    new(){Codigo="PRV-205",Nombre="Protección Vegetal",Horas=4,Anio=2,CarreraId=agro.Id},
                    new(){Codigo="NAF-206",Nombre="Nutrición Animal y Forrajes",Horas=4,Anio=2,CarreraId=agro.Id},
                    new(){Codigo="PRC-207",Nombre="Producción de Cultivos",Horas=4,Anio=2,CarreraId=agro.Id,PrerequisitoCodigo="BFV-102"},
                    new(){Codigo="MAA-208",Nombre="Maquinaria Agrícola",Horas=2,Anio=2,CarreraId=agro.Id},
                    new(){Codigo="EMP-209",Nombre="Emprendimiento Productivo",Horas=2,Anio=2,CarreraId=agro.Id},
                    new(){Codigo="PRM-301",Nombre="Producción de Animales Mayores",Horas=4,Anio=3,CarreraId=agro.Id,PrerequisitoCodigo="PAM-204"},
                    new(){Codigo="PRF-302",Nombre="Producción de Frutales",Horas=4,Anio=3,CarreraId=agro.Id},
                    new(){Codigo="AAC-303",Nombre="Agricultura en Ambientes Controlados",Horas=4,Anio=3,CarreraId=agro.Id},
                    new(){Codigo="EXA-304",Nombre="Extensión Agropecuaria",Horas=2,Anio=3,CarreraId=agro.Id},
                    new(){Codigo="AGF-305",Nombre="Agroforestería",Horas=2,Anio=3,CarreraId=agro.Id},
                    new(){Codigo="TPA-306",Nombre="Transformación de Productos Agropecuarios",Horas=4,Anio=3,CarreraId=agro.Id},
                    new(){Codigo="PRS-307",Nombre="Producción de Semillas",Horas=4,Anio=3,CarreraId=agro.Id},
                    new(){Codigo="AGP-308",Nombre="Agricultura de Precisión",Horas=2,Anio=3,CarreraId=agro.Id},
                    new(){Codigo="TMG-309",Nombre="Taller de Modalidades de Graduación",Horas=4,Anio=3,CarreraId=agro.Id}
                };

                var mAlim = new List<Materia>
                {
                    new(){Codigo="MAT-101",Nombre="Matemática Aplicada en Alimentos",Horas=4,Anio=1,CarreraId=alimentos.Id},
                    new(){Codigo="FIS-102",Nombre="Física Aplicada en Alimentos",Horas=4,Anio=1,CarreraId=alimentos.Id},
                    new(){Codigo="QMC-103",Nombre="Química Aplicada en Alimentos",Horas=6,Anio=1,CarreraId=alimentos.Id},
                    new(){Codigo="INT-104",Nombre="Inglés Técnico",Horas=2,Anio=1,CarreraId=alimentos.Id},
                    new(){Codigo="SIM-105",Nombre="Seguridad Industrial y Medio Ambiente",Horas=2,Anio=1,CarreraId=alimentos.Id},
                    new(){Codigo="EST-106",Nombre="Estadística Aplicada en la Industria de Alimentos",Horas=2,Anio=1,CarreraId=alimentos.Id},
                    new(){Codigo="OPE-107",Nombre="Operaciones Unitarias",Horas=4,Anio=1,CarreraId=alimentos.Id},
                    new(){Codigo="MAQ-108",Nombre="Máquinas y Equipos Industriales",Horas=6,Anio=1,CarreraId=alimentos.Id},
                    new(){Codigo="QMA-201",Nombre="Química Analítica e Instrumental en Alimentos",Horas=2,Anio=2,CarreraId=alimentos.Id},
                    new(){Codigo="MIC-202",Nombre="Microbiotecnología de Alimentos",Horas=4,Anio=2,CarreraId=alimentos.Id},
                    new(){Codigo="QMO-203",Nombre="Química Orgánica de Alimentos",Horas=4,Anio=2,CarreraId=alimentos.Id,PrerequisitoCodigo="QMC-103"},
                    new(){Codigo="ABR-204",Nombre="Análisis Bromatológico",Horas=4,Anio=2,CarreraId=alimentos.Id},
                    new(){Codigo="EMP-205",Nombre="Emprendimiento Productivo",Horas=4,Anio=2,CarreraId=alimentos.Id},
                    new(){Codigo="NUT-206",Nombre="Nutrición y Toxicología",Horas=4,Anio=2,CarreraId=alimentos.Id},
                    new(){Codigo="INF-207",Nombre="Industria de Frutas y Hortalizas",Horas=4,Anio=2,CarreraId=alimentos.Id,PrerequisitoCodigo="OPE-107"},
                    new(){Codigo="INL-208",Nombre="Industria de Lácteos",Horas=4,Anio=2,CarreraId=alimentos.Id},
                    new(){Codigo="SGC-301",Nombre="Sistema de Gestión de la Calidad",Horas=4,Anio=3,CarreraId=alimentos.Id},
                    new(){Codigo="INC-302",Nombre="Industria Cárnica",Horas=4,Anio=3,CarreraId=alimentos.Id,PrerequisitoCodigo="MIC-202"},
                    new(){Codigo="INB-303",Nombre="Industria de Bebidas",Horas=4,Anio=3,CarreraId=alimentos.Id},
                    new(){Codigo="INH-304",Nombre="Industria de Cereales y Harinas",Horas=4,Anio=3,CarreraId=alimentos.Id},
                    new(){Codigo="ING-305",Nombre="Industria de Grasas y Aceites",Horas=4,Anio=3,CarreraId=alimentos.Id,PrerequisitoCodigo="ABR-204"},
                    new(){Codigo="IAD-306",Nombre="Industria de Azúcares y Dulces",Horas=4,Anio=3,CarreraId=alimentos.Id},
                    new(){Codigo="INA-307",Nombre="Inocuidad Alimentaria",Horas=2,Anio=3,CarreraId=alimentos.Id},
                    new(){Codigo="TMG-308",Nombre="Taller de Modalidades de Graduación",Horas=4,Anio=3,CarreraId=alimentos.Id}
                };

                ctx.Materias.AddRange(mAgro);
                ctx.Materias.AddRange(mAlim);
                await ctx.SaveChangesAsync();
            }

            if (!await ctx.Usuarios.AnyAsync(u => u.Rol == "Administrador"))
            {
                ctx.Usuarios.Add(new Usuario
                {
                    Nombre = "Administrador",
                    Apellido = "General",
                    Username = "admin",
                    Correo = "admin@it2agosto.edu.bo",
                    PasswordHash = HashPassword("Admin123*"),
                    Rol = "Administrador"
                });
                await ctx.SaveChangesAsync();
            }

            if (!await ctx.Configuraciones.AnyAsync())
            {
                ctx.Configuraciones.Add(new Configuracion
                {
                    Id = 1,
                    Historia = "El Instituto Tecnológico '2 de Agosto' es una institución de educación superior pública ubicada en la comunidad de Alta Gracia, Iscayachi, Tarija, Bolivia. Acreditado y reconocido por su formación técnica y superior, está fuertemente orientado al sector agropecuario, ambiental y socioeconómico, potenciando el desarrollo productivo de la región.",
                    Mision = "Formar profesionales técnicos y superiores competentes, con enfoque en la innovación productiva y el manejo integral de recursos, contribuyendo al desarrollo sostenible de Tarija y Bolivia mediante una educación pública de calidad.",
                    Vision = "Ser un Instituto Técnico líder a nivel departamental y nacional en la formación de profesionales en Agropecuaria e Industria de Alimentos, reconocidos por su excelencia académica, innovación pedagógica y compromiso con el desarrollo sostenible.",
                    Objetivos = "Brindar formación técnica y superior gratuita; Promover proyectos productivos e innovadores como el manejo integral de cultivos; Potenciar competencias verdes; Fortalecer el desarrollo socioeconómico de la Provincia Méndez.",
                    Valores = "Responsabilidad, Honestidad, Compromiso, Innovación, Trabajo en equipo, Respeto al medio ambiente, Solidaridad.",
                    Autoridades = "Director General: Lic. Juan Pérez Mendoza | Subdirector Académico: Ing. María López Vargas | Jefe de Carrera Agropecuaria: Ing. Carlos Rojas | Jefe de Carrera Industria de Alimentos: Ing. Ana Gutiérrez",
                    Direccion = "Comunidad de Alta Gracia, Iscayachi, Municipio El Puente (Prov. Méndez), Tarija",
                    Telefono = "72975420",
                    Correo = "it2agosto.iscayachi@edu.bo",
                    UrlMapa = "https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d3725.123!2d-64.9358!3d-21.1234!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x93f8c5f6f6f6f6f7%3A0x8f8f8f8f8f8f8f8f!2sInstituto%20Tecnol%C3%B3gico%202%20de%20Agosto!5e0!3m2!1ses!2sbo!4v1700000000000!5m2!1ses!2sbo"
                });
                await ctx.SaveChangesAsync();
            }

            if (!await ctx.Noticias.AnyAsync())
            {
                ctx.Noticias.AddRange(
                    new Noticia { Titulo = "Inscripciones abiertas 2026", Contenido = "Se abren las inscripciones para las carreras de Agropecuaria e Industria de Alimentos. ¡ENTRADA GRATUITA! Registrate en línea y forma parte de nuestra comunidad.", Categoria = "Convocatoria", Fecha = DateTime.UtcNow },
                    new Noticia { Titulo = "Feria Agropecuaria Anual", Contenido = "Te invitamos a la feria agropecuaria donde los estudiantes presentan sus proyectos productivos del año académico.", Categoria = "Evento", Fecha = DateTime.UtcNow.AddDays(-7) },
                    new Noticia { Titulo = "Comunicado oficial", Contenido = "Se informa a toda la comunidad estudiantil que el inicio de clases está programado para la primera semana del periodo académico.", Categoria = "Comunicado", Fecha = DateTime.UtcNow.AddDays(-15) }
                );
                await ctx.SaveChangesAsync();
            }
        }

        public static string HashPassword(string password)
        {
            using var sha = System.Security.Cryptography.SHA256.Create();
            var bytes = sha.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password + "IT2AGOSTO_SALT_2026"));
            return Convert.ToBase64String(bytes);
        }

        public static bool VerifyPassword(string password, string hash) => HashPassword(password) == hash;
    }
}
