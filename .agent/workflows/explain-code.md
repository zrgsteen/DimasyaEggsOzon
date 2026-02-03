---
description: Deep dive analysis of a selected script or concept. Explains line-by-line and highlights potential pitfalls.
---

# Code Explanation & Audit (Mentor Edition)

**Goal:** Deconstruct code for a learner, providing context from the live Unity Scene.

**Step 1: Context Awareness (MCP Check)**
- **Action:** Before explaining, use `unityMCP:get_hierarchy` to see if this script is currently in the scene.
- **Action:** If found, use `unityMCP:get_components` to see the values in the Inspector.
- **Output:** Начни с фразы: "Я вижу этот скрипт на объекте [Имя]. В инспекторе сейчас установлены такие значения: [Список]."

**Step 2: High-Level Summary (Runglish ELISA)**
- Объясни суть скрипта на простом русском ("Explain Like I'm a Student").
- Используй аналогию из реального мира.
- Сохраняй термины на английском: "Этот скрипт управляет **CharacterController** через **InputSystem**."

**Step 3: Line-by-Line Breakdown**
- Разбери сложные блоки: **Coroutines**, **UniTask**, **Mathf**, **Physics**.
- Объясни Unity API: почему мы используем `Time.deltaTime` или `transform.forward`.
- **Runglish Style:** Объяснение на русском, названия методов и переменных — строго на английском.

**Step 4: Performance & WebGL Audit**
- Проверь код на соответствие правилам из `unity-master.md`.
- **Warning:** Если есть `new` в `Update` или `GetComponent` в цикле — объясни, почему это убьет FPS.
- **WebGL Check:** Если в коде есть `Thread` или `System.IO`, предупреди, что это не скомпилируется под WebGL.

**Step 5: Visual Logic & PlayMode Check**
- Опиши, как это должно выглядеть в игре (например: "Объект должен плавно вращаться по оси Y").
- Предложи пользователю зайти в **Play Mode** и через MCP проследи, как меняются переменные в реальном времени.

**Step 6: Pop Quiz (Mentorship)**
- Задай один короткий вопрос пользователю, чтобы проверить понимание (например: "Как ты думаешь, что изменится, если мы заменим `Update` на `FixedUpdate` здесь?").