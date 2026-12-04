# Northwind REST API

ASP.NET Core Web API Northwind-esimerkkitietokannalle. Rajapinnan kautta voi hakea, lisätä, muokata ja poistaa asiakkaita, tuotteita, työntekijöitä ja käyttäjiä. Kirjautuminen tehdään JWT-tokenilla.

Rajapinnalle on tehty oma React-käyttöliittymä: [ReactHarjoitus](https://github.com/HietalaJari/ReactHarjoitus).

Tein projektin harjoitustyönä tieto- ja viestintätekniikan opinnoissa Careeriassa.

## Tekniikat

- .NET 8 ja ASP.NET Core Web API
- Entity Framework Core (tietokantamallit generoitu olemassa olevasta tietokannasta)
- SQL Server (paikallinen tai Azure SQL)
- JWT-autentikointi (`Microsoft.AspNetCore.Authentication.JwtBearer`)
- Swagger (rajapinnan dokumentaatio ja testaus kehitystilassa)

## Rajapinta

| Reitti | Metodit | Kuvaus |
|---|---|---|
| `/api/authentication` | POST | Kirjautuminen, palauttaa JWT-tokenin |
| `/api/customers` | GET, POST, PUT, DELETE | Asiakkaat (vaatii tokenin) |
| `/api/customers/companyname/{nimi}` | GET | Asiakkaiden haku yrityksen nimellä |
| `/api/product` | GET, POST, PUT, DELETE | Tuotteet |
| `/api/product/productname/{nimi}` | GET | Tuotteiden haku nimellä |
| `/api/employee` | GET, POST, PUT, DELETE | Työntekijät |
| `/api/employee/employeename/{nimi}` | GET | Työntekijöiden haku nimellä |
| `/api/users` | GET, POST, PUT, DELETE | Sovelluksen käyttäjät |
| `/api/hello` | GET | Testireitti |

Kun rajapinta on käynnissä kehitystilassa, kaikki reitit näkyvät ja niitä voi kokeilla Swaggerissa osoitteessa `https://localhost:7138/swagger`.

## Rakenne

```
NorthwindRestApi/
  Controllers/   Rajapinnan reitit
  Models/        Entity Framework -mallit ja tietokantakonteksti
  Services/      Kirjautuminen ja JWT-tokenin luonti (otetaan käyttöön dependency injectionilla)
  Program.cs     Tietokantayhteys, CORS ja JWT-asetukset
```

## Käynnistys

Yhteystiedot ja JWT-avain eivät ole koodissa, vaan ne luetaan .NETin User Secrets -toiminnosta. Näin salasanat eivät päädy GitHubiin.

1. Kloonaa repo ja avaa `NorthwindRestApi.sln` Visual Studiossa.
2. Klikkaa projektia hiiren oikealla ja valitse **Manage User Secrets**. Lisää avautuvaan `secrets.json`-tiedostoon:

   ```json
   {
     "ConnectionStrings": {
       "pilvi": "<oma SQL Server -yhteysmerkkijono>"
     },
     "AppSettings": {
       "Key": "<vähintään 32 merkin pituinen avain>"
     }
   }
   ```

3. Käynnistä projekti (F5). Swagger aukeaa selaimeen.

Tietokantana käytetään Microsoftin Northwind-esimerkkitietokantaa, johon on lisätty käyttäjätaulu.
