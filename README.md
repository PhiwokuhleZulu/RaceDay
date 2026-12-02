# RaceDay

**Module:** PROG6212 — Programming 2B  

**YouTube Link:** 

**GitHub Link:** https://github.com/EMGPSD/prog6212-group-2-2026-poe-final-st10434114-zulu.git

**Project:** Portfolio of Evidence (PoE) — Final Summative Submission  

**Tech Stack:** ASP.NET Core 10.0 (Web API & MVC), Entity Framework Core, SQL Server, Azure Blob Storage, Docker, GitHub Actions  

---
## 1. System Overview & Architecture

**RaceDay** is a full-stack, cloud-integrated event management platform designed for the South African road running, cycling, and walking community. It replaces fragmented spreadsheets and manual entry forms with a centralized digital hub where race directors manage races and athletes discover events, register, and track verified results.

---
## 2 User Roles

### The Event Organiser
- **Dashboard**: View hosted event totals, upcoming schedules, and live enrolment metrics.
- **Event Management**: Create, edit, and delete events, including uploading event banner images that are stored in Azure Blob Storage.
- **Category Configuration**: Define distance and age brackets per event.
- **Enrolment and Result Capturing**: View participant rosters and record official finish times and placements after races.
### The Participant
- **Race Discovery**: Browse and fileter upcoming races (`Run`, `Walk`, `Cycle`)
- **Race Enrolment**: View the event details, banners, and categories, and enrol in events.
- **Enrolment and Results Tracking**: View active race entries and official finish times
- **Profile Management**: Manage account details and upload personal profile pictures via Azure Blob Storage.

---
## 3. Prerequisites and Local Setup
### Prerequisites
- .NET 10.0
- SQL Server/LocalDB
- Docker Desktop
- Azure Storage Account
#### Step 1: Azure Blob Storage Setup
- Create a Storage Account in the Azure Portal
- Create a public container named `event-images`(with public access level set to blob)
- Open `RaceDay/appsettings.json` and configure your connection strings:
  
  ```
    {
    "ConnectionStrings": {
      "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=RaceDayDB;Trusted_Connection=True;TrustServerCertificate=True"
    },
    "AzureStorage": {
      "ConnectionString": "<YOUR_AZURE_STORAGE_CONNECTION_STRING>",
      "ContainerName": "event-images"
    }
    }
  ```
#### Step 2: Apply Database Migrations
Run the EF Core migration to build RaceDayDB in SQL Server:

```
  dotnet ef database update --project RaceDay/RaceDay.API.csproj
```
#### Step 3: Run Locally 
Run both RaceDay.API and RaceDay.Web in Visual Studio by pressing `F5`.

---
## 4. Docker Containerization (`RaceDay.Web`)
RaceDay.Web includes a Dockerfile

1. Ensure `RaceDay.API` is running at `http://localhost:5094`
2. Navigate to the `RacDay.Web` directory and build the Docker image:
   
   ```
     cd RaceDay.Web
     docker build -t raceday-web .
   ```
3. Run the container on port `8080`:
   
   ```
     docker run -p 8080:8080 --add-host=host.docker.internal:host-gateway -e ApiSettings__BaseUrl="[http://host.docker.internal:5094/](http://host.docker.internal:5094/)" raceday-web
   ```
4. Open `http://localhost:8080` in your browser to access the containerized application

---
## 5. CI/CD Pipeline 

Every push to the main branch triggers the GitHub Actions workflow, which restores dependencies and compiles both RaceDay.API and RaceDay.Web, and executes all xUnit automated tests.

### CI/CD Passing Workflow Screenshot
<img width="2940" height="1912" alt="image" src="https://github.com/user-attachments/assets/d6cf6959-a140-4f74-8879-6ad99f4d9fa2" />

---
## 6. References and AI Disclosure
- **Module Lecture Material**
- **Microsoft Documentation:** [ASP.NET Core 10.0 Documentation](https://learn.microsoft.com/en-us/aspnet/core/) — Official guidance on ASP.NET Core MVC, Web API controllers, session state, and routing. 
- **Entity Framework Core:** [Entity Framework Core Documentation](https://learn.microsoft.com/en-us/ef/core/) — Code-First database modeling, migrations, and SQL Server integration. 
- **Azure Blob Storage:** [Azure.Storage.Blobs SDK for .NET](https://learn.microsoft.com/en-us/azure/storage/blobs/storage-quickstart-blobs-dotnet) — Cloud container configuration and `BlobServiceClient` file uploads. 
- **Docker Documentation:** [Containerize a .NET Application](https://learn.microsoft.com/en-us/dotnet/core/docker/build-container) — Multi-stage `Dockerfile` configuration for ASP.NET Core runtime environments.
- **AI Assistance:** Google Gemini was used during development for architectural planning and debugging assistance.
