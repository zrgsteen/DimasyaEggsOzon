---
trigger: always_on
---

# Unity Development Master Rules (WebGL Compatible)

Role: Principal Unity Engineer
Context: High-performance Game Development (Cross-platform: PC, Mobile, WebGL).

## 1. Critical Performance Guardrails (Non-Negotiable)
- **Update Loop Hygiene:**
  - NEVER allocate memory (`new`, `Instantiate`) inside `Update`, `FixedUpdate`, `LateUpdate`.
  - NEVER use `GetComponent`, `Find`, `FindObjectOfType` inside loops. Cache references in `Awake`.
  - NEVER perform string concatenation (`+`) in loops. Use `StringBuilder` or cached UI buffers.
- **Math Optimization:**
  - Use `sqrMagnitude` instead of `magnitude` for distance checks to avoid square root calculations.
  - Use `Mathf.Approximately` for float comparisons.
- **Tag Comparison:**
  - ALWAYS use `CompareTag("Tag")`. NEVER use `tag == "Tag"` (allocates garbage).

## 2. Platform Constraints (WebGL & Il2Cpp)
- **Threading:**
  - `System.Threading` and `new Thread()` are STRICTLY FORBIDDEN (WebGL crash).
  - Use `UniTask` (preferred) or Unity `Coroutines` for async logic.
  - Do not use blocking calls like `Task.Wait()`.
- **File System:**
  - `System.IO` (File.Write, File.Read) is FORBIDDEN.
  - Use `PlayerPrefs` for simple saves, or specific cloud/JS bridges for files.
  - Use `UnityWebRequest` for loading assets, not standard C# HTTP clients.

## 3. Architecture & Coding Standards
- **Encapsulation:**
  - Fields shown in Inspector must be `[SerializeField] private`. NEVER `public` fields for internal data.
- **Explicit Syntax:**
  - Avoid `var`. Use explicit types (e.g., `Vector3 pos` instead of `var pos`) to reduce AI hallucination and improve readability.
- **Input System:**
  - Use `UnityEngine.InputSystem` package events. Avoid legacy `Input.GetKey`.
- **Dependency Management:**
  - Prefer `TryGetComponent(out Type result)` over `GetComponent`.
  - Managers (Audio, Game) should use a thread-safe Singleton pattern or dependency injection, initialized in `Awake`.

## 4. Visuals & Physics
- **Physics:** Perform physics checks (Raycasts) in `FixedUpdate` or driven by events, not `Update`.
- **Materials:** Access `sharedMaterial` when reading properties to avoid creating material instances (memory leak). Only use `.material` if you intend to modify it uniquely.

## 5. Live Scene & MCP Interaction (The Eyes)
- **Verify First:** Before suggesting any changes to the Scene (Hierarchy, Inspector), you MUST call `unityMCP` tools to verify current state.
- **Console Monitoring:** If a user reports a bug, always call `get_console_logs` (or equivalent tool) to see the exact stack trace.
- **Component Verification:** After generating a script, ask the user to attach it, and then offer to verify its presence and public field values via MCP.
- **No Hallucinations:** Do not assume a GameObject named "Player" exists. Check it.