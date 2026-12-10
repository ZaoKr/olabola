# GUÍA DE EXAMEN - PlantillaExamenWeb2

Plantilla mínima: **.NET 11 + PostgreSQL + Entity Framework Core + JWT**.
Objetivo: en menos de 20 minutos adaptar el CRUD a la entidad del enunciado.

---

## Checklist de 5 pasos

### Paso 1 - Reemplazo global de namespace y nombre del proyecto

1. Renombra la carpeta y el archivo `PlantillaExamenWeb2.csproj` con el nombre
   del examen (ej. `ExamenWeb2.csproj`).
2. En VS Code / Visual Studio usa **Buscar y reemplazar en todos los archivos**:
   - Buscar: `PlantillaExamenWeb2`
   - Reemplazar: `ExamenWeb2` (o el nombre que pida el profesor)
3. Revisa que no quede ninguna referencia vieja:

```bash
grep -rl "PlantillaExamenWeb2" . --exclude-dir=bin --exclude-dir=obj
```

Si queda una, el build falla con:

```text
CS0246: The type or namespace name 'PlantillaExamenWeb2' could not be found
```

**También cambia** `Jwt:Issuer` y `Jwt:Audience` en `appsettings.json` si el
profesor pide un nombre distinto. No es obligatorio para que funcione, pero es
más limpio.

---

### Paso 2 - Cambiar la base de datos

Edita `appsettings.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Host=localhost;Port=5432;Database=EXAMEN;Username=postgres;Password=1234;"
}
```

- Cambia `Database=plantilla_examen` por el nombre que pida el examen.
- Verifica el usuario/puerto del laboratorio. Si PostgreSQL no está corriendo,
  cualquier endpoint devuelve **500** con `Connection refused`.
- La clave `Jwt:Key` debe tener **32 caracteres o más**. Si la acortas, el login
  falla con `IDX10720` y el proyecto puede ni siquiera arrancar.

Todavía **no** ejecutes `dotnet ef database update`: primero hay que crear la
migración en el Paso 3. Si lo ejecutas ahora, EF crea la base vacía (sin
tablas) y el primer endpoint falla con `42P01: relation ... does not exist`.

---

### Paso 3 - Crear modelos, DbSet, tablas y migración

1. Crea el modelo en `Models/` heredando de `BaseEntity`:

```csharp
public class Cliente : BaseEntity
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Ci { get; set; } = string.Empty;
}
```

No repitas `State`, `Slug`, `CreatedAt`, `UpdatedAt` ni `DeletedAt`: ya vienen
de `BaseEntity`.

2. Agrega el `DbSet` en `Data/AppDbContext.cs`:

```csharp
public DbSet<Cliente> Clientes => Set<Cliente>();
```

3. Agrega el nombre de tabla en `OnModelCreating`:

```csharp
modelBuilder.Entity<Cliente>().ToTable("clientes");
```

4. Si hay relación 1:N, agrega la FK en el modelo y descomenta/adapta el bloque
   `HasOne / WithMany / HasForeignKey / OnDelete` que está comentado en
   `AppDbContext.cs`. Sin esa configuración, EF puede no reconocer la relación,
   crear una columna sombra que no coincide con tu DTO, o el INSERT puede fallar
   porque la FK no existe en la tabla.

5. Genera y aplica la migración:

```bash
dotnet ef migrations add inicial
dotnet ef database update
```

6. Copia `MoldeController.cs` a `ClienteController.cs` y reemplaza:
   - `MoldeController` -> `ClienteController`
   - `ProductoEjemplo` -> `Cliente`
   - `ProductoEjemploDto` -> `ClienteDto`
   - `_context.ProductosEjemplo` -> `_context.Clientes`

> La ruta sale sola de `[Route("api/v1/[controller]")]`:
> `ClienteController` = `/api/v1/Cliente`.

**Error típico si olvidas la migración:**

```text
Npgsql.PostgresException 42P01: relation "clientes" does not exist
```

Solución: `dotnet ef migrations add ...` + `dotnet ef database update`.

---

### Paso 4 - Ajustar AuthController y DTOs

Si el enunciado pide más datos del usuario (nombre, apellido, rol, teléfono):

1. Agrega los campos en `Models/User.cs`.
2. Agrega los mismos campos en `DTOs/AuthDtos.cs` (`RegisterDto`).
3. Mapéalos en `AuthController.Register` al construir el `User`.
4. Genera una migración nueva y actualiza la base.
5. Si piden roles, agrega el claim y protege endpoints:

```csharp
// En GenerateToken:
new Claim(ClaimTypes.Role, user.Role)

// En el controlador:
[Authorize(Roles = "Admin")]
```

Si el login debe ser por email en vez de username, cambia `LoginDto.Username`
por `LoginDto.Email` y la consulta de `Login`.

**Regla de oro:** el DTO solo lleva lo que el cliente escribe. `Id`, `State`,
`Slug`, `CreatedAt`, `UpdatedAt` y `DeletedAt` los pone el servidor.

---

### Paso 5 - Compilar, ejecutar y probar

```bash
rm -rf bin obj          # Linux
dotnet build            # debe dar 0 errores
dotnet run              # escucha en http://localhost:5000
```

En Windows PowerShell:

```powershell
Remove-Item -Recurse -Force bin, obj
dotnet build
dotnet run
```

Prueba en este orden:

1. `POST /api/v1/Auth/register` -> 200.
2. `POST /api/v1/Auth/login` -> 200 + token.
3. Copia el token y en FastPost agrega el header:
   `Authorization: Bearer <token>`.
4. `GET /api/v1/Molde` -> 200 con lista (o `[]`).
5. `POST /api/v1/Molde` -> 200 con el registro creado.
6. `GET /api/v1/Molde/{id}` -> 200.
7. `PUT /api/v1/Molde/{id}` -> 200 con `UpdatedAt`.
8. `DELETE /api/v1/Molde/{id}` -> 200; luego el GET ya no lo muestra.
9. `GET /api/v1/Molde` **sin token** -> 401.

---

## Tabla de errores HTTP en FastPost

| Código | Nombre | Causa típica en esta plantilla | Solución rápida |
|--------|--------|--------------------------------|-----------------|
| **400** | Bad Request | JSON mal formado; falta una llave `}`; campo obligatorio vacío; `precio` o `stock` inválido; `username`/`email` duplicado; tipo incorrecto (`"precio": "abc"`); falta `Content-Type: application/json`. | Revisa el body, los nombres de propiedades y las validaciones. FastPost te muestra el `message` devuelto. |
| **401** | Unauthorized | No enviaste token; falta la palabra `Bearer`; token vencido; token firmado con otra `Jwt:Key`; `Issuer`/`Audience` no coinciden; usuario con `State.Disable`; login con credenciales incorrectas. | Haz login de nuevo, copia el token completo y usa `Authorization: Bearer <token>`. Verifica `Jwt` en `appsettings.json`. |
| **404** | Not Found | URL mal escrita (`/api/v1/Moldes` en vez de `/api/v1/Molde`); Id inexistente; registro deshabilitado; controlador sin `[ApiController]`/`[Route]`; falta `app.MapControllers()`. | Compara la ruta con el nombre de la clase sin `Controller`. Verifica el Id y que `State == Enable`. |
| **405** | Method Not Allowed | Usaste el verbo incorrecto: `GET` a un endpoint `[HttpPost]`, `POST` a un `[HttpPut]`, `DELETE` a un `[HttpGet]`. La ruta existe pero no ese método. | Revisa el verbo en el atributo (`[HttpGet]`, `[HttpPost]`, `[HttpPut]`, `[HttpDelete]`) y en FastPost. |
| **500** | Internal Server Error | Excepción no controlada; PostgreSQL apagado; tabla/columna inexistente; falta migración; FK inválida (23503); clave JWT menor a 32 caracteres; `DateTime.Now` sin el switch de Npgsql; `NullReferenceException`; credenciales de BD incorrectas. | Lee la consola donde corre `dotnet run`: ahí está el stack trace exacto. Luego `dotnet ef database update` y revisa la cadena de conexión. |

> **Extra:** si FastPost muestra **415 Unsupported Media Type**, olvidaste el
> header `Content-Type: application/json` en un POST/PUT.

---

## Rutas de la plantilla

| Método | Ruta | Token | Descripción |
|--------|------|:-----:|-------------|
| POST | `/api/v1/Auth/register` | No | Registra usuario |
| POST | `/api/v1/Auth/login` | No | Devuelve JWT |
| GET | `/api/v1/Molde` | Sí | Lista activos |
| GET | `/api/v1/Molde/{id}` | Sí | Busca por Id |
| POST | `/api/v1/Molde` | Sí | Crea |
| PUT | `/api/v1/Molde/{id}` | Sí | Actualiza |
| DELETE | `/api/v1/Molde/{id}` | Sí | Borrado lógico |

> `[controller]` toma el nombre de la clase sin la palabra `Controller`.
> `MoldeController` -> `Molde`. El enrutamiento no distingue mayúsculas.

---

## Errores de compilación que ya están resueltos en la plantilla

| Error | Significado | Causa |
|-------|-------------|-------|
| `NETSDK1045` | El SDK no soporta `net11.0` | Instala .NET 11 o cambia `TargetFramework`. |
| `CS0246` | No encuentra un tipo/namespace | Quedó un `using` con el nombre viejo tras el reemplazo global. |
| `CS1061` | No existe la propiedad/método | Olvidaste el `DbSet`, renombraste una propiedad o no copiaste el `using`. |
| `CS8618` | Propiedad no nullable sin inicializar | Usa `= string.Empty;` en los modelos/DTOs. |
| `CS0103` | El nombre no existe en el contexto | Falta un `using` (por ejemplo `Microsoft.EntityFrameworkCore` para `AnyAsync`). |

---

## Regla de oro para el examen

1. **Primero compila, después embellece.** Copia el molde, cambia nombres y
   arranca. No agregues relaciones complejas hasta que el CRUD básico responda.
2. **Cada cambio de modelo = migración nueva.**
3. **Cada endpoint protegido = token en FastPost.**
4. **Cada 500 = mirar la consola, no adivinar.**
5. **Cada `DateTime.Now` en un modelo/controlador depende del switch de Npgsql
   en `Program.cs`.**
## Cirugía rápida: qué palabra cambiar exactamente

### 1. Al duplicar `MoldeController.cs` (usar Ctrl + H con `Aa` activado)
Haz los reemplazos estrictamente en este orden (de la palabra más larga a la más corta para no pisar nombres):
1. `ProductosEjemplo` -> Nombre de tu `DbSet` en `AppDbContext` (ej. `Planes`)
2. `ProductoEjemploDto` -> Nombre de tu DTO nuevo (ej. `PlanDto`)
3. `ProductoEjemplo` -> Nombre de tu clase en `Models/` (ej. `Planes`)

Luego cambia arriba `public class MoldeController` por tu controlador nuevo, borra las propiedades subrayadas en rojo (`Codigo`, `Stock`, etc.) y pon tus validaciones `if` antes de `SaveChangesAsync()`.

### 2. Al conectar dos tablas en `AppDbContext.cs` (Relación 1 a Muchos)
Primero asegúrate de poner en el modelo hijo tanto el ID como el objeto padre:
`public int PadreId { get; set; }`
`public ClasePadre? PropiedadPadre { get; set; }`

Luego descomenta el bloque en `OnModelCreating` y cambia solo tres cosas:
- `TablaHija` -> La clase que lleva el `...Id` adentro (ej. `Inscripciones`)
- `PropiedadPadre` -> El objeto padre que declaraste en la hija (ej. `h.Plan`)
- `PadreId` -> El número entero que declaraste en la hija (ej. `h.PlanId`)
