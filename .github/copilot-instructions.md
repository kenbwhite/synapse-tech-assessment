
# Copilot Instructions for synapse-tech-assessment

## Project Overview
- This is a C# console utility for extracting structured DME (Durable Medical Equipment) data from unstructured physician notes and posting it to an external API.
- Main logic is in `SignalBooster_Original.cs` (namespace: `Synapse.SignalBoosterExample`).
- The project is intentionally minimal and monolithic for refactoring assessment purposes.

## Key Files & Data Flow
- `SignalBooster_Original.cs`: Reads a note from `physician_note.txt`, parses for device type, mask, add-ons, qualifiers, and provider, then serializes to JSON and POSTs to `https://alert-api.com/DrExtract`.
- Input: `physician_note.txt` (or fallback string if missing)
- Output: JSON POST to external API (no local output)
- Example output structure: see `expected_output1.json`.

## Build & Run
- Build: `dotnet build synapse-tech-assessment.sln`
- Run: `dotnet run --project SignalBooster.csproj`
- No external dependencies beyond .NET SDK (System.Text.Json is used for serialization)


## Patterns & Conventions
- All extraction logic is currently in `Main`. Refactoring into methods/classes is encouraged.
- Uses `System.Text.Json` for serialization (no Newtonsoft.Json).
- Nullable reference types are enabled; use `string?` for nullable strings.
- Minimal error handling; exceptions are caught and fallback values are used.
- No logging or unit tests by default—add these as part of improvements.
- **For unit tests, use MSTest as the test framework and Shouldly for assertions instead of Assert. Do not use xUnit.**

## Refactoring Guidance
- Extract parsing, serialization, and HTTP logic into separate methods/classes for testability.
- Add logging (e.g., `Console.WriteLine` or a logging framework) for key steps and errors.
- Write unit tests for parsing and extraction logic (see `expected_output1.json` for test data).
- Maintain compatibility with the current input/output contract.

## Example: Parsing Pattern
```csharp
if (x.Contains("CPAP", StringComparison.OrdinalIgnoreCase)) d = "CPAP";
else if (x.Contains("oxygen", StringComparison.OrdinalIgnoreCase)) d = "Oxygen Tank";
```

## Stretch Goals
- Support LLM-based extraction, multiple input formats, or configurable endpoints as described in the assignment.

---
For more context, see the assignment in `.github/copilot-instructions.md` and `README.md`.
