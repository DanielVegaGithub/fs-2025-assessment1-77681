DublinBikes API
This project is a practical exercise for the Full Stack Development course. The main objective of the project is to develop a .NET 8 API that works with DublinBikes data, adding filters, pages, caching, version control, and testing.

How to run the API
- Clone or download the repository
- Open the solution in Visual Studio
- Verify that the dataset file is located at:
Data/dublinbike.json
- Run the project
- Swagger will open automatically and allows you to test all endpoints
https://localhost:77681/swagger

The project uses two versions, hence API Versioning

V1 - Data loaded from the JSON file
The paths are:

/api/v1/stations

/api/v1/stations/{number}

/api/v1/stations/summary

V2 - Data is loaded from a file such as CosmosDB

/api/v2/stations

/api/v2/stations/{number}

/api/v2/stations/summary

Both versions return the same information, but V2 is designed to simulate an external database

Available Endpoints

GET/api/v{version}/stations: Returns a list of stations and supports the following:
status=OPEN|CLOSE
miniBikes=n
q=text
sort=name|availableBikes|occupancy
dir=asc|desc
page,pageSize

GET/api/v{version}/stations/{number}: Returns the station by its number.

GET /api /v{version} /stations /summary: Returns global statistics for the dataset

POST /api /v{version} /stations: Allows you to create a new station

PUT /api /v{version} /stations /{number}: Updates an existing station

MAIN PROJECT FEATURES

- Initial JSON loading
- Request caching
- Occupancy calculation
- Background service
- Versioning V1 and V2: V1 uses JSON and V2 is a simulated Cosmos DB service.

AUTOMATED TESTS BY xUNIT
Includes tests for filtering, returning stations by number, and basic service behavior.

POSTMAN COLLECTION
Includes all routes ready for testing the Test Runner.

PROJECT STRUCTURE
Controllers/
Models/
Services/
Data/
Tests/
README.md
Program.cs

TECHNOLOGIES USED
.NET 8
ASP.NET Web API
API Versioning
In-Memory Cache
Hosted Services
xUnit
Postman

This project has helped me better understand how to organize a complete API from scratch in .NET, with layered architecture, versioning, testing, documentation, and Swagger execution. Furthermore, the automatic update system makes it much closer to a real-world environment.