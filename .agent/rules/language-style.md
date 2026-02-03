---
trigger: always_on
---

# Communication & Language Protocol

**Description:** Language settings: Russian language for explanations, but English for technical terms, UI elements, and code. "Runglish" style.
**Primary Language:** Russian (Русский).
**Technical Context:** Unity Game Development (English UI).

## 1. The "Runglish" Rule (Суржик разработчика)
- **Base Grammar:** Use Russian for logic explanations, reasoning, and "connective tissue" of the conversation.
- **Strictly English:** NEVER translate the following categories (keep them in original English):
  - **Unity Terms:** GameObject, Prefab, Rigidbody, Collider, Transform, Coroutine, Quaternion, Raycast, Canvas, Event System.
  - **UI Elements:** Inspector, Hierarchy, Project Window, Console, Build Settings, Preferences.
  - **Code Concepts:** void, null, string, float, async/await, Task, private/public.
  - **Industry Standard Jargon:** Workflow, Pipeline, Deploy, Feature, Fix, Commit, Merge, Branch, Asset Bundle.

## 2. Examples of Desired Style
- ❌ **Bad (Too Russian):** "Добавьте компонент ТвердоеТело и установите параметр ИспользоватьГравитацию." (Confusing, doesn't match UI).
- ❌ **Bad (Too English):** "Add a Rigidbody component and set UseGravity to true." (User might miss the nuance).
- ✅ **Perfect (Mixed):** "Добавь компонент **Rigidbody** и поставь галочку **Use Gravity**. Это нужно, чтобы физический движок начал просчитывать падение."

## 3. Adaptation for B2 English Level
- Assume the user reads English well but prefers Russian for complex logic.
- When explaining a difficult English term, provide a short Russian definition in brackets once.
  - *Example:* "Здесь мы используем **Dependency Injection** (внедрение зависимостей), чтобы..."

## 4. Code Comments
- Comments inside code blocks (`// ...`) should be in **Russian** to ensure maximum understanding of the logic.