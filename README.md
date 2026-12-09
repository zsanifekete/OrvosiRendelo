# Orvosi rendelő

Beteg- és vizsgálatnyilvántartó alkalmazás: a betegek, vizsgálatok és a várólista kezelése egy reszponzív webes felületen.

## Funkciók

- Betegek felvétele, adatainak módosítása, keresése és törlése.
- Vizsgálatok felvétele és módosítása, beteghez rendelése, státuszának követése és törlése.
- TAJ-formátum és beteglétezés ellenőrzése vizsgálat rögzítésekor.
- Várólista megtekintése, súlyosság szerinti szűrése és becsült várakozási idő megjelenítése.
- Összesített és vizsgálattípusonkénti várakozási statisztikák.
- API-hibák és adatbetöltési állapotok jelzése a kliensfelületen.
- Fejlesztői és éles környezethez külön API-, CORS- és klienskonfiguráció.

## Képernyőképek

### Áttekintés

![Az alkalmazás áttekintő oldala](docs/images/dashboard.png)

### Betegnyilvántartás

![A betegek listája anonimizált mintaadatokkal](docs/images/patients.png)

## Technológiai stack

- **.NET 10** és C#.
- **Blazor WebAssembly** kliensalkalmazás.
- **ASP.NET Core Web API**.
- **Entity Framework Core** és **Npgsql** PostgreSQL-provider.
- **PostgreSQL** adatbázis.
- Közös DTO-k és enumok az `OrvosiRendelo.Shared` projektben.
- **xUnit**, **NSubstitute** és EF Core InMemory az automatizált tesztekhez.
- Swagger/OpenAPI dokumentáció az API fejlesztői környezetében.

## Előfeltételek

- .NET 10 SDK.
- Futó PostgreSQL-szerver, amelyhez az API csatlakozhat.
- Az adatbázis-migrációk kezeléséhez az EF Core CLI (`dotnet-ef`).

Ha a `dotnet ef` parancs nem érhető el, telepítsd az EF CLI-t:

```powershell
dotnet tool install --global dotnet-ef --version 10.0.15
```

## Helyi fejlesztői indítás

A parancsokat a repository gyökérkönyvtárából futtasd.

### 1. Csomagok visszaállítása

```powershell
dotnet restore .\OrvosiRendelo.slnx
```

### 2. Adatbázis-kapcsolat beállítása

Az API a `ConnectionStrings:DefaultConnection` konfigurációs értéket használja. Helyi fejlesztéshez add meg User Secretsben:

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=OrvosiRendelo;Username=postgres;Password=<sajat-jelszo>" --project .\OrvosiRendelo.API\OrvosiRendelo.API.csproj
```

A `<sajat-jelszo>` helyére a PostgreSQL-felhasználó jelszavát írd. A User Secrets a fejlesztői gépen tárolja az értéket; adatbázis-jelszót ne tegyél verziókezelt `appsettings` fájlba vagy a kliens `wwwroot` könyvtárába.

Alternatívaként a `ConnectionStrings__DefaultConnection` környezeti változóval is megadható a kapcsolati karakterlánc. Éles környezetben használj környezeti változót vagy más biztonságos titokkezelő szolgáltatást.

### 3. Adatbázis-migrációk alkalmazása

Az API nem futtatja automatikusan a migrációkat induláskor. A séma létrehozásához és frissítéséhez fejlesztői környezetben futtasd:

```powershell
$env:ASPNETCORE_ENVIRONMENT = "Development"
dotnet ef database update --project .\OrvosiRendelo.API\OrvosiRendelo.API.csproj --startup-project .\OrvosiRendelo.API\OrvosiRendelo.API.csproj
```

Új adatbázis-migráció létrehozása:

```powershell
$env:ASPNETCORE_ENVIRONMENT = "Development"
$migrationName = "AddYourChange"
dotnet ef migrations add $migrationName --project .\OrvosiRendelo.API\OrvosiRendelo.API.csproj --startup-project .\OrvosiRendelo.API\OrvosiRendelo.API.csproj
```

A `$migrationName` értékét cseréld a változtatást leíró névre. Éles adatbázis frissítése előtt ellenőrizd a migrációt, és készíts adatbázis-mentést.

### 4. API és kliens indítása

Indítsd el az API-t egy PowerShell-ablakban:

```powershell
dotnet run --project .\OrvosiRendelo.API\OrvosiRendelo.API.csproj --launch-profile http
```

Ezután egy másik ablakban indítsd el a klienst:

```powershell
dotnet run --project .\OrvosiRendelo.Client\OrvosiRendelo.Client.csproj --launch-profile http
```

- Kliens: <http://localhost:5017>
- API: <http://localhost:5189>
- Swagger UI: <http://localhost:5189/swagger>

A fejlesztői kliens az API-t a `OrvosiRendelo.Client/wwwroot/appsettings.Development.json` fájlban megadott `ApiBaseUrl` címen éri el. Az API fejlesztői CORS-beállítása engedélyezi a helyi kliens HTTP- és HTTPS-originjét.

## Konfiguráció

| Beállítás | Alkalmazás | Leírás |
|---|---|---|
| `ConnectionStrings:DefaultConnection` | API | PostgreSQL kapcsolati karakterlánc; User Secretsben vagy biztonságos környezeti konfigurációban tárold. |
| `Cors:AllowedOrigins` | API | Az API-t elérni jogosult frontend-origin(ek) pontos listája. |
| `ApiBaseUrl` | Kliens | Az API abszolút HTTP(S)-címe, a végén `/` karakterrel. |

Az API környezetenkénti konfigurációi:

- `OrvosiRendelo.API/appsettings.Development.json`
- `OrvosiRendelo.API/appsettings.Production.json`

A kliens környezetenkénti konfigurációi:

- `OrvosiRendelo.Client/wwwroot/appsettings.Development.json`
- `OrvosiRendelo.Client/wwwroot/appsettings.Production.json`

Az API induláskor hibát jelez, ha nincs adatbázis-kapcsolati karakterlánc vagy legalább egy engedélyezett CORS-origin. Éles telepítés előtt:

1. Állítsd be a kliens `ApiBaseUrl` értékét az éles API címére.
2. Állítsd be az API `Cors:AllowedOrigins` listáját az éles frontend pontos originjére.
3. Add át az API-nak a `ConnectionStrings__DefaultConnection` értéket titokkezelőn vagy biztonságos környezeti változón keresztül.

Például a kliens `wwwroot/appsettings.Production.json` fájljában az API-cím így nézhet ki:

```json
{
  "ApiBaseUrl": "https://api.example.com/"
}
```

Az API production konfigurációjában az engedélyezett frontend-origin például:

```json
{
  "Cors": {
    "AllowedOrigins": [
      "https://app.example.com"
    ]
  }
}
```

Ezekben a példákban a domaineket cseréld a telepítés tényleges címeire. A PostgreSQL-kapcsolat környezeti változóneve `ConnectionStrings__DefaultConnection`; CORS-lista környezeti változóként például `Cors__AllowedOrigins__0` néven adható meg.

A kliens `wwwroot` könyvtárában lévő konfiguráció nyilvánosan letölthető, ezért abban kizárólag nem titkos, böngészőből használható értékek szerepelhetnek, például az API címe. Adatbázis-hitelesítési adatot ne tegyél a kliens konfigurációjába.

## Build és tesztek

Release build:

```powershell
dotnet build .\OrvosiRendelo.slnx --configuration Release
```

Automatizált tesztek:

```powershell
dotnet test .\OrvosiRendelo.Tests\OrvosiRendelo.Tests.csproj --configuration Release
```

## Projektstruktúra

```text
OrvosiRendelo.API/       ASP.NET Core API, adatbázis-hozzáférés, migrációk
OrvosiRendelo.Client/    Blazor WebAssembly kliens és felhasználói felület
OrvosiRendelo.Shared/    API-kérésekhez és válaszokhoz használt közös típusok
OrvosiRendelo.Tests/     Egység- és API-kontroller tesztek
OrvosiRendelo.slnx       A .NET solution
```
