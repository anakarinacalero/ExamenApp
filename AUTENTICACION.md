# Sistema de Autenticación — Examen API

## 1. Contexto y decisiones de diseño

El sistema maneja dos tipos de personas con propósitos completamente distintos:

| Tipo | Tabla | ¿Se autentica? | ¿Cómo accede? | Propósito |
|---|---|---|---|---|
| Postulante | `tDSVUSRusuarioE` | ✅ Sí | Registro público | Tomar el examen |
| Empleado | `tDSVEMPempleadoE` | ✅ Sí | Creado por admin | Controlar evaluación y generación de preguntas |

**Decisiones clave tomadas:**

- El email vive **solo** en `tDSVAUTHcredencialE`. No se duplica en ninguna otra tabla.
- El **registro público** solo crea postulantes — nunca empleados. Los empleados son creados por un admin.
- `tDSVUSRusuarioE` tiene `auth_id` (nullable, FK) para vincular el postulante a sus credenciales.
- `tDSVEMPempleadoE` tiene `auth_id` (NOT NULL, FK, UNIQUE) — todo empleado tiene una credencial.
- El **login es único** para ambos tipos. La distinción se resuelve internamente buscando primero en empleados, luego en usuarios.
- Los refresh tokens se guardan en BD para poder revocarlos (logout real, rotación de tokens).
- Los roles de postulantes son fijos (`"Postulante"`). Los de empleados viven en la columna `role`.
- El **primer admin** no puede crearse vía UI (requiere estar autenticado como admin). Se crea automáticamente al arrancar la API a través de un startup seeder que lee las credenciales desde user secrets.

---

## 2. Base de datos

### Jerarquía de tablas

```
tDSVAUTHcredencialE   (auth_id PK)
    ├── tDSVEMPempleadoE      → auth_id FK, NOT NULL, UNIQUE  (relación 1-a-1)
    ├── tDSVUSRusuarioE       → auth_id FK, NULL,     UNIQUE  (relación 1-a-1 opcional)
    └── tDSVAUTHrefreshTokenD → auth_id FK                    (relación 1-a-muchos)
```

### `tDSVAUTHcredencialE` — Credenciales

```sql
CREATE TABLE tDSVAUTHcredencialE
(
    auth_id       INT           NOT NULL IDENTITY(1,1),
    email         NVARCHAR(255) NOT NULL,
    password_hash NVARCHAR(255) NOT NULL,
    is_active     BIT           NOT NULL DEFAULT 1,
    created_at    DATETIME2     NOT NULL DEFAULT SYSDATETIME(),
    last_login_at DATETIME2     NULL,

    CONSTRAINT PK_tDSVAUTHcredencialE       PRIMARY KEY (auth_id),
    CONSTRAINT UQ_tDSVAUTHcredencialE_email UNIQUE      (email)
);
```

- `password_hash` guarda el resultado de PBKDF2, **no** la contraseña en texto plano.
- `is_active` permite deshabilitar cuentas sin borrarlas (soft disable).
- `last_login_at` es nullable — una cuenta recién creada aún no ha hecho login.

### `tDSVUSRusuarioE` — Postulantes

```sql
CREATE TABLE tDSVUSRusuarioE
(
    user_id    INT           NOT NULL IDENTITY(1,1),
    first_name NVARCHAR(100) NOT NULL,
    last_name  NVARCHAR(100) NOT NULL,
    auth_id    INT           NULL,

    CONSTRAINT PK_tDSVUSRusuarioE      PRIMARY KEY (user_id),
    CONSTRAINT UQ_tDSVUSRusuarioE_auth UNIQUE      (auth_id),
    CONSTRAINT FK_tDSVUSRusuarioE_Auth
        FOREIGN KEY (auth_id) REFERENCES tDSVAUTHcredencialE (auth_id)
);
```

- `auth_id NULL` permite postulantes pre-existentes sin cuenta de acceso.
- `UNIQUE (auth_id)` enforza la relación 1-a-1: una credencial, un postulante.

### `tDSVEMPempleadoE` — Empleados

```sql
CREATE TABLE tDSVEMPempleadoE
(
    employee_id  INT           NOT NULL IDENTITY(1,1),
    auth_id      INT           NOT NULL,
    first_name   NVARCHAR(100) NOT NULL,
    last_name    NVARCHAR(100) NOT NULL,
    birth_date   DATE          NOT NULL,
    job_position NVARCHAR(100) NOT NULL,
    role         NVARCHAR(50)  NOT NULL,
    photo_url    NVARCHAR(500) NULL,

    CONSTRAINT PK_tDSVEMPempleadoE      PRIMARY KEY (employee_id),
    CONSTRAINT UQ_tDSVEMPempleadoE_auth UNIQUE      (auth_id),
    CONSTRAINT FK_tDSVEMPempleadoE_Auth
        FOREIGN KEY (auth_id) REFERENCES tDSVAUTHcredencialE (auth_id)
);
```

- `role` define qué puede hacer el empleado: `Admin`, `Evaluador`, `Generador`.
- `auth_id NOT NULL` — todo empleado debe tener credenciales.

### `tDSVAUTHrefreshTokenD` — Refresh Tokens

```sql
CREATE TABLE tDSVAUTHrefreshTokenD
(
    token_id   INT           NOT NULL IDENTITY(1,1),
    auth_id    INT           NOT NULL,
    token      NVARCHAR(500) NOT NULL,
    expires_at DATETIME2     NOT NULL,
    revoked_at DATETIME2     NULL,
    created_at DATETIME2     NOT NULL DEFAULT SYSDATETIME(),

    CONSTRAINT PK_tDSVAUTHrefreshTokenD PRIMARY KEY (token_id),
    CONSTRAINT FK_tDSVAUTHrefreshTokenD_Auth
        FOREIGN KEY (auth_id) REFERENCES tDSVAUTHcredencialE (auth_id)
);
```

- `revoked_at NULL` = token activo. Con fecha = token revocado.
- Un mismo `auth_id` puede tener varios tokens activos (sesiones en múltiples dispositivos).
- El backend rechaza tokens expirados (`expires_at < now`) aunque no estén revocados.

---

## 3. Hashing de contraseñas

### ¿Por qué no guardar la contraseña en texto plano?

Si la base de datos es comprometida, el atacante obtiene todas las contraseñas directamente.

### ¿Por qué no usar solo un hash (SHA256, MD5)?

Las **rainbow tables** son listas pre-calculadas de millones de hashes comunes. Si dos usuarios tienen la misma contraseña, su hash es idéntico — el atacante los rompe a ambos simultáneamente.

### Salt — solución al problema de las rainbow tables

El salt es un valor aleatorio único, generado por usuario, que se combina con la contraseña antes de hashearla.

```
sin salt:  hash("123456") → a1b2c3  (igual para todos)
con salt:  hash("123456" + "x7kQ") → f4a8b1  (único por usuario)
           hash("123456" + "m9pR") → 9c3d72  (distinto aunque la pass sea igual)
```

El salt **no es secreto** — se guarda junto al hash en la BD. Su único propósito es forzar hashes únicos por usuario.

### PBKDF2 — algoritmo elegido

PBKDF2 (Password-Based Key Derivation Function 2) aplica el hash miles de veces en cadena, haciendo que forzar contraseñas sea computacionalmente costoso.

```csharp
// Registro — generar y guardar
var salt = RandomNumberGenerator.GetBytes(16);  // 16 bytes aleatorios
var hash = Rfc2898DeriveBytes.Pbkdf2(
    password,
    salt,
    350_000,                  // iteraciones — cada una toma tiempo de CPU
    HashAlgorithmName.SHA512,
    64);                      // longitud del hash resultante en bytes

// Se guarda en BD como: "base64(salt):base64(hash)"
storedHash = $"{Convert.ToBase64String(salt)}:{Convert.ToBase64String(hash)}";
```

```csharp
// Login — verificar
var parts    = storedHash.Split(':', 2);
var salt     = Convert.FromBase64String(parts[0]);  // recuperamos el mismo salt
var hash     = Convert.FromBase64String(parts[1]);  // recuperamos el hash original
var testHash = Rfc2898DeriveBytes.Pbkdf2(inputPassword, salt, 350_000, HashAlgorithmName.SHA512, 64);

// Comparación en tiempo constante — evita timing attacks
return CryptographicOperations.FixedTimeEquals(hash, testHash);
```

### ¿Por qué `FixedTimeEquals` en lugar de `==`?

Una comparación `==` puede terminar antes si encuentra un byte diferente temprano (*short-circuit*). Un atacante puede medir el tiempo de respuesta para deducir cuántos bytes coinciden (*timing attack*). `FixedTimeEquals` siempre compara todos los bytes en el mismo tiempo.

---

## 4. JSON Web Tokens (JWT)

### Estructura de un JWT

Un JWT tiene tres partes separadas por puntos, cada una en Base64:

```
eyJhbGciOiJIUzI1NiJ9.eyJhdXRoX2lkIjoiMSIsImVudGl0eV90eXBlIjoiVXNlciJ9.abc123
     HEADER                              PAYLOAD                          SIGNATURE
```

- **Header**: algoritmo usado (`HS256`)
- **Payload**: los claims (datos del usuario, expiración)
- **Signature**: HMAC-SHA256 del header+payload firmado con la clave secreta

### Claims incluidos en el access token

```csharp
new Claim("auth_id",     pAuthId.ToString()),
new Claim("entity_id",   pEntityId.ToString()),   // user_id o employee_id
new Claim("entity_type", pEntityType),            // "User" o "Employee"
new Claim(ClaimTypes.Role, pRole)                 // "Postulante" | "Admin" | "Evaluador" | "Generador"
```

El claim `entity_type` permite a cualquier endpoint saber con qué tipo de persona está hablando sin consultar la BD.

### Access token vs Refresh token

| | Access Token | Refresh Token |
|---|---|---|
| Duración | 15 minutos | 7 días |
| Formato | JWT (firmado, legible) | 64 bytes aleatorios en Base64 |
| Se guarda en BD | ❌ No (stateless) | ✅ Sí (con `revoked_at`, `expires_at`) |
| Propósito | Autorizar cada request | Obtener un nuevo access token |

El access token de corta duración limita la ventana de riesgo si es interceptado. El refresh token de larga duración permite mantener sesión sin pedir contraseña constantemente, y puede revocarse desde el servidor.

### Rotación de refresh tokens

Cada vez que se usa un refresh token para obtener un nuevo access token, el token antiguo se revoca y se emite uno nuevo. Si un atacante roba el refresh token y lo usa, el usuario legítimo recibirá un error en su próximo intento, alertando de la brecha.

---

## 5. Arquitectura del código

### Capas involucradas

```
Examen.Api      → AuthController      (HTTP endpoints)
                → Seeders/AdminSeeder (bootstrap del primer admin al arrancar)
Examen.Services → IAuthService        (lógica: validar, hashear, resolver entidad, generar tokens)
                → ITokenService       (generación JWT y refresh token)
Examen.Data     → IAuthRepository     (CRUD en tDSVAUTHcredencialE + tDSVAUTHrefreshTokenD)
                → IUserRepository     (CRUD en tDSVUSRusuarioE)
                → IEmployeeRepository (CRUD en tDSVEMPempleadoE + HasAdminAsync)
Examen.Models   → LoginRequest, RegisterUserRequest, RegisterEmployeeRequest,
                   SeedAdminRequest, AdminSeedSettings, AuthResult, JwtSettings, ...
```

### Paquetes NuGet agregados

| Paquete | Proyecto | Versión | Para qué |
|---|---|---|---|
| `Microsoft.AspNetCore.Authentication.JwtBearer` | `Examen.Api` | 9.x | Middleware que valida el JWT en cada request |
| `System.IdentityModel.Tokens.Jwt` | `Examen.Services` | 8.x | Generar y firmar el JWT |

### `ResolveEntityAsync` — resolución del tipo de entidad

Este método privado en `AuthService` centraliza la lógica de "¿quién es este `auth_id`?":

```csharp
private async Task<(string? EntityType, int EntityId, string? FirstName, string? LastName, string? Role)>
    ResolveEntityAsync(int pAuthId, CancellationToken pCancellationToken)
{
    // 1. ¿Es empleado?
    var employee = await _employeeRepository.GetByAuthIdAsync(pAuthId, pCancellationToken);
    if (employee is not null)
        return ("Employee", employee.EmployeeId, employee.FirstName, employee.LastName, employee.Role);

    // 2. ¿Es postulante?
    var user = await _userRepository.GetByAuthIdAsync(pAuthId, pCancellationToken);
    if (user is not null)
        return ("User", user.UserId, user.FirstName, user.LastName, "Postulante");

    // 3. Credencial huérfana — no debería ocurrir en producción
    return (null, 0, null, null, null);
}
```

Este método se reutiliza en `LoginAsync` y `RefreshAsync`, evitando duplicar la lógica de resolución.

### `TokenService` — generación de tokens

```csharp
// Access token — JWT firmado con HMAC-SHA256
public string GenerateAccessToken(int pAuthId, int pEntityId, string pRole, string pEntityType)
{
    var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.SecretKey));
    var descriptor = new SecurityTokenDescriptor
    {
        Subject = new ClaimsIdentity([
            new Claim("auth_id",     pAuthId.ToString()),
            new Claim("entity_id",   pEntityId.ToString()),
            new Claim("entity_type", pEntityType),
            new Claim(ClaimTypes.Role, pRole)
        ]),
        Expires = GetAccessTokenExpiry(),
        SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
    };
    return new JwtSecurityTokenHandler().WriteToken(handler.CreateToken(descriptor));
}

// Refresh token — cadena aleatoria, no JWT
public string GenerateRefreshToken()
    => Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
```

---

## 6. Flujos completos

### Registro (`POST /api/auth/register`)

Solo para postulantes. Body: `{ email, password, firstName, lastName }`.

```
1. ¿El email ya existe en tDSVAUTHcredencialE?  →  si sí: error "email ya registrado"
2. Hashear contraseña (PBKDF2 + salt aleatorio)
3. INSERT en tDSVAUTHcredencialE  →  obtener auth_id
4. INSERT en tDSVUSRusuarioE (firstName, lastName, auth_id)  →  obtener user_id
5. Devolver { userId }
```

### Login (`POST /api/auth/login`)

Mismo endpoint para postulantes y empleados. Body: `{ email, password }`.

```
1. Buscar credenciales por email en tDSVAUTHcredencialE
2. ¿Existe y está activo?  →  si no: error genérico "credenciales inválidas"
3. Verificar contraseña (PBKDF2 + FixedTimeEquals)  →  si falla: mismo error genérico
4. ResolveEntityAsync(auth_id):
      a. ¿Existe en tDSVEMPempleadoE?  →  EntityType = "Employee", Role = role del empleado
      b. ¿Existe en tDSVUSRusuarioE?   →  EntityType = "User",     Role = "Postulante"
      c. Ninguno  →  error "credenciales inválidas"
5. Generar access token JWT (15 min) con claims: auth_id, entity_id, entity_type, role
6. Generar refresh token (64 bytes random, 7 días)
7. Guardar refresh token en tDSVAUTHrefreshTokenD
8. Actualizar last_login_at en tDSVAUTHcredencialE
9. Devolver AuthResult { accessToken, refreshToken, expiresAt, entityType, entityId, firstName, lastName, role }
```

> El error genérico "credenciales inválidas" no distingue "email no existe" de "contraseña incorrecta". Esto es intencional — evita que un atacante confirme qué emails están registrados (*user enumeration*).

### Refresh (`POST /api/auth/refresh`)

```
1. Buscar refresh token en tDSVAUTHrefreshTokenD
2. ¿Existe?           →  si no: error
3. ¿Está revocado?    →  si sí: error
4. ¿Está expirado?    →  si sí: error
5. ResolveEntityAsync(auth_id)  →  obtener tipo y datos del propietario
6. Revocar el token viejo (SET revoked_at = SYSDATETIME())
7. Generar nuevo access token + nuevo refresh token
8. Guardar nuevo refresh token en BD
9. Devolver AuthResult con tokens nuevos
```

### Logout (`POST /api/auth/logout`)

```
1. Buscar refresh token en BD
2. ¿Existe?  →  si no: error
3. Revocar token (SET revoked_at = SYSDATETIME())
4. Devolver 204 No Content
```

### Bootstrap del primer Admin (startup seeder)

El seeder corre automáticamente al arrancar `Examen.Api`, antes de que empiece a aceptar requests. No expone ningún endpoint HTTP.

```
1. Leer sección "AdminSeed" de IConfiguration (user secrets en dev, env vars en prod)
2. ¿AdminSeed:Email está vacío?  →  salir silenciosamente (seeder deshabilitado)
3. HasAdminAsync():  ¿existe algún empleado con role = 'Admin' en tDSVEMPempleadoE?
      →  si sí: salir silenciosamente (idempotente)
4. ¿El email ya existe en tDSVAUTHcredencialE?  →  salir con log de error
5. Hashear contraseña (misma lógica que el registro normal — PBKDF2 + salt)
6. INSERT en tDSVAUTHcredencialE  →  obtener auth_id
7. INSERT en tDSVEMPempleadoE con role = 'Admin' (hardcodeado, no viene de config)
8. Log: "Admin seed completado. EmployeeId: N"
```

El seeder es **idempotente**: en cada arranque posterior simplemente detecta que ya existe un admin y se salta sin tocar nada.

---

## 7. Configuración necesaria

### `appsettings.json` (estructura, sin secretos)

```json
{
  "Jwt": {
    "SecretKey": "",
    "Issuer": "Examen.Api",
    "Audience": "Examen.Web",
    "AccessTokenMinutes": 15,
    "RefreshTokenDays": 7
  },
  "AdminSeed": {
    "Email": "",
    "Password": "",
    "FirstName": "",
    "LastName": "",
    "BirthDate": "1900-01-01",
    "JobPosition": ""
  }
}
```

Todos los campos sensibles van vacíos en `appsettings.json`. Los valores reales se configuran vía user secrets (dev) o variables de entorno (prod).

### Configurar user-secrets (desarrollo)

```bash
# JWT
dotnet user-secrets set "Jwt:SecretKey" "mi-clave-secreta-de-minimo-32-caracteres" --project Examen.Api

# Primer admin (ejecutar una sola vez antes del primer arranque)
dotnet user-secrets set "AdminSeed:Email"       "admin@empresa.com"  --project Examen.Api
dotnet user-secrets set "AdminSeed:Password"    "Passw0rd!"          --project Examen.Api
dotnet user-secrets set "AdminSeed:FirstName"   "Admin"              --project Examen.Api
dotnet user-secrets set "AdminSeed:LastName"    "Sistema"            --project Examen.Api
dotnet user-secrets set "AdminSeed:BirthDate"   "1990-01-01"         --project Examen.Api
dotnet user-secrets set "AdminSeed:JobPosition" "Administrador"      --project Examen.Api
```

La clave JWT debe tener al menos 256 bits (32 caracteres) para HMAC-SHA256.
**Nunca** hardcodear claves ni contraseñas en el código ni en `appsettings.json`.

> Después del primer arranque exitoso (admin creado), los secrets de `AdminSeed` pueden dejarse o eliminarse — el seeder los ignora si el admin ya existe.

### ALTER TABLE requerido en producción

```sql
ALTER TABLE tDSVUSRusuarioE
ADD auth_id INT NULL,
CONSTRAINT UQ_tDSVUSRusuarioE_auth UNIQUE      (auth_id),
CONSTRAINT FK_tDSVUSRusuarioE_Auth FOREIGN KEY (auth_id)
    REFERENCES tDSVAUTHcredencialE (auth_id);
```

---

## 8. Preguntas de entrevista

1. ¿Por qué no se guarda la contraseña en texto plano en la base de datos? ¿Qué riesgo resuelve el hashing?

2. ¿Qué es una rainbow table y cómo el salt elimina su efectividad?

3. ¿Por qué el salt no necesita ser secreto si su propósito es aumentar la seguridad?

4. ¿Qué diferencia hay entre MD5/SHA256 y PBKDF2 para hashear contraseñas? ¿Por qué el número de iteraciones importa?

5. ¿Qué es un timing attack y por qué se usa `CryptographicOperations.FixedTimeEquals` en lugar del operador `==` para comparar hashes?

6. Explica la estructura de un JWT: ¿qué contiene cada parte (header, payload, signature)? ¿Es seguro guardar datos sensibles en el payload?

7. ¿Por qué el access token tiene duración corta (15 minutos) y el refresh token duración larga (7 días)? ¿Qué pasa si el access token es interceptado?

8. El access token no se guarda en la base de datos pero el refresh token sí. ¿Por qué esta diferencia? ¿Qué ventaja operacional da tener el refresh token en BD?

9. ¿Qué es la rotación de refresh tokens? ¿Qué ataque mitiga?

10. En el login, el error para "email no encontrado" y "contraseña incorrecta" es el mismo mensaje genérico. ¿Por qué esta decisión? ¿Qué ataque previene? ¿Cómo se llama ese ataque?

11. ¿Qué diferencia hay entre `is_active = 0` en la tabla de credenciales y eliminar el registro? ¿Cuándo usarías uno u otro?

12. La tabla `tDSVEMPempleadoE` tiene `UNIQUE (auth_id)` y la tabla `tDSVUSRusuarioE` también. ¿Qué garantiza eso a nivel de base de datos y por qué no basta con validarlo solo en la aplicación?

13. ¿Por qué el middleware `UseAuthentication()` debe ir antes que `UseAuthorization()` en el pipeline de ASP.NET Core?

14. ¿Qué significa que el access token sea "stateless"? ¿Qué consecuencia tiene eso si necesitas revocar un access token antes de que expire?

15. El `ClockSkew = TimeSpan.Zero` en la configuración JWT elimina la tolerancia de tiempo que ASP.NET Core aplica por defecto. ¿Por qué podría querer eliminarla y qué riesgo introduce en entornos distribuidos?

16. El método `ResolveEntityAsync` busca primero en empleados y luego en usuarios. ¿Qué pasaría si un `auth_id` no aparece en ninguna de las dos tablas? ¿Es posible ese estado en producción? ¿Cómo se debería manejar?

17. El registro público solo permite crear postulantes. ¿Cómo diseñarías el endpoint para que un admin cree un empleado? ¿Qué validación de autorización necesitaría ese endpoint?

18. `tDSVUSRusuarioE` tiene `auth_id NULL` para permitir postulantes pre-existentes sin cuenta. ¿Qué implicación tiene eso si en el futuro quieres que TODOS los postulantes tengan credenciales obligatoriamente?

19. Para crear el primer admin existe un "problema del huevo y la gallina": el endpoint de creación de empleados requiere rol Admin, pero para tener ese rol primero debe existir un admin. ¿Qué patrones conoces para resolver este bootstrap? ¿Cuáles son las ventajas del startup seeder frente a un endpoint público temporal?

20. El startup seeder usa `HasAdminAsync` para verificar si ya existe un admin antes de crear uno nuevo. ¿Qué race condition existe en este diseño? ¿Cómo se podría resolver a nivel de base de datos?
