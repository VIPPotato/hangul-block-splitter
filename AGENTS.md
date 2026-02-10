# Repository Guidelines

## Project Structure & Module Organization
- Root contains one WinForms app targeting `.NET 8`:
  - `HangulBlockSplitter.WinForms.csproj` and `HangulBlockSplitter.sln`
  - `Program.cs` (startup/entry point)
  - `MainForm.cs` (UI layout, events, accessibility behavior)
  - `HangulSplitter.cs` (Hangul decomposition logic and options model)
- Build outputs are in `bin/` and `obj/` and should not be edited manually.
- Keep new feature code close to existing responsibilities (UI in `MainForm.cs`, text logic in `HangulSplitter.cs`), or split into new files when a class grows too large.

## Build, Test, and Development Commands
- `dotnet restore`  
  Restores NuGet packages.
- `dotnet build HangulBlockSplitter.sln -c Release`  
  Produces release binaries and validates compilation.
- `dotnet run --project .\HangulBlockSplitter.WinForms.csproj`  
  Runs the app locally for manual verification.
- `dotnet clean`  
  Clears build artifacts when troubleshooting local state.

## Coding Style & Naming Conventions
- Language: C# with nullable reference types enabled (`<Nullable>enable</Nullable>`).
- Use 4-space indentation and standard .NET brace style.
- Naming:
  - Types/methods/properties: `PascalCase`
  - Private fields: `_camelCase` (example: `_inputTextBox`)
  - Local variables/parameters: `camelCase`
- Keep UI accessibility metadata explicit (`AccessibleName`, `AccessibleDescription`) for user-facing controls.
- Prefer small, focused methods; move reusable logic out of form code-behind.

## Testing Guidelines
- No automated test project exists yet; validate changes by:
  - Building in `Release`
  - Running the app and checking key flows (split, copy, clear, option toggles, keyboard navigation)
- If adding tests, use a separate project (for example, `HangulBlockSplitter.Tests`) and name tests as `MethodName_Condition_ExpectedResult`.

## Commit & Pull Request Guidelines
- This repository currently has no commit history; use Conventional Commit style from the start:
  - `feat: add batch split option`
  - `fix: handle mixed whitespace in splitter`
- PRs should include:
  - What changed and why
  - Manual test steps and results
  - Screenshots/GIFs for UI changes (especially accessibility-impacting updates)
  - Linked issue/task when applicable
