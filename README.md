# C# REST API Automation

REST API automation testing framework built with **C#**, **NUnit**, and **HttpClient**.

## About the Project

![.NET API Tests](https://github.com/algavi5552/csharp-rest-api-automation/actions/workflows/dotnet.yml/badge.svg)

This project is a learning and practical development project focused on building REST API automation testing skills and developing a reusable API testing framework.

The project uses [JSONPlaceholder](https://jsonplaceholder.typicode.com/) as a practice REST API.

The main goal is to practice API testing, improve C# programming skills, and gradually build a maintainable test automation framework.

## Tech Stack

- **C#**
- **.NET**
- **NUnit** – test framework
- **HttpClient** – HTTP requests
- **System.Text.Json** – JSON deserialization
- **Git / GitHub** – version control

## Implemented Test Scenarios

### GET
- Retrieve a user by ID.
- Verify response status codes.
- Handle requests for non-existing users.
- Retrieve posts by user ID.
- Filter and sort posts.
- Limit the number of returned posts.
- Retrieve a post by ID.
- Handle non-existing posts.

### POST
- Create a new post.
- Verify response status code and returned data.
- Test requests with invalid-looking input data.

### PUT
- Update an existing post.
- Verify the updated resource.
- Handle requests for non-existing posts.

### PATCH
- Partially update a post.
- Verify that specified fields are updated and other fields remain available.

### DELETE
- Send delete requests.
- Verify the response status and response body.
- Check resource availability after the delete request.

## Project Structure

The project is being developed towards a reusable API automation framework.

Current components include:

- **ApiClient** – a reusable HTTP client wrapper for sending API requests.
- **UserApiTests** – NUnit tests covering user and post API operations.
- **User / Post** – models used for JSON deserialization.

## Planned Improvements

- Extend the reusable API client.
- Add support for HTTP headers and authentication.
- Improve test data management.
- Introduce reusable test setup and teardown.
- Organize the framework into separate layers.
- Add more positive and negative API test scenarios.
- Integrate test execution into CI/CD pipelines.
- Add test reporting.

## Getting Started

### Prerequisites

- .NET SDK
- Visual Studio or another C# IDE
- Git

### Run Tests

Clone the repository:

```bash
git clone https://github.com/YOUR_USERNAME/csharp-rest-api-automation.git
```

Navigate to the project directory and restore dependencies:

```bash
dotnet restore
```

Run the tests:

```bash
dotnet test
```

## Notes

JSONPlaceholder is a fake REST API used for testing and prototyping. Some operations, such as POST, PUT, PATCH, and DELETE, simulate successful responses without permanently modifying server-side data.

This project is continuously evolving as new API testing concepts and framework components are introduced.
