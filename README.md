# SSE Tutorials

A collection of practical exercises, implementations, and learning outcomes from the **Software Service Engineering (SSE)** course at TU Chemnitz.

This repository documents my progress throughout the course. Each tutorial is organised in its own directory and contains the corresponding implementation, tests, and supporting files.

## Tutorials

### Tutorial 01 – Calculator

A C# calculator developed using **Test-Driven Development (TDD)**, xUnit, and Moq.

**Features**
- Multiplication and division of floating-point numbers.
- Division by zero returns `double.NaN`.
- Writes calculation results through a file-writer abstraction.
- Uses `IResultWriter` to separate calculation logic from file operations.
- Uses Moq to simulate file-writing failures, such as an `IOException`.

**Concepts Practised**
- Unit testing with xUnit
- Test-Driven Development (Red – Green – Refactor)
- Mock objects with Moq
- Interfaces and dependency injection
- Exception testing
- Separation of concerns

**Technology**
- C#
- .NET 10
- xUnit
- Moq

---

## Running the Tests

Run the tests for an individual tutorial from the repository root.

**Tutorial 01**
```bash
dotnet test Tutorial-01/Calculator.slnx
```

As more tutorials are added, their respective test commands will be documented here.

## Repository Structure

```text
SSE-Tutorials/
├── Tutorial-01/
│   ├── Calculator.slnx
│   ├── CalculatorApp/
│   │   ├── Calculator.cs
│   │   ├── Calculator.csproj
│   │   ├── FileResultWriter.cs
│   │   └── IResultWriter.cs
│   └── Calculator.Tests/
│       ├── Calculator.Tests.csproj
│       └── CalculatorTests.cs
│
├── Tutorial-02/              # Added as the course progresses
│
├── Tutorial-03/              # Added as the course progresses
│
├── .gitignore
└── README.md
```

## Repository Organisation

- Each tutorial has its own directory (`Tutorial-01`, `Tutorial-02`, etc.).
- Implementation and test projects are kept separate where applicable.
- Each tutorial can have its own solution file and dependencies.
- The root README provides an overview of completed tutorials and instructions for running their tests.

## Progress

| Tutorial | Topic | Status |
|---|---|---|
| Tutorial 01 | Calculator, TDD, xUnit and Moq | Completed |
| Tutorial 02 | To be added | Pending |
| Tutorial 03 | To be added | Pending |

---

*This repository contains my own implementations and learning notes. It does not contain the course's original teaching materials.*