# CSharpBasico2

This project is being developed as part of the "Avanade - Back-end com .NET e IA" bootcamp by DIO.

## Overview

The project demonstrates fundamental concepts of C# and .NET, including:

- Object-oriented programming with classes such as `Pessoa`, `Curso`, and `Vendas`
- File reading and writing (TXT and JSON)
- Exception handling
- Collections (Queue, Stack, Dictionary)
- Tuples and deconstruction
- Date and time manipulation
- Currency and percentage formatting
- JSON serialization using `Newtonsoft.Json`

## Structure

Each class is organized in its own file under the `Models` directory to improve code readability and maintainability.

### Main Features

- Registering and listing students in a course
- Formatting and displaying monetary and percentage values
- Handling dates, times, and culture-specific formats
- Reading from and writing to text and JSON files
- Demonstrating usage of collections (queue, stack, dictionary)
- Error handling with try/catch/finally blocks
- Serializing and deserializing sales data to/from JSON

## Requirements

- .NET 9.0 SDK
- Newtonsoft.Json NuGet package

## How to Run

1. Clone the repository.
2. Restore dependencies:  
   `dotnet restore`
3. Build the project:  
   `dotnet build`
4. Run the application:  
   `dotnet run`

---