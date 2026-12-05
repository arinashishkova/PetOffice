# 🐾 PetOffice

> A little office. A lot of paws.

PetOffice on C#-i ja WPF-iga loodud rakendus, kus erinevad kontoriloomad töötavad, kasutavad oma erivõimeid ja reageerivad teiste sama tüüpi loomade tegevustele.

Projektis kasutatakse pärilust, liideseid, polümorfismi, geneerilisi repositooriume, sündmusi, LINQ-i, MVVM-i, asünkroonset programmeerimist, Dependency Injection'it ning SOLID ja DDD põhimõtteid.

![C#](https://img.shields.io/badge/C%23-68217A?style=flat-square)
![.NET](https://img.shields.io/badge/.NET-10-512BD4?style=flat-square)
![WPF](https://img.shields.io/badge/UI-WPF-7289AB?style=flat-square)
![EF Core](https://img.shields.io/badge/EF_Core-10.0.5-7864A6?style=flat-square)

## 🐱 Kontoriloomad

| Loom | Roll | Erivõimed |
| --- | --- | --- |
| 🐱 Cat | Cat Manager | Communication |
| 🐶 Dog | Dog Intern | Communication, Coffee |
| 🐹 Hamster | Hamster IT | Technical support |
| 🦜 Parrot | Parrot Receptionist | Communication |
| 🐰 Rabbit | Rabbit Accountant | Communication |
| 🦝 Raccoon | Raccoon Barista | Coffee |
| 🦉 Owl | Owl SysAdmin | Technical support |

## 🧩 Põhifunktsioonid

Rakenduses saab:

- lisada, valida ja eemaldada kontoriloomi;
- kasutada `Work`, `CrazyAction` ja erivõimeid;
- jälgida energiat, tehtud ülesandeid ja reaktsioone;
- määrata loomadele kontorirühmi: **Pawformance Hub**, **Creative Corner** ja **Tech Den**;
- otsida, sortida ja filtreerida loomi;
- vaadata tegevuste ja reaktsioonide logi;
- võrrelda järjestikuseid ja paralleelseid CPU-arvutusi;
- salvestada ja taastada kogu maailma olekut JSON-i, XML-i või LocalDB abil.

Iga loomatüübi objekte hoitakse eraldi geneerilises `Repository<T>` repositooriumis. Repositooriumide sündmused võimaldavad sama tüüpi loomadel üksteise tegevustele reageerida.

## 🚀 Käivitamine

**Eeldused:** Windows, Visual Studio koos WPF-i arendustööriistadega, .NET 10 SDK ning andmebaasi kasutamiseks SQL Server Express LocalDB.

```powershell
git clone https://github.com/arinashishkova/PetOffice.git
cd PetOffice
git switch petoffice-efcore
dotnet restore
dotnet tool restore
dotnet build
```

Ava `PetOffice.slnx` Visual Studios ning vali käivitatavaks projektiks `PetOffice.WpfApp`.

EF Core'i andmebaasi kasutamiseks tuleb esmalt rakendada allpool kirjeldatud migratsioonid.

Rakenduse käivitamine EF Core'iga (vaikimisi):

```powershell
dotnet run --project PetOffice.WpfApp
```

Rakenduse käivitamine ADO.NET-iga:

```powershell
dotnet run --project PetOffice.WpfApp -- --ado
```

JSON-i ja XML-i kasutamiseks ei ole eraldi andmebaasi vaja.

## 🏗️ Arhitektuur

Projekt koosneb kahest põhiprojektist:

| Projekt | Vastutus |
| --- | --- |
| `PetOffice.Core` | Domeenimudel, liidesed, repositooriumid, DTO-d ja analüüs |
| `PetOffice.WpfApp` | Kasutajaliides, MVVM, salvestusteenused, EF Core ja DI |

### Olulisemad komponendid

| Komponent | Vastutus |
| --- | --- |
| `OfficePet` | Looma olek ja domeenireeglid |
| `PetTypes` | Toetatud loomatüüpide ja repositooriumide register |
| `OfficeWorld` | Maailma ja repositooriumide haldamine |
| `Repository<T>` | Loomade hoidmine ja sündmuste haldamine |
| `EnergyLevel` | Energia väärtusobjekt |
| `WorldDtoMapper` | Maailma oleku teisendamine ja taastamine |
| `IWorldStorage` | Ühine salvestusleping |
| `PetOfficeDbContext` | EF Core'i andmebaasimudel |
| `MainViewModel` | Kasutajaliidese olek ja käsud |

Domeenimudel ei sõltu WPF-ist ega EF Core'ist.

## 💾 Maailma salvestamine ja taastamine

Vahelehel **Storage** saab salvestada ja taastada maailma olekut kolme salvestusvaliku kaudu: JSON, XML ja LocalDB.

| Teostus | Tehnoloogia | Asukoht |
| --- | --- | --- |
| `JsonWorldStorage` | JSON | `.json` fail |
| `XmlWorldStorage` | XML | `.xml` fail |
| `EfCoreWorldStorage` | EF Core | `PetOfficeEfDb` |
| `LocalDbWorldStorage` | ADO.NET | `PetOfficeDb` |

Kõik teostused kasutavad ühist `IWorldStorage` liidest ning `WorldDto` ja `PetDto` andmemudeleid.

### Salvestatavad andmed

- unikaalne GUID-identifikaator (`Id`);
- konkreetne loomatüüp (`Type`) ja nimi (`Name`);
- kontorirühm (`GroupName`);
- energia (`Energy`);
- tehtud ülesannete arv (`TasksCompleted`);
- reaktsioonide arv (`ReactionsCount`);
- repositooriumi tunnus (`RepositoryName`) DTO-s.

WPF-aknaid, käske ega sündmuste tellimusi ei salvestata.

Laadimisel kontrollitakse andmeid, taastatakse õiged loomatüübid ning jaotatakse need `OfficeWorld` abil vastavatesse repositooriumidesse. Samuti taastatakse sündmuste tellimused ja reaktsioonide seosed.

Kui andmete lugemine või valideerimine ebaõnnestub, kuvatakse veateade ning olemasolevat maailma ei asendata.

### Entity Framework Core ja TPH

EF Core kasutab **Table-per-Hierarchy (TPH)** päriluse kaardistust.

Kõik seitse `OfficePet` alamklassi salvestatakse ühte `Pets` tabelisse. Diskriminaatori veerg `Type` määrab looma konkreetse tüübi, näiteks `CatManager` või `OwlSysAdmin`.

TPH sobib PetOffice'i mudelile, sest kõigil loomatüüpidel on samad salvestatavad olekuväljad.

```mermaid
erDiagram
    PetGroups ||--o{ Pets : contains

    PetGroups {
        string Name PK
    }

    Pets {
        guid Id PK
        string Type
        string Name
        string GroupName FK
        int Energy
        int TasksCompleted
        int ReactionsCount
    }
```

EF Core'i andmebaasis viitab `Pets.GroupName` tabeli `PetGroups` primaarvõtmele `Name`.

ADO.NET-i andmebaasis kasutatakse rühmade sidumiseks arvulist `GroupId` välisvõtit.

Mõlemas teostuses salvestatakse kogu maailm ühe transaktsioonina. Vea korral tühistatakse kinnitamata muudatused.

## ⚙️ LocalDB seadistamine

Mõlemad andmebaasiteostused kasutavad SQL Server LocalDB eksemplari `(localdb)\MSSQLLocalDB` ja Windowsi autentimist.

LocalDB olemasolu kontrollimiseks:

```powershell
sqllocaldb info
sqllocaldb info MSSQLLocalDB
```

Vajaduse korral saab eksemplari käivitada:

```powershell
sqllocaldb start MSSQLLocalDB
```

Ühendusstringid asuvad failides:

- `PetOffice.WpfApp/Data/DatabaseSettings.cs` — EF Core;
- `PetOffice.WpfApp/Services/Storage/LocalDbWorldStorage.cs` — ADO.NET.

### EF Core'i migratsioonid

Käivita järgmised käsud lahenduse juurkaustas:

```powershell
dotnet tool restore
dotnet ef database update --project PetOffice.WpfApp --startup-project PetOffice.WpfApp
```

Olemasolevate migratsioonide vaatamiseks:

```powershell
dotnet ef migrations list --project PetOffice.WpfApp --startup-project PetOffice.WpfApp
```

Migratsioonifailid asuvad kaustas `PetOffice.WpfApp/Data/Migrations/`.

EF Core'i andmebaasi skeemi hallatakse migratsioonidega. ADO.NET-i teostus loob oma andmebaasi ja tabelid vajaduse korral automaatselt.

**Märkus:** EF Core ja ADO.NET kasutavad eraldi andmebaase. Andmeid saab nende vahel üle kanda JSON- või XML-faili abil. LocalDB sisu ei kandu GitHubi kaudu automaatselt teise arvutisse.

### Dependency Injection

`App.xaml.cs` registreerib salvestusteenused ühise `IWorldStorage` liidese all võtmetega `json`, `xml` ja `localdb`.

Rakenduse käivitamisel valitakse LocalDB jaoks EF Core'i või ADO.NET-i teostus. `MainViewModel` saab vajalikud sõltuvused konstruktori kaudu.

EF Core kasutab `IDbContextFactory` liidest, et luua iga salvestus- või laadimistoimingu jaoks eraldi kontekst.

## 🌿 SOLID ja DDD

Projekti arhitektuuri refaktoreerimisel vähendati korduvat koodi ning eraldati komponentide vastutused.

### SOLID

Enne refaktoreerimist haldas `MainViewModel` seitset eraldi repositooriumi ning kasutas loomade lisamiseks, eemaldamiseks ja tegevuste käivitamiseks tüübipõhiseid `switch` plokke.

Näide enne refaktoreerimist:

```csharp
case "CatManager":
    var cat = new CatManager(NewPetName);
    catRepository.Add(cat);
    pet = cat;
    break;
```

Pärast refaktoreerimist:

```csharp
OfficePet pet = officeWorld.Add(
    SelectedRepository,
    NewPetName);
```

- **SRP:** `OfficeWorld` haldab maailma, ViewModel kasutajaliidest ning salvestusteenused andmete salvestamist.
- **OCP:** `PetTypes` võimaldab lisada toetatud loomatüüpe ilma maailma haldusloogikat ümber kirjutamata.
- **DIP:** kasutatakse ühiseid `IWorldStorage` ja `IPetRepository` liideseid.
- **DRY:** korduvad salvestus- ja laadimismeetodid on ühendatud universaalseteks meetoditeks.

### Domain-Driven Design

| Mõiste | Rakendamine |
| --- | --- |
| Entity | `OfficePet`, millel on unikaalne GUID |
| Value Object | Muutumatu `EnergyLevel`, väärtusega 0–100 |
| Aggregate Root | `OfficePet` |
| Aggregate Boundary | Ühe looma identiteet ja olek |
| Domain Rule | Energia peab jääma vahemikku 0–100 |

Domeenimeetod `SpendEnergy()` kontrollib, kas loomal on tegevuse jaoks piisavalt energiat.

`EnergyLevel` kaitseb energia lubatud väärtuste vahemikku. Domeenireegleid ei dubleerita ViewModel'is.

`MainViewModel` ei sisalda SQL-päringuid ega EF Core'i konfiguratsiooni.

## 🧮 CPU Analysis

Vahelehel **CPU Analysis** saab valida vähemalt kolm looma ja võrrelda kahte arvutusrežiimi:

- **Sequential:** arvutused tehakse ükshaaval.
- **Parallel:** arvutused käivitatakse `Task.Run()` abil ning nende lõppemist oodatakse `Task.WhenAll()` abil.

Mõlemas režiimis kasutatakse samu loomade oleku hetktõmmiseid (snapshot). Aega mõõdetakse `Stopwatch` abil.

Raportis kuvatakse looma nimi, staatus, tulemus, arvutuse kestus, mõlema režiimi koguaeg ja tulemuste võrdlus.

Kasutaja saab valida koormuse `Small`, `Medium` või `Large`. Arvutusi saab katkestada `Cancel` nupuga, kasutades `CancellationToken`-it. Katkestamisel säilitatakse lõpetatud arvutuste tulemused, pooleli jäänud arvutused märgitakse katkestatuks ning käivitamata arvutused tähistatakse tekstiga `Not started.`. Kui järjestikune analüüs katkestatakse, ei käivitata paralleelset analüüsi.

## ✅ Kontrollimine ja demonstreerimine

Arenduse käigus kontrolliti projekti kompileerimist, migratsioonide rakendamist ning salvestusteenuste töötamist.

Soovituslik demonstratsioon:

1. Lisa erinevaid loomi, sealhulgas kaks sama tüüpi looma.
2. Muuda nende energiat, olekut ja kontorirühmi.
3. Salvesta maailm JSON-i, XML-i või LocalDB abil.
4. Taaskäivita rakendus ja laadi salvestatud maailm.
5. Kontrolli ID-sid, tüüpe, olekuvälju ja rühmakuuluvust.
6. Käivita `CrazyAction` ning kontrolli taastatud reaktsioone.
7. Proovi vigase faili laadimist.
8. Kontrolli EF Core'i ja ADO.NET-i käivitusvalikuid.
9. Võrdle CPU Analysis arvutusrežiime.

Andmebaasimudeli vastavust viimasele migratsioonile saab kontrollida:

```powershell
dotnet ef migrations has-pending-model-changes --project PetOffice.WpfApp --startup-project PetOffice.WpfApp
```

## 🤝 Git-koostöö

Kaasüliõpilane: **Anna Levchenko**

Anna lisas `ParrotReceptionist` alamklassi eraldi Git-harus.

- [Issue #1](https://github.com/arinashishkova/PetOffice/issues/1)
- [Pull Request #2](https://github.com/arinashishkova/PetOffice/pull/2)

Arhitektuuri ja kasutajaliidese refaktoreerimine:

- [Issue #7](https://github.com/arinashishkova/PetOffice/issues/7)

## 🤖 AI kasutamine

Projekti tegemisel kasutati **ChatGPT-d** C#, WPF-i, MVVM-i, asünkroonse programmeerimise, andmete salvestamise ja GitHubi töövoo selgitamiseks, koodi koostamiseks ja refaktoreerimiseks, koodivigade leidmise ning parandamise abistamiseks ja README koostamise toetamiseks.

Lahendust kontrolliti Visual Studios ning funktsionaalsust testiti käsitsi.

## 🛠️ Tehnoloogiad

- C# ja .NET 10
- WPF, XAML ja MVVM
- LINQ, sündmused ja Async / Await
- JSON ja XML
- SQL Server Express LocalDB
- ADO.NET ja Entity Framework Core
- Dependency Injection
- SOLID ja DDD
- Git ja GitHub