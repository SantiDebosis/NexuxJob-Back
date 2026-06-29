# NexusJob API

NexusJob es una plataforma backend de vanguardia para la gestión de bolsas de empleo con validación técnica automatizada en tiempo real y un entorno de muro social interactivo. 

Este sistema fue diseñado bajo los estándares más estrictos de **Arquitectura Limpia (Clean Architecture)**, implementando una **abstracción total** mediante los patrones de diseño **Repository** y **Service** a través de interfaces puras en todas sus capas, desacoplando por completo los controladores de la persistencia de datos (Entity Framework Core) y cumpliendo estrictamente con los principios SOLID e Inversión de Dependencias.

---

## 🚀 Características Principales y Reglas de Negocio

La API cubre al 100% las especificaciones requeridas para el proyecto de tesis:
- **Sección General y Sistema (RF-G01 a RF-G05):** Manejo de tres roles de usuario (`Candidato`, `Empresa` y `Admin`). El rol de Administrador está blindado contra registros públicos y solo se asigna de manera directa en la base de datos. La sesión se mantiene de forma segura usando tokens JWT (JSON Web Tokens) y Cookies seguras con directiva `HttpOnly`.
- **Landing Page e Inicio (RF-L01 a ...):** Validaciones rigurosas en el registro público de usuarios y redirección controlada por negocio.
- **Sección "Busco Empleo" (RF-C01 a RF-C06):** Soporte completo para perfiles de candidatos, almacenamiento y persistencia del path/URL de currículums en formato PDF, listado dinámico de ofertas de trabajo activas y sección de seguimiento del historial de postulaciones.
- **Evaluación Técnica Automatizada y síncrona (RF-C04, RF-C05, RF-E03):** Al aplicar a una vacante, el candidato debe responder de manera obligatoria un examen técnico de exactamente 5 preguntas. El sistema evalúa las respuestas en tiempo real de forma síncrona, guarda la puntuación final de manera inmediata y genera un ranking jerárquico de aplicantes para la empresa ordenados de mayor a menor puntaje.
- **Sección "Ofrezco Empleo" (RF-E01 a RF-E05):** Formulario empresarial para estructurar vacantes con modalidad (Presencial, Híbrido, Remoto) y fecha de vencimiento. El listado de ofertas realiza una limpieza automática filtrando aquellas cuya fecha de caducidad haya expirado.
- **Muro Social e Interacción (RF-S01 a RF-S03):** Feed común e interactivo que permite a candidatos y empresas generar publicaciones de texto o enlaces a archivos, con un sistema de comentarios y capacidad de moderación (eliminación física) total para el rol Administrador.
- **Panel de Administrador (RF-A01 a RF-A03):** Acceso analítico de lectura a todas las ofertas, métricas globales de postulación y facultad de eliminación definitiva de perfiles en caso de soporte.

---

## 🛠️ Tecnologías Utilizadas

- **Framework Principal:** .NET 8 / ASP.NET Core Web API
- **ORM (Mapeador Objeto-Relacional):** Entity Framework Core 9.0.0 (Enfoque Code-First)
- **Motor de Base de Datos:** SQL Server
- **Autenticación y Autorización:** JWT (Json Web Tokens) & Cookie Authentication Services
- **Mapeo de Objetos y DTOs:** AutoMapper
- **Seguridad Criptográfica:** BCrypt.Net (Hashing con Salt de factor 13 para contraseñas)

---

## 📁 Estructura Definitiva del Proyecto

La solución se organiza en paquetes lógicos independientes para asegurar que los controladores no conozcan la infraestructura de acceso a datos:

```text
NexusJob/
│
├── Config/                  # Contexto de Base de Datos (ApplicationDbContext) y Perfiles de AutoMapper (Mapping)
├── Controllers/             # Controladores HTTP puros. Dependen únicamente de Interfaces de Servicios
├── Enums/                   # Constantes globales del sistema y Roles definidos (ROLE.cs)
├── Models/                  # Entidades de dominio segregadas por módulos lógicos
│   ├── Empleo/              # Vacante, PreguntaTecnica, Postulacion
│   ├── Muro/                # Publicacion, Comentario
│   ├── Role/                # Role, UserRoles
│   └── User/                # Entidad User y estructura de DTOs encapsulados
├── Repositories/            # Capa de Persistencia. Repositorio Genérico y repositorios específicos con Interfaces
├── Services/                # Capa de Negocio y Casos de Uso. Implementación de Interfaces de Servicios puras
└── Utils/                   # Custom Exceptions (HttpResponseError), respuestas formateadas y filtros de Swagger