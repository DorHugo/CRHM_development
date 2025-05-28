# Samen beslissen
# Integratieproject 1 2024 - 2025
## CRMH solutions

Dit is het eindproject van 2024 - 2025. Hierbij is de opdracht om een platform te maken waarop organisaties burgerpanels kunnen aanmaken
en beheren. Dit project wordt gemaakt door de groep CRMH solutions.

---

## Inhoudsopgave

- [Installatie](#installatie)
- [Configuratie](#configuratie)
- [Gebruik](#gebruik)
- [Ontwikkeling](#ontwikkeling)

---

## Installatie

Volg deze stappen om het project lokaal op te zetten.

### Vereisten

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Node.js](https://nodejs.org/)
- Een postgres database
- redis server
- API keys

### Stappen

1. Clone de repository:
   ```bash
   git clone https://gitlab.com/kdg-ti/integratieproject-1/202425/21_crmh-solutions/development
   cd development
    ```
2. Installeer backend dependencies:
   ```bash
   dotnet restore
   ```

3. Installeer frontend dependencies:
   ```bash
   cd BurgerPanelUI-MVC/ClientApp
   npm i
   ```
   3.1 In uitzonderlijke gevallen moet npm ci gedaan worden om het werkende te laten krijgen.
4. Zorg dat de database draait en configureer de connectiestring (zie [Configuratie](#configuratie)).


5. Start de applicatie:
   ```bash
   dotnet run
   ```

   ## Configuratie

### Connectiestring instellen

1. Gebruik **User Secrets** voor lokale ontwikkeling:
   ```bash
   dotnet user-secrets set "ConnectionStrings:BurgerPanelDbContextConnection" "Data Source=burgerpanel.db" --project BurgerPanelUI-MVC"
   ```
   voor de productie server moet je kijken in discord of het rechtstreeks aan Robbe Van Mele of Christoph Van Damme vragen

2. Voor productie, stel een environment variable in op de server:
   ```bash
   export ConnectionStrings__DefaultConnection="[CONNECTIONSTRING]"
   ```
   de exacte command moet je aan Christoph Van Damme vragen

### Andere instellingen

- Voeg API-keys of andere gevoelige data toe via User Secrets of environment variables.
- Pas `appsettings.json` aan voor niet-gevoelige configuratie.
- Voor de api keys zelf moet je bij Robbe Van Mele zijn
- Redis server installeren kan je doen via deze link: https://redis.io/blog/install-redis-windows-11/
---

## Gebruik

### API Endpoints

- momenteel geen Endpoints aanwezig

### Frontend

Als jullie een frontend hebben, beschrijf hier hoe je deze kunt gebruiken. Bijvoorbeeld:
- Open `http://localhost:5000` in je browser.
- Log in met de demo-account: `Test@gmail.com` / `Test_123!`.

---

## Ontwikkeling

### Code Stijl

- Gebruik \[C# Coding Guidelines](https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/coding-style/coding-conventions).
- Formatteer code met `dotnet format` of via de optie reformat and cleanup in rider.

### Tests

Voer unit tests uit met:
```bash
dotnet test
```
momenteel niet aanwezig!

### Pull Requests

1. Fork de repository.
2. Maak een nieuwe branch: `git checkout -b feature/naam-van-feature`.
3. Commit je wijzigingen: `git commit -m "Voeg nieuwe feature toe"`.
4. Push naar de branch: `git push origin feature/naam-van-feature`.
5. Dien een pull request in.

---

## Team

- **Christoph Van Damme**: Project Manager + deployment
- **Robbe Van Mele**: Full Stack Developer + Data & AI
- **Maxime Blondeel**: Scrum Master + backend
- **Hugo Dor**: Frontend Developer

---

## Contact

Heb je vragen of suggesties? Neem contact op met:

- \[Christoph Van Damme](mailto:christoph.vandamme@student.kdg.be)
- \[Robbe Van Mele](mailto:robbe.vanmele@student.kdg.be)
