# Signal Booster Assignment

📘 Scenario

You’ve inherited a core utility from a developer who believed in “moving fast and breaking things.” The tool reads a physician’s note, extracts relevant information about the patient’s durable medical equipment (DME) needs — such as CPAPs or oxygen tanks — and sends the structured data to an external API.

Unfortunately, this developer took minimalism to an extreme:
- All logic is packed into `Main`
- Variable names are cryptic and inconsistent
- The code includes misleading comments and unused logic
- There’s no logging, no error handling, and no unit tests

Now, it’s your responsibility to clean it up. The business needs this feature to be reliable, maintainable, and production-ready and they need it fast.


🧪 Your Mission

Refactor the provided code into something that’s understandable, testable, and maintainable. Specifically:

1. **Refactor the logic into well-named, testable methods**
   - Improve structure and readability
   - Remove redundant or dead code
   - Use clear and consistent naming

2. **Introduce logging and basic error handling**
   - Avoid swallowing exceptions
   - Log meaningful steps for observability

3. **Write at least one unit test**
   - Show how you’d test a meaningful part of the logic

4. **Replace misleading or unclear comments with helpful ones**

5. **Keep it functional**
   - Your version must still:
     - Read a physician note from a file
     - Extract structured data (device type, provider, etc.)
     - POST the data to `https://alert-api.com/DrExtract` (Not a real link)

6. **(Optional stretch goals)**
   - Replace the manual extraction logic with an LLM (e.g., OpenAI or Azure OpenAI)
   - Accept multiple input formats (e.g., JSON-wrapped notes)
   - Add configurability for file path or API endpoint
   - Support more DME device types or qualifiers

---

## What We Did (Refactor & Modernization Summary)

- Refactored all logic out of `Main` into modular, testable services (file reading, extraction, serialization, API client, processing service)
- Introduced robust logging and error handling throughout all services
- Added full dependency injection using Microsoft.Extensions.DependencyInjection
- Wrote comprehensive unit tests for all core services using MSTest and Shouldly
- Ensured all configuration is loaded from `appsettings.json`
- Achieved a clean build and test run with zero warnings
- Used **VS Code - Insiders Edition** and **GitHub Copilot** for all development and refactoring

### Future Improvements
- Would migrate this utility to a background job using **Hangfire** to process files asynchronously
- Would expose an API endpoint to allow uploading/sending files and trigger processing jobs
- Could further enhance with LLM-based extraction, more input formats, and advanced error handling
- Would also abstract out the device type so that only Oxygen Tanks would require AddOns and Liters fields, improving model clarity and extensibility

---

📄 README Requirements

Please include a short `README.md` file in your submission with the following:

- What IDE or tools you used (e.g., VS Code, Rider, Visual Studio)
- Whether you used any AI development tools (e.g., GitHub Copilot, Cursor, Cody)
- Any assumptions, limitations, or future improvements
- Instructions to run the project (if needed)
