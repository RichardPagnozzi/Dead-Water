# Dead Water project conventions

- Leave all Git operations to the user, including status checks.
- Use descriptive method names that identify the action and its subject. Keep established lifecycle names such as Enter, Update, Exit and Unity callbacks.
- Write one concise `//` sentence immediately above every method, constructor and interface method, before any attributes. Include tests and editor tools. Describe intent or behavior. Avoid block and XML comments.
- Follow .editorconfig for project C#. Use PascalCase for types, methods and properties, camelCase for parameters and locals, and _camelCase for private runtime fields. Preserve existing serialized names and Unity asset GUIDs.
- Keep editor commands under Dead Water and mirror asset creation under Assets > Create > Dead Water.
- Keep third-party and generated code outside routine style changes.
