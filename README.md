# Tournaments and Games API


This repository contains a .NET 8 Web API for managing tournaments and their associated games. The application is built using a clean, layered architecture and provides comprehensive CRUD (Create, Read, Update, Delete) functionality for both tournaments and games.

## Architecture

The solution is structured into three distinct projects, promoting separation of concerns and maintainability:

*   **`Tournament.Api`**: The presentation layer. This is an ASP.NET Core Web API project that exposes the RESTful endpoints. It handles HTTP requests, routes them to the appropriate controllers, and manages API-level concerns like Swagger documentation and JSON serialization.
*   **`Tournament.Core`**: The domain layer. This project contains the core business logic, including entities (`TournamentDetails`, `Game`), Data Transfer Objects (DTOs), and repository interfaces (`IUnitOfWork`, `ITournamentRepository`, `IGameRepository`). It is the heart of the application and has no dependencies on data access or presentation layers.
*   **`Tournament.Data`**: The infrastructure layer. This project is responsible for data persistence. It implements the repository interfaces defined in `Tournament.Core` using Entity Framework Core. It also contains the `TournamentContext`, database migrations, and data seeding logic.

## Features

*   **Full CRUD for Tournaments**: Create, retrieve, update, and delete tournament details.
*   **Full CRUD for Games**: Create, retrieve, update, and delete games associated with tournaments.
*   **Data Seeding**: Automatically populates the database with sample tournament data on startup.
*   **Sorting & Filtering**: Endpoints support sorting by various fields (e.g., `title`, `startDate`) and filtering (e.g., including games in tournament results).
*   **Partial Updates**: Supports `HTTP PATCH` for partial resource updates using `JsonPatch`.
*   **Layered Architecture**: Clean separation between API, Core (business logic), and Data layers.
*   **Unit of Work Pattern**: Ensures that multiple repository operations are handled in a single transaction.
*   **AutoMapper**: Simplifies mapping between database entities and DTOs.
*   **Swagger/OpenAPI Integration**: Provides interactive API documentation for easy testing and exploration of endpoints.

## Technologies Used

*   .NET 8
*   ASP.NET Core Web API
*   Entity Framework Core 8
*   SQL Server (via LocalDB)
*   AutoMapper
*   Swagger (Swashbuckle)
*   Newtonsoft.Json (for JSON Patch support)

## Getting Started

Follow these instructions to get a copy of the project up and running on your local machine.

### Prerequisites

*   [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
*   Visual Studio 2022 or a code editor of your choice.
*   SQL Server Express LocalDB (usually installed with Visual Studio).

### Installation & Setup

1.  **Clone the repository:**
    ```sh
    git clone https://github.com/nowaxial/tournamentsandgamesindividualprojectapilexicon.git
    cd tournamentsandgamesindividualprojectapilexicon
    ```

2.  **Configure the database:**
    The connection string is located in `Tournament.Api/appsettings.json`. The default configuration uses SQL Server LocalDB and should work out-of-the-box with a standard Visual Studio installation.
    ```json
    "ConnectionStrings": {
      "TournamentContext": "Server=(localdb)\\mssqllocaldb;Database=TournamentAndGamesDB;Trusted_Connection=True;MultipleActiveResultSets=true"
    }
    ```

3.  **Run the application:**
    You can run the project either through Visual Studio (by setting `Tournament.Api` as the startup project and pressing F5) or by using the .NET CLI:
    ```sh
    cd Tournament.Api
    dotnet run
    ```
    The application will automatically apply database migrations and seed the database with initial data upon startup.

4.  **Access the API:**
    Once the application is running, you can access the Swagger UI to explore and interact with the API endpoints. By default, it is available at:
    *   HTTP: `http://localhost:5049/swagger`
    *   HTTPS: `https://localhost:7277/swagger`

## API Endpoints

### TournamentDetails Controller (`/api/TournamentDetails`)

| Method   | Endpoint          | Description                                                                                                     |
| :------- | :---------------- | :-------------------------------------------------------------------------------------------------------------- |
| `GET`    | `/`               | Gets all tournaments. Query params: `includeGames` (bool), `sortField` (string), `ascending` (bool).            |
| `GET`    | `/{id}`           | Gets a specific tournament by its ID.                                                                           |
| `POST`   | `/`               | Creates a new tournament.                                                                                       |
| `PUT`    | `/{id}`           | Updates an existing tournament. The entire tournament object must be provided.                                  |
| `PATCH`  | `/{id}`           | Partially updates an existing tournament using a JSON Patch document.                                           |
| `DELETE` | `/{id}`           | Deletes a tournament and its associated games.                                                                  |

### Games Controller (`/api/Games`)

| Method   | Endpoint          | Description                                                                                                     |
| :------- | :---------------- | :-------------------------------------------------------------------------------------------------------------- |
| `GET`    | `/`               | Gets all games. Query params: `sortField` (e.g., "title", "time"), `ascending` (bool).                           |
| `GET`    | `/{id}`           | Gets a specific game by its ID.                                                                                 |
| `GET`    | `/title/{title}`  | Gets all games matching a specific title.                                                                       |
| `POST`   | `/`               | Creates a new game.                                                                                             |
| `PUT`    | `/{id}`           | Updates an existing game. The entire game object must be provided.                                              |
| `PATCH`  | `/{id}`           | Partially updates an existing game using a JSON Patch document.                                                 |
| `DELETE` | `/{id}`           | Deletes a game.                                                                                                 |
