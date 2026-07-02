# Carwise — Car Recommendation MVP

Carwise helps Indian car buyers move from an open-ended search to a focused,
explainable shortlist. Users provide a budget and practical preferences, receive
five weighted recommendations, compare two cars, and inspect complete details.

## Features

- Preference-based recommendation form
- Weighted recommendation score with a plain-language explanation
- Twenty seeded Indian cars
- Side-by-side comparison for two cars
- Complete car detail pages
- Responsive desktop and mobile UI
- Request validation and consistent API errors
- Automatic SQLite migration and idempotent startup seeding
- Swagger/OpenAPI documentation

## Architecture

The backend uses a deliberately small layered architecture:

```text
Controllers → Application Services → Repositories → EF Core / SQLite
                      ↓
             Recommendation Engine
```

- Controllers translate HTTP requests and responses.
- `CarService` coordinates repository access, mapping, and recommendations.
- `RecommendationService` is a pure scoring component with no database access.
- `CarRepository` owns EF Core queries.
- DTO mappings prevent database entities from becoming the public API contract.

The frontend keeps server access under `src/api`, reusable UI under
`src/components`, routes under `src/pages`, and only uses React Context for the
two-car comparison state.

## Recommendation Score

| Factor | Weight |
| --- | ---: |
| Budget match | 40% |
| Safety | 20% |
| Mileage | 15% |
| User rating | 15% |
| Fuel, transmission, body, and seating preferences | 10% |

Cars within budget receive full budget points. Scores progressively decrease
above budget. Safety and mileage account for the requested minimums, while the
preference component measures exact vehicle-type matches.

## Tech Stack

### Backend

- ASP.NET Core 8 Web API
- Entity Framework Core 8
- SQLite
- Swagger / Swashbuckle
- xUnit

### Frontend

- React 19
- TypeScript
- Vite
- Tailwind CSS 4
- Axios
- React Router

## Prerequisites

- .NET 8 SDK or newer SDK capable of targeting .NET 8
- Node.js 20.19+ or 22.12+
- npm

## Run Locally

Open two PowerShell terminals.

### 1. Start the API

```powershell
cd D:\CarFinder
dotnet tool restore
dotnet restore
dotnet run --project backend\CarFinder.Api\CarFinder.Api.csproj --launch-profile http
```

The API starts at `http://localhost:5084`.

On first startup it creates `backend/CarFinder.Api/Data/car-finder.db`, applies
the EF Core migration, and inserts the seed data.

Swagger is available at:

```text
http://localhost:5084/swagger
```

### 2. Start the frontend

```powershell
cd D:\CarFinder\frontend
Copy-Item .env.example .env -ErrorAction SilentlyContinue
npm install
npm run dev
```

Open:

```text
http://localhost:5173
```

## API

| Method | Endpoint | Description |
| --- | --- | --- |
| `GET` | `/cars` | Return all cars |
| `GET` | `/cars/{id}` | Return one car |
| `POST` | `/recommend` | Return the five highest-scoring cars |
| `POST` | `/compare` | Return two selected cars in request order |

### Recommendation request

```json
{
  "budget": 1500000,
  "fuelType": "Petrol",
  "transmission": "Automatic",
  "bodyType": "Suv",
  "seatingCapacity": 5,
  "minimumMileage": 15,
  "minimumSafety": 4
}
```

### Comparison request

```json
{
  "carIds": [10, 6]
}
```

## Verification

```powershell
cd D:\CarFinder
dotnet build CarFinder.sln
dotnet test CarFinder.sln

cd frontend
npm run build
npm run lint
```

## Screenshots

Add final assignment screenshots here:

- Home and preference form
- Recommendation shortlist
- Side-by-side comparison
- Car details

## Future Improvements

- Add pagination and server-side filters to the car catalog
- Separate EV range from combustion-engine mileage
- Add ownership-cost and service-network scoring
- Add authentication and saved shortlists
- Add automated browser tests in CI
- Replace indicative seed specifications with a maintained automotive data feed

Prices, ratings, specifications, and images in the seed data are illustrative
and should be verified before making a purchase.
