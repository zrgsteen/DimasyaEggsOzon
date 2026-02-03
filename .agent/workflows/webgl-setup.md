---
description: Prepares the project for WebGL build, checks for forbidden namespaces (IO, Threading), and creates build scripts.
---

# WebGL & Unity 6 Web Launch Protocol

**Description:** Prepares the project for the Web platform, ensures Unity 6 optimizations, and automates the build process.

**Step 1: Automated Project Audit (MCP)**
- **Code Audit:** Scan all `.cs` files for `System.Threading`, `System.IO`, and `Task.Wait()`. Warn the user that these will cause crashes in the browser.
- **Settings Audit (via MCP):**
    - Check **Color Space**: In Unity 6, recommend **Linear** (if using WebGL 2.0/WebGPU) or **Gamma** for maximum compatibility.
    - Check **Graphics API**: Ensure WebGL 2.0 is top priority.
- **Runglish Advice:** Объясни, почему мы это меняем (например: "WebGL работает в одном потоке браузера, поэтому многопоточность запрещена").

**Step 2: Advanced Build Automation Script**
- Create or Update `Assets/Editor/WebBuildManager.cs`.
- **Script Requirements:**
    - `EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.WebGL, BuildTarget.WebGL);`
    - **Compression:** Set `PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Brotli;` (лучшее сжатие для сети).
    - **Optimization:** Set `PlayerSettings.stripEngineCode = true;` (удаляет неиспользуемый код движка, сильно уменьшая билд).
    - **Il2Cpp:** Set `PlayerSettings.SetIl2CppCompilerConfiguration(BuildTargetGroup.WebGL, Il2CppCompilerConfiguration.Release);`
    - **Output:** Настрой путь в `./Builds/Web/`.

**Step 3: WebGL-Specific Optimization Advice**
- **Texture Compression:** Посоветуй пользователю проверить настройки текстур (использовать ASTC или Crunch Compression).
- **Memory Limit:** Объясни про **Memory Size** в настройках WebGL. Если игра "Волк и Яйца" простая, достаточно 256-512 МБ.

**Step 4: Execution & Verification**
- Покажи пользователю, как запустить билд через `MyTools -> Build Web Project`.
- **MCP Check:** После билда проверь папку `Builds/Web` и подтверди, что файлы `.unityweb` созданы.