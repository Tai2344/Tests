# EmailKit: correo + confirmación de cuenta + recuperar contraseña

Extraído de `Seguros_PDF`. Es código copiado tal cual, solo con el namespace
cambiado a `TuProyecto`. No hay cambios de comportamiento.

## Supuestos (si no se cumplen, el kit no aplica)

- .NET Framework 4.8, ASP.NET MVC 5.
- ASP.NET Identity 2.x sobre OWIN (`UserManager`, `ApplicationUserManager`,
  `ApplicationUser`, `Startup.Auth.cs`).
- Un `AccountController` y un layout con `@RenderSection("Scripts", false)`.
- Bundle `~/bundles/jqueryval` (las vistas lo usan).

Si el otro proyecto es .NET Core / ASP.NET Core Identity, esto NO sirve:
`IIdentityMessageService` no existe ahí (usa `IEmailSender`).

## Paquetes NuGet

`Microsoft.AspNet.Identity.Core`, `Microsoft.AspNet.Identity.Owin`,
`Microsoft.Owin.Security.Cookies` (ya vienen con una plantilla MVC + Identity).

## Pasos

1. Copiar `App_Start/EmailService.cs`, `Controllers/AccountController.Correo.cs`,
   `Models/Account/*` y `Views/Account/*`. Agregar los archivos al .csproj
   (Mostrar todos los archivos > Incluir en el proyecto).
2. Buscar y reemplazar `TuProyecto` por el namespace raíz del proyecto
   (Ctrl+Shift+H, todo el proyecto).
3. Hacer `partial` el `AccountController` existente.
   Si `ApplicationUserManager` está en otro namespace, ajustar el `using`.
4. Aplicar `Snippets/1_IdentityConfig` en `ApplicationUserManager.Create`.
5. Aplicar `Snippets/2_Registro_y_Login` (enviar correo al registrar, bloquear
   login sin correo confirmado, link "¿Olvidó su contraseña?").
6. Copiar `Config/Secrets.config.example` como `Secrets.config`, rellenar
   credenciales reales, y aplicar `Config/Web.config.snippet.xml`.
   Agregar `Secrets.config` al `.gitignore`.
7. (Opcional) `Snippets/3_Global.asax_filtro_logs` si usan SerilogWeb.Classic.

## Claves Smtp:* (Secrets.config)

| Clave | Notas |
|---|---|
| Smtp:Host | `localhost` en el original; sin servidor SMTP no sale nada |
| Smtp:Port | 25 / 587 |
| Smtp:Ssl | `true` con 587 (STARTTLS). No sirve para 465 SSL implícito |
| Smtp:User / Smtp:Password | Vacío = sin autenticación |
| Smtp:From | Remitente |

## Probar

Sin servidor SMTP real, la forma más cómoda en desarrollo es un buzón falso
local (por ejemplo Papercut SMTP o smtp4dev) escuchando en `localhost:25`.
Flujo mínimo: registrar > llegar correo > confirmar > login > olvidé contraseña
> llegar correo > restablecer > login con la nueva.

## Limitaciones conocidas (heredadas del original, no corregidas)

- `SmtpClient` funciona en .NET Framework 4.8, pero Microsoft lo marca como no
  recomendado para desarrollo nuevo (recomienda MailKit). Para un proyecto
  nuevo conviene cambiar solo el interior de `EmailService.SendAsync`; el resto
  del kit no se toca.
- Si el SMTP falla dentro de `Registro`, el usuario ya quedó creado y sin correo
  de confirmación. No hay reenvío de confirmación.
- `OlvideContrasena` responde igual exista o no la cuenta, pero solo envía correo
  cuando existe, así que el tiempo de respuesta puede delatarla.
- Esto NO fue compilado: no tengo el entorno .NET Framework/MVC aquí. El código
  es el original con renombres, pero compílalo antes de confiar en él.
