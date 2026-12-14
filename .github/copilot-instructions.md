# Copilot Instructions

## General Guidelines
- Use clean, simple code with no inline comments.
- Avoid boilerplate and duplicate or unnecessary files.
- Apply changes only to the requested area.
- Keep implementations simple, clean, readable, human-written, and consistent with existing code style. Avoid duplication, unnecessary complexity, extra files, and unrelated changes.

## Project Guidelines
- On the Approvals page, keep only the status and department dropdown filters; employees should be displayed as table rows, not an employee dropdown. The employee search box should be functional.
- Changes may be made to the page specifically requested by the user. Only modify the specifically requested page and avoid blind or unrelated code changes; inspect the existing implementation before applying targeted fixes.
- Clearance should be implemented to match the existing Configuration and Clearance forms. Approval work remains backend-only unless the user explicitly requests desktop changes. For the clearance feature, modify only backend files: DTOs, interfaces, services, controllers, and Program.cs registration. Do not modify desktop/forms, entities, migrations, or unrelated code. Use simple existing project patterns, no inline comments, no unnecessary operations or complexity, and stop after backend clearance implementation.

## API Interface Guidelines
- For API interfaces and services, prefer simple explicit constructor injection and straightforward async methods. Avoid CancellationToken parameters, unnecessary abstractions, AsNoTracking, advanced syntax, and unused complexity.

## Configuration Guidelines
- For the Configuration page, prefer simple human-written WinForms code, default controls, no decorative theme styling, no inline comments, no tables or search for Approval/Clearance settings, and keep changes limited to the two Configuration files when possible.
