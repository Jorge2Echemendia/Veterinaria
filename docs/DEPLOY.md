# Despliegue en producción

Guía para publicar VetCare en una VM **Oracle Cloud Always Free** con PostgreSQL en **Neon**, TLS automático con **Caddy** y un subdominio gratuito de **DuckDNS**.

## Arquitectura

```text
Internet
   │  HTTPS / WSS (443)
   ▼
┌─────────────┐
│   Caddy     │  certificado Let's Encrypt + reverse proxy
└──────┬──────┘
       │ HTTP (red interna de Docker)
       ▼
┌─────────────┐        HTTP + SignalR        ┌─────────────┐
│   client    │ ───────────────────────────▶ │     api     │
│ Blazor      │                              │ ASP.NET Core│
│ Server      │                              │             │
└─────────────┘                              └──────┬──────┘
       │                                            │
       │ volumen /app/keys                          │ SSL
       ▼                                            ▼
  Data Protection                              Neon PostgreSQL
```

Solo Caddy publica puertos. La API y el cliente quedan en la red interna de Docker: el navegador nunca llama directamente a la API.

## Requisitos

- Cuenta de Oracle Cloud (la verificación con tarjeta no genera cobros si te mantienes en Always Free).
- Proyecto de Neon con PostgreSQL.
- Subdominio gratuito en [DuckDNS](https://www.duckdns.org/).
- Repositorio con la rama `deploy/produccion`.
- Clave SSH para entrar a la VM.

---

## 1. Base de datos en Neon

1. Crea un proyecto en Neon y guarda la contraseña del usuario.
2. En **Connect** copia dos cadenas:
   - **Directa** (`ep-...` sin `-pooler`): solo para migraciones.
   - **Pooled** (`ep-...-pooler`): para la aplicación en ejecución.
3. Usa el formato **`Host=...;Port=...;Database=...;Username=...;Password=...`**. Npgsql no acepta el formato `postgresql://...` que muestra la pestaña de psql; cambia a la pestaña **.NET** o convierte la cadena.
4. Aplica las migraciones **desde tu máquina de desarrollo**, usando el endpoint directo:

```bash
dotnet ef database update \
  --project Veterinaria.Infrastructure \
  --startup-project Veterinaria.Api \
  --connection "Host=ep-xxxx.ap-southeast-1.aws.neon.tech;Port=5432;Database=neondb;Username=neondb_owner;Password=CAMBIAR;SSL Mode=Require;Trust Server Certificate=true"
```

> El proyecto usa `--connection` para no depender de los User Secrets locales.
> Repite este paso cada vez que agregues una migración.

La cadena pooled va en el `.env` del servidor. Conserva `SSL Mode=Require`.

---

## 2. Subdominio en DuckDNS

1. Entra a DuckDNS y crea un subdominio, por ejemplo `vetcare-jorge`.
2. Asigna la IP pública de la VM (la obtendrás en el paso 3).
3. Verifica la propagación:

```bash
nslookup vetcare-jorge.duckdns.org
```

Debe devolver la IP de la VM. Caddy necesita que el DNS ya apunte allí para emitir el certificado.

---

## 3. VM en Oracle Cloud

### Crear la instancia

En **Compute → Instances → Create instance**:

- **Image:** Ubuntu 24.04 (o la LTS disponible).
- **Shape:** Ampere A1 (`VM.Standard.A1.Flex`), 1 OCPU y 6 GB es suficiente; si hay capacidad, 2 OCPU y 12 GB aceleran las compilaciones. Always Free permite hasta 4 OCPU / 24 GB.
- **Boot volume:** 50 GB (el free tier incluye 200 GB).
- **Networking:** asigna una IPv4 pública.
- Descarga o selecciona la clave SSH.

Si la región no tiene capacidad ARM, prueba otra región o reintenta más tarde.

> Si la IP pública es efímera, resérvala en Oracle o actualiza DuckDNS cada vez que cambie; de lo contrario el certificado y el dominio dejarán de funcionar.

### Abrir los puertos

**En la VCN:** agrega reglas de entrada para `0.0.0.0/0` en TCP `80` y `443`.

**En la VM (iptables):**

```bash
sudo iptables -I INPUT -p tcp --dport 80 -j ACCEPT
sudo iptables -I INPUT -p tcp --dport 443 -j ACCEPT
sudo apt-get update
sudo DEBIAN_FRONTEND=noninteractive apt-get install -y iptables-persistent
sudo netfilter-persistent save
```

Comprueba que las reglas quedaron antes del `REJECT`:

```bash
sudo iptables -L INPUT --line-numbers
```

### Instalar Docker

```bash
sudo apt-get update && sudo apt-get upgrade -y
curl -fsSL https://get.docker.com | sudo sh
sudo usermod -aG docker $USER
newgrp docker
docker compose version
```

En una VM de 1 OCPU añade swap para que las compilaciones no se queden sin memoria:

```bash
sudo fallocate -l 2G /swapfile
sudo chmod 600 /swapfile
sudo mkswap /swapfile
sudo swapon /swapfile
echo '/swapfile none swap sw 0 0' | sudo tee -a /etc/fstab
```

---

## 4. Configurar el despliegue

```bash
git clone -b deploy/produccion https://github.com/Jorge2Echemendia/Veterinaria.git vetcare
cd vetcare
cp .env.example .env
nano .env
```

Completa:

| Variable | Valor |
|---|---|
| `DOMAIN` | Tu subdominio de DuckDNS. |
| `ACME_EMAIL` | Correo para Let's Encrypt. |
| `DB_CONNECTION` | Cadena **pooled** de Neon. |
| `JWT_KEY` | Clave nueva de producción, mínimo 32 caracteres. |
| `IMAGEKIT_PRIVATE_KEY` | Clave privada de ImageKit. |

Genera la clave JWT en la propia VM:

```bash
openssl rand -base64 64 | tr -d '\n'
```

No reutilices la clave de desarrollo.

---

## 5. Arrancar

```bash
docker compose up -d --build
docker compose ps
docker compose logs -f caddy
```

La primera compilación puede tardar varios minutos (restore de NuGet y dos imágenes). La primera vez Caddy tarda unos segundos en emitir el certificado; si el DNS aún no ha propagado, reintenta solo. Cuando termine, la aplicación queda disponible en:

```text
https://TU-SUBDOMINIO.duckdns.org
```

Comprueba la salud de los servicios:

```bash
curl -fsS https://TU-SUBDOMINIO.duckdns.org/health
docker compose exec api curl -fsS http://localhost:8080/ready
```

Resultados esperados:

- `/health` → `{"status":"ok"}`
- `/ready` → `{"status":"ready","database":"up"}`

---

## 6. Verificación funcional

1. Registro de un cliente nuevo.
2. Inicio de sesión y panel según rol.
3. Alta y edición de una mascota.
4. Solicitud de cita y notificación en tiempo real (SignalR).
5. Subida de un archivo al historial (ImageKit).
6. Exportación del historial a PDF.
7. Cierre de sesión y nuevo inicio de sesión tras reiniciar el contenedor del cliente (las claves de Data Protection persisten en el volumen).

---

## 7. Monitor de disponibilidad

En UptimeRobot (plan gratuito) crea un monitor HTTP(s):

- URL: `https://TU-SUBDOMINIO.duckdns.org/health`
- Intervalo: 5 minutos
- Palabra clave esperada: `ok`

Así detectas caídas y mantienes la aplicación activa.

---

## 8. Actualizaciones

```bash
cd vetcare
git pull
docker compose up -d --build
```

Si hay migraciones nuevas, aplícalas antes o después del despliegue contra el endpoint **directo** de Neon.

---

## Solución de problemas

| Síntoma | Causa probable | Solución |
|---|---|---|
| Caddy no obtiene el certificado | DNS sin propagar o puertos 80/443 cerrados | `docker compose logs caddy`; revisa DuckDNS y las reglas de la VCN/iptables. |
| Error 502 | El cliente no está sano | `docker compose ps` y `docker compose logs client`. |
| La sesión se pierde al reiniciar | Volumen de Data Protection mal montado | Verifica `dp_keys:/app/keys` y los permisos del volumen. |
| PDF falla | Faltan fuentes en Linux | Reconstruye la imagen de la API; el Dockerfile instala `libfontconfig1` y `fonts-liberation`. |
| `/ready` devuelve 503 | Neon inaccesible o cadena incorrecta | Revisa la cadena pooled, el estado del proyecto en Neon y `docker compose logs api`. |
| Error de conexión a PostgreSQL al migrar | Se usó el endpoint pooled | Usa el endpoint **directo** para `dotnet ef database update`. |

---

## Notas de seguridad

- `.env` no se versiona; los secretos viven solo en el servidor.
- La API y el cliente no publican puertos al exterior.
- El firewall de Oracle y `iptables` deben limitar la entrada a `22`, `80` y `443`.
- Rota la clave JWT y la clave privada de ImageKit si alguna se expone.
- Mantén el sistema y las imágenes actualizados con `sudo apt-get upgrade` y `docker compose pull`.
