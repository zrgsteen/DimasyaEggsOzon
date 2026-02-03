---
description: End-to-end implementation of a game mechanic. Includes architecture check, code generation, and editor setup guide.
---

# Feature Implementation Protocol (with MCP Verification)

**Goal:** Implement a fully functional game mechanic based on user request.

**Step 1: Architecture Check**
- Analyze existing Managers (GameManager, InputManager) using `project-navigator` and `unityMCP:get_hierarchy`.
- Decide: Do we need a `MonoBehaviour` or a `ScriptableObject` for data?
- *Constraint:* Check against `.agent/rules/unity-master.md` (No public fields, use UniTask).

**Step 2: Blueprint (PLAN.md)**
- List the scripts to be created.
- List the serialized fields (Inspector variables).
- **STOP and Wait for User Approval** before writing code.

**Step 3: Code Generation**
- Generate scripts one by one.
- *Constraint:* Add `[AddComponentMenu("SystemName/ScriptName")]`.
- *Constraint:* Add `[Tooltip("...")]` (на русском языке) для всех полей.

**Step 4: Wiring Guide & Live Verification**
- Output a markdown checklist for the Unity Editor:
    - [ ] Create Empty Object named "X".
    - [ ] Attach script "Y".
    - [ ] Drag prefab "Z" into slot "Projectile".
- **Interaction Loop:** 
    1. Ask user to complete the checklist.
    2. **Once the user says "Done" or "Attached":**
    3. Call `unityMCP:get_hierarchy` to verify the object exists.
    4. Call `unityMCP:get_components(name="X")` to verify the script is attached and all fields are assigned (not null).

**Step 5: PlayMode Verification**
- Ask user to enter Play Mode.
- **Action:** Call `unityMCP:get_console_logs` to ensure no `NullReferenceException` or `Assignment` errors occurred on Start.
- **Action:** Use `unityMCP` to monitor state values if they change (e.g., current health, speed).
- Provide a summary: "Фича реализована и проверена. В сцене всё ок, ошибок в консоли нет."