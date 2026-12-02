
# Packet-Sniffers
We're gonna sniff your packets bro.


## Earbud Explorer
Earbud Explorer is a website that allows users to search, filter,
and explore earbuds based on their brands, prices, and features.


## Project Documentation

- [Project Proposal](Documents/Project_Proposal.pdf)
- [UML Class Diagram](Documents/UML_Diagram.pdf)


## Features

- Search earbuds by name.
- Filter earbuds by brand and features.
- View individual earbud details.
- Dynamically load earbud data using AJAX.
- REST API for managing earbuds, brands, and features.
- User registration and authentication.
- Admin authorization for modifying earbud data.
- Custom login, registration, and account management pages.
- Password recovery pages.
- Light mode, dark mode, and automatic system theme detection.
- Responsive blue and white website design.


## Technologies Used

- C#
- ASP.NET Core MVC
- .NET 10
- Entity Framework Core
- SQLite
- ASP.NET Core Identity
- HTML/CSS
- JavaScript
- AJAX
- Bootstrap
- REST API


## Generating Database and Running Website

Make sure you're in the root directory for this project
when you run these commands.

Restore the required packages:

```bash
dotnet restore
```

Install the Entity Framework CLI tool if not already installed:

```bash
dotnet tool install --global dotnet-ef --version "10.*"
```

Drop the database if it's already created:

```bash
dotnet ef database update
```

Generate and update the database:

```bash
dotnet ef database update
```

Build the project:

```bash
dotnet build
```

Run the website:

```bash
dotnet watch
```


## Authentication

ASP.NET Core Identity is used to manage user accounts
and authentication.

The Identity pages were scaffolded to allow customization
of their appearance and functionality.

Users can register, log in, log out, manage their account,
and change their password.

Admin authorization is required to create, update,
and delete earbuds through the API.

Password recovery and email verification require
a configured email service.


## Website Themes

The website supports three theme settings:

- Light Mode
- Dark Mode
- System Default

System Default automatically matches the user's
operating system appearance.

Theme preferences are stored locally in the browser.
Theme colors are managed using CSS variables in site.css.


## REST API

| Method | Endpoint | Purpose |
|---|---|---|
| GET | /api/earbuds | Retrieve all earbuds |
| GET | /api/earbuds/{id} | Retrieve a specific earbud |
| POST | /api/earbuds | Create an earbud |
| PUT | /api/earbuds/{id} | Update an earbud |
| DELETE | /api/earbuds/{id} | Delete an earbud |

POST, PUT, and DELETE requests require admin authorization.


## Our Packages

| Package | Version | Purpose |
|---|---|---|
| DotNetEnv | 3.2.0 | Loads environment variables from a .env file |
| Microsoft.AspNetCore.Diagnostics.EntityFrameworkCore | 10.0.13 | Provides database error pages and diagnostics |
| Microsoft.AspNetCore.Identity.EntityFrameworkCore | 10.0.13 | Integrates ASP.NET Core Identity with Entity Framework Core |
| Microsoft.AspNetCore.Identity.UI | 10.0.13 | Provides authentication and account management UI |
| Microsoft.EntityFrameworkCore.Design | 10.0.14 | Provides design-time tools for Entity Framework Core |
| Microsoft.EntityFrameworkCore.Sqlite | 10.0.14 | Enables SQLite database support |
| Microsoft.EntityFrameworkCore.Tools | 10.0.14 | Provides tools for database migrations and updates |
| Microsoft.VisualStudio.Web.CodeGeneration.Design | 10.x | Provides scaffolding tools for ASP.NET Core pages |


## Development Tools

| Tool | Purpose |
|---|---|
| dotnet-ef | Manages database migrations and updates |
| dotnet-aspnet-codegenerator | Scaffolds ASP.NET Core Identity pages |
| Visual Studio Code | Development environment |
| Git/GitHub | Version control and collaboration |


## AI Disclosure

Our team used ChatGPT to review our proposal against the project requirements and improve the organization and clarity of our ideas. It helped us better understand how to structure our data model, including the many-to-many relationship between earbuds and features, and how our planned functionality connects to the project requirements. Our team will review, understand, and be responsible for all final design and implementation decisions.