# Publicar FinanzApp en Azure desde GitHub

**Antes de empezar:**

- El código tiene que estar en un repositorio **público** de GitHub, en la rama `main`.
- Necesitas una cuenta de Azure. Con **Azure for Students** tienes crédito gratis.

## 1. Crear la base de datos

1. En portal.azure.com busca **Azure Database for PostgreSQL flexible server** y haz clic en **Crear**.
2. Llena el formulario:
   - **Grupo de recursos:** uno nuevo llamado `finanzapp-rg`.
   - **Nombre del servidor:** por ejemplo `finanzapp-db-tuequipo`.
   - **Región:** la misma que vas a usar para la app, por ejemplo East US 2.
   - **Versión:** 16.
   - **Proceso y almacenamiento:** *Burstable B1ms*, que es la más barata.
   - **Autenticación:** solo PostgreSQL. Inventa un usuario y una contraseña y **guárdalos**.
3. En la pestaña **Redes**:
   - Elige **Acceso público**.
   - Marca ✅ **"Permitir el acceso público desde cualquier servicio de Azure"**.
4. Haz clic en **Revisar y crear**. Tarda unos 5 a 10 minutos.
5. Cuando termine, entra al servidor, ve a **Bases de datos → Agregar** y crea una llamada `finanzapp`.

## 2. Crear la App Service

1. Busca **App Services**, haz clic en **Crear** y elige **Aplicación web**.
2. Llena el formulario:
   - **Grupo de recursos:** `finanzapp-rg`.
   - **Nombre:** por ejemplo `finanzapp-tuequipo`. Tu dirección pública será `https://finanzapp-tuequipo.azurewebsites.net`.
   - **Publicar:** Código.
   - **Pila del entorno de ejecución:** **.NET 11**. Si no aparece, mira la sección de problemas comunes.
   - **Sistema operativo:** Linux.
   - **Región:** la misma de la base de datos.
   - **Plan:** *Basic B1*. *Free F1* también funciona, pero tarda en "despertar" y eso arriesga la demo.
3. Haz clic en **Revisar y crear**.

## 3. Configurar los secretos

En la App Service, ve a **Configuración → Variables de entorno → Configuración de la aplicación** y agrega:

| Nombre | Valor |
| --- | --- |
| `ConnectionStrings__DefaultConnection` | `Host=finanzapp-db-tuequipo.postgres.database.azure.com;Database=finanzapp;Username=TU_USUARIO;Password=TU_PASSWORD;Ssl Mode=Require` |
| `Admin__Email` | `admin@finanzapp.com` |
| `Admin__Password` | una clave con al menos 8 caracteres y un número |

Haz clic en **Aplicar** y luego en **Confirmar**.

> Los dos guiones bajos (`__`) equivalen a los dos puntos (`:`) de los User Secrets. Estos valores **nunca** van en el repositorio.

## 4. Conectar GitHub (despliegue continuo)

1. En la App Service, ve a **Centro de implementación**.
2. En **Origen** elige **GitHub** y autoriza tu cuenta.
3. Elige la organización, el repositorio y la rama `main`.
4. En **Tipo de autenticación** deja la opción por defecto (identidad asignada por el usuario).
5. Haz clic en **Guardar**. Azure hace commit de un archivo `.github/workflows/main_<app>.yml` en tu repositorio y arranca el primer despliegue.
6. En tu computador ejecuta `git pull` para traer ese archivo.

Desde ahora, **cada vez que se integre algo a `main` se publica solo**. Puedes verlo en la pestaña **Actions** de GitHub.

## 5. Verificar

1. Espera a que el workflow salga ✅ en GitHub → Actions.
2. Abre `https://<tu-app>.azurewebsites.net`. Al arrancar, la app aplica las migraciones y crea los roles, el administrador y las categorías.
3. Entra con el correo y la clave del admin que pusiste en el paso 3.
4. Si algo falla, en la App Service ve a **Supervisión → Secuencia de registro** para ver el error.

## Problemas comunes

| Síntoma | Solución |
| --- | --- |
| El workflow falla con un error de **`global.json`** o de versión del SDK | En `global.json` cambia `"rollForward": "latestPatch"` por `"latestFeature"`. El robot puede instalar un SDK 11 más nuevo que 11.0.100. |
| **.NET 11 no aparece** en la pila del entorno de ejecución | Escoge la versión más alta que aparezca. Luego, en el workflow, cambia el paso de publicación a `dotnet publish -c Release -r linux-x64 --self-contained true -o ...`. Así la app lleva su propio .NET. |
| Error 500 o **"No se encontró la cadena de conexión"** | Revisa el nombre exacto `ConnectionStrings__DefaultConnection` y que hayas dado clic en Aplicar. |
| **Timeout** al conectar a la base de datos | En el servidor PostgreSQL, ve a **Redes** y revisa que esté marcada la casilla "Permitir acceso desde servicios de Azure". |
| El despliegue falla por **permisos o autenticación** | En Centro de implementación cambia la autenticación a **Basic**. Si lo pide, activa antes **Configuración → Configuración general → Credenciales de publicación básicas de SCM**. |

## Al terminar

Pon la URL pública en el `README.md` y en la sección 15 de `docs/definicion.md`, en los lugares marcados `⚠️ COMPLETAR`.
