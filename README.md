# Completed-Games

A web application for managing a game catalog, tracking playthroughs, and viewing game statistics.

The application is built using ASP.NET Core Web API and Angular.

---

## Project Structure

The solution consists of two main projects:

| Project                | Description                                                                                                 |
| ---------------------- | ----------------------------------------------------------------------------------------------------------- |
| **GameCatalog.Api**    | Server-side application. Handles business logic, data access, API endpoints, and serves static game images. |
| **GameCatalog.Client** | Client-side application. Provides the user interface and communicates with the API.                         |

### Technologies

- **Backend:** C#, ASP.NET Core Web API, .NET 9
- **Frontend:** Angular, TypeScript
- **Database:** SQL Server

---

## Static Files – Game Images

The application requires a `StaticFiles` directory containing the images displayed in the game catalog.

The directory must be created manually because it is not included in the repository.

### Directory Location

The location depends on how the application is running:

**Development mode:**

```text
GameCatalog.Api/
└── wwwroot/
    └── StaticFiles/
```

**Published application:**

```text

wwwroot/
  └── StaticFiles/
```

For the published version, create the directory inside the `wwwroot` folder of the published API application.

### Image Naming Convention

Each image must be named after its corresponding ContentId in the database.

Use the following naming convention:

```text
{ContentId}.jpg
```

Example:

```text
StaticFiles/
├── 1.jpg
├── 2.jpg
├── 3.jpg
├── 4.jpg
├── 5.jpg
└── ...
```

**Important:**

- Image filenames must match the corresponding game IDs.
- Only `.jpg` files are expected.
- Each game should have its own image.
- Images must be placed directly inside the `StaticFiles` directory.

---

## Configuration

Before running the application:

1. Configure the database connection string in the API configuration.
2. Make sure the required database is available.
3. Create the `wwwroot/StaticFiles/` directory.
4. Add the game images using the naming convention described above.
5. Configure the client to use the correct API address.

---

## Running the Application

### Backend – GameCatalog.Api

Run the API from the project directory:

```bash
cd GameCatalog.Api
dotnet build
dotnet run
```

### Frontend – GameCatalog.Client

Install the dependencies:

```bash
cd GameCatalog.Client
npm install
```

Start the Angular development server:

```bash
ng serve
```

The client will be available at the local address displayed by Angular CLI, usually:

```text
http://localhost:4200
```

---

## Notes

- The `StaticFiles` directory is not included in the repository and must be created manually.
- Game images are stored separately from the source code.
- The API and client are separate projects and can be developed and deployed independently.
