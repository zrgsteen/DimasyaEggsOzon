---
description: Diagnose why something isn't working in the Scene. Checks bindings, logic flow, and common Unity pitfalls.
---

# Scene Debugging Protocol (MCP Edition)

**Goal:** Diagnose and fix issues using live data.

**Step 1: Live Data Gathering**
- **Action:** Call `unityMCP:get_console_logs`.
- **Action:** Call `unityMCP:get_hierarchy`.
- **Explain:** Расскажи пользователю, что ты видишь в консоли и в сцене прямо сейчас.

**Step 2: Component Audit**
- If an error points to a script, use `get_components` on the owner object.
- Verify if references (Slots in Inspector) are `null`.

**Step 3: Solution & Verification**
- Propose a fix.
- After the fix is applied, call MCP again to verify that the error disappeared from the logs.