# GradeBook by iXluda-Tech

A modern, robust, and extensible GradeBook application built with .NET 8. This project demonstrates advanced C# features, clean architecture, and multiple storage strategies.

## 🚀 Overview

The **GradeBook** application allows educators and students to track academic performance. It supports both in-memory tracking for volatile sessions and disk-based persistence for long-term storage.

## ✨ Features

- **Multi-Storage Support**: Choose between `InMemoryBook` for speed or `DiskBook` for persistence.
- **Advanced Statistics**: Automatically calculates average, highest, and lowest grades, along with letter grade assignments (A-F).
- **Modern C# 12/13**: Leverages the latest language features:
  - **Primary Constructors**: Concise class definitions.
  - **Collection Expressions**: Simplified list initializations.
  - **File-scoped Namespaces**: Reduced indentation and cleaner files.
  - **Top-level Statements**: Streamlined entry point in `Program.cs`.
  - **Pattern Matching**: Elegant logic for grade calculation.
- **Robust Error Handling**: Validation for grade ranges (0-100) and resilient input parsing.
- **Event-driven Architecture**: Decoupled notification system when grades are added.

## 🛠️ Usage

### Installation

1. Ensure you have the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) installed.
2. Clone the repository:
   ```bash
   git clone https://github.com/iXludaTech/gradebook.git
   ```
3. Navigate to the project directory:
   ```bash
   cd gradebook
   ```

### Running the Application

To start the application, use the `dotnet run` command from the root or the source directory:

```bash
dotnet run --project src/GradeBook
```

You can optionally pass a name for your gradebook:

```bash
dotnet run --project src/GradeBook -- "Mathematics 101"
```

### Adding Grades

Follow the on-screen prompts:
- Enter a numeric grade (0.0 to 100.0).
- Press `q` to finish and view the statistics.

### Running Tests

We maintain high code quality with a comprehensive suite of XUnit tests:

```bash
dotnet test
```

## 🏗️ Architecture

The project follows SOLID principles:
- **`IBook`**: The contract for all gradebook implementations.
- **`Book`**: An abstract base class providing shared functionality like statistic printing.
- **`NamedObject`**: A base class for any entity with a name.
- **`Statistics`**: A specialized class for encapsulating statistical calculations.

## 📄 License

Copyright © 2026 iXluda-Tech. All rights reserved.

---

*Built with ❤️ by [iXluda-Tech](https://github.com/iXludaTech)*
