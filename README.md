# Ejercicio2_ControlFarmacia

A C# console application that manages the registration, validation, and persistence of critical medication lots stored in a hospital pharmacy, applying custom domain exceptions, development assertions, and JSON serialization.

---

## Author

**Alejandro Salas León**  
Computer Engineering Student — 4th Semester

---

## Language & Technology

- **Language:** C#
- **Framework:** .NET Framework / .NET Core
- **IDE:** Visual Studio
- **Libraries:** `System.Text.Json`, `System.IO`, `System.Diagnostics`

---

## Purpose

This project was developed as a final exam exercise for a Programming course in the Computer Engineering program. The goal was to demonstrate understanding of the following concepts:

- Custom domain exception creation and handling
- Development-time invariant validation using `Debug.Assert`
- Object serialization and deserialization using JSON format
- Structured error handling with `try-catch-finally` blocks
- Console color management for visual feedback

---

## What the Application Does

The application simulates the medication lot control system of a hospital pharmacy. It registers medication batches, enforces stock validation rules, saves the data to a local JSON file, and recovers it back into memory — all while handling errors in a structured and color-coded way.

### Core Features

**1. Custom Domain Exception**  
A specialized exception called `StockMedicamentoInvalidoException` is thrown whenever the stock value entered is below 0 or above the maximum limit of 5,000 units per lot. It stores the invalid stock value in a read-only property called `StockIngresado` so it can be displayed in the error message.

**2. Development Assertion (Invariant Check)**  
Inside the parameterized constructor of the `Medicamento` class, a `Debug.Assert` verifies that the lot code (`CodigoLote`) is never null or empty. This acts as a safeguard during development to catch logical errors early.

**3. JSON Serialization (Save to Disk)**  
A valid medication object is serialized into JSON format using `System.Text.Json` with the `WriteIndented = true` option, producing a clean and readable output. The result is saved to a local file called `lote_medicamento.json`.

**4. JSON Deserialization (Read from Disk)**  
The application reads the saved JSON file, reconstructs the `Medicamento` object in memory, and prints all its properties to the console. This entire operation runs inside a `try-catch-finally` block to handle I/O and format errors gracefully.

**5. Color-Coded Console Output**  
The console uses different colors to clearly communicate the type of event:
- 🔴 **Red** — domain exception captured (invalid stock)
- 🟢 **Green** — successful serialization and file save
- 🔵 **Cyan** — successful data restoration from disk

---

## Project Structure

```
Ejercicio2_ControlFarmacia/
│
├── StockMedicamentoInvalidoException.cs   # Custom domain exception with StockIngresado property
├── Medicamento.cs                         # Domain model with validation and Debug.Assert
└── Program.cs                             # Main flow with the 3 test scenarios
```

### StockMedicamentoInvalidoException.cs
Custom exception that inherits from `Exception`:
- `StockIngresado` — read-only property storing the invalid stock value that triggered the error
- Constructor passes a descriptive message to the base `Exception` class

### Medicamento.cs (Model)
Represents a medication lot with the following properties:
- `CodigoLote` — batch code (string)
- `NombreMedicamento` — medication name (string)
- `UnidadesStock` — units in stock (int, must be between 0 and 5,000)
- `Laboratorio` — manufacturer lab (string)

Includes a default (empty) constructor required by the JSON deserializer, and a parameterized constructor that enforces the stock business rule and runs the `Debug.Assert` invariant check.

### Program.cs (Main Flow)
Runs the 3 test scenarios in sequence:
- **Test 1** — attempts to register a medication with an invalid stock value
- **Test 2** — registers a valid medication and saves it as a formatted JSON file
- **Test 3** — reads the JSON file and reconstructs the medication object in memory

---

## Test Scenario (PRU-FARM-002)

| Step | Action | Input Data | Expected Console Output |
|------|--------|------------|------------------------|
| 1 | Register with invalid stock | Stock: 8500 | 🔴 Red — `[EXCEPCIÓN CAPTURADA]`: stock error message + invalid value |
| 2 | Register valid lot + serialize | Stock: 1500 | 🟢 Green — file path + formatted JSON + `[FINALLY]` message |
| 3 | Deserialize from disk | Existing JSON file | 🔵 Cyan — all 4 properties printed + `[FINALLY]` message |
