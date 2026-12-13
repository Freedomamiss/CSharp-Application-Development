# C# Application Development

## Overview

A collection of five C# applications originally developed
during my undergraduate Computer Information Systems program
at West Texas A&M University.

The applications were restored and functionally tested
in December 2026.

## Applications

| Application | Description | Framework |
|---|---|---|
| Gradebook Management | Course enrollments and grade management | .NET 7 |
| Question-and-Answer | User registration, questions, answers, and ownership filtering | .NET 7 |
| Contact Form | Form submission and server-side input validation | .NET 8 |
| Movie Database | Movie record creation, retrieval, editing, and deletion | .NET 8 |
| Professor and Course Management | Professor records and relational course management | .NET 8 |

## Technologies

- C#
- ASP.NET Core Razor Pages
- Entity Framework Core
- SQLite
- LINQ
- HTML, CSS, and JavaScript
- Bootstrap and jQuery
- Windows PowerShell

## Running the Applications

Navigate to the individual application directory.

Build:

    dotnet build

Run a console application:

    dotnet run

Run a web application locally:

    dotnet run --no-launch-profile --urls http://127.0.0.1:5080

Databases are initialized automatically.

## Validation Results

Testing completed December 13, 2026.

| Application | Functional and page checks passed |
|---|---:|
| Gradebook Management | 7 |
| Question-and-Answer | 10 |
| Contact Form | 5 |
| Movie Database | 7 |
| Professor and Course Management | 12 |
| Total functional and page checks | 41 |
| Compilation checks | 5 |
| Total successful checks | 46 |

These results represent targeted functional and page-access
checks rather than comprehensive automated test coverage.

## Portfolio Restoration

Restoration included database initialization, local connection
configuration, nullable-reference corrections, form validation
repairs, professor selection fixes, and removal of sensitive
contact form logging.

The original coursework remains unchanged.

## Runtime Compatibility

Original .NET 7 and .NET 8 project targets were retained.

Testing was performed using the .NET 9.0.4 runtime with
major-version runtime roll-forward.

.NET 7 is unsupported. Dependency modernization remains
future work.

## Security and Limitations

These applications are educational demonstrations intended
for local use with sample data.

Secure authentication and comprehensive authorization
have not been implemented.

The contact form validates submissions and displays confirmation
but does not persist submitted contact information.

No production databases are included.

## Third-Party Libraries

Bundled Bootstrap, jQuery, jQuery Validation, and unobtrusive
validation libraries retain their accompanying license files.
