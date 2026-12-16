\# SSE Tutorials



A collection of practical exercises and implementations from the Software Service Engineering course.



\## Tutorial 01 – Calculator



A C# calculator developed using Test-Driven Development (TDD), xUnit, and Moq.



\### Features

\- Multiplication and division of floating-point numbers.

\- Division by zero returns `double.NaN`.

\- Writes calculation results through a file-writer abstraction.

\- Uses `IResultWriter` to separate calculation logic from file operations.

\- Uses Moq to simulate file-writing failures, such as an `IOException`.



\### Concepts Practised

\- Unit testing with xUnit

\- Test-Driven Development (Red – Green – Refactor)

\- Mock objects with Moq

\- Interfaces and dependency injection

\- Exception testing

\- Separation of concerns



\### Technology

\- C#

\- .NET 10

\- xUnit

\- Moq



\## Run the Tests



From the repository root:



```bash

dotnet test Calculator/Calculator.slnx

```



\## Repository Structure



```text

SSE-Tutorials/

├── Calculator/

│   ├── Calculator.slnx

│   └── Calculator.Tests/

│       ├── Calculator.Tests.csproj

│       └── CalculatorTests.cs

├── Calculatorr/

│   ├── Calculator.cs

│   ├── Calculator.csproj

│   ├── FileResultWriter.cs

│   └── IResultWriter.cs

├── .gitignore

└── README.md

```



More tutorials and implementations will be added as the course progresses.



\*This repository contains my own implementations and learning notes, not the course's original teaching materials.\*

