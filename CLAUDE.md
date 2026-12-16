# Unity Project - Spec-Driven Workflow

## Reference Documents
- **Project rules (always apply):** @RULES.md
- **Project setup:** `ProjectSetup.md`. Read and follow this file **only** when I ask you to create/set up a new project, or when part of the base structure is missing (folders, scenes, layers, sorting layers, `.asmdef`).

If an instruction I give in the chat contradicts these files, the chat instruction wins. If something in this file contradicts `RULES.md`, tell me before acting.

## Required Workflow
1. **Spec First:** NEVER create scripts or change scenes/prefabs directly without first writing a technical spec in `Docs/Specs/Active/<feature_name>.md` and waiting for my explicit approval. Unless I say a spec is not needed.
2. **Inspect First:** Before writing any spec, inspect the current scene (`manage_scene`) and the `Assets/_Project/` folder (`manage_asset`) to reuse existing prefabs, tags, layers, sorting layers and ScriptableObjects. If the base structure from `ProjectSetup.md` does not exist, tell me before continuing.
3. **Spec Sections:** Every spec must contain:
   - **C# Architecture:** Scripts, interfaces, events and `ScriptableObjects`, with each file's path (`Assets/_Project/Scripts/Runtime/<Feature>/`) and namespace (`MyGame.<Feature>`).
   - **Scene Plan (MCP):** The exact list of `GameObjects`, components, serialized Inspector values and prefabs to be created/changed via MCP, including which hierarchy group (`--- GAMEPLAY ---`, `--- UI ---`, etc.) each object goes in.
   - **Names and Folders:** Every new asset follows the naming and folder conventions in `RULES.md` (e.g. `SO_Upgrade_Speed` in `Assets/_Project/Data/`, `P_Enemy_Slime` in `Assets/_Project/Prefabs/Enemies/`).
4. **Archive the Spec:** Once the spec is approved and fully implemented (scripts compile, `read_console` has no errors, scene/prefab changes are done), move it from `Docs/Specs/Active/` to `Docs/Specs/Archived/`. Never delete a spec. If the implementation differed from the spec, update the spec before archiving so it records what was actually built.

## Critical Engine Rules (Avoid MCP Failures)
- **No YAML Editing:** NEVER edit `.unity`, `.prefab` or `.meta` files directly as text. All hierarchy and Inspector changes must be made only through the `unity-mcp` tools.
- **Compilation Sync:** After creating or changing `.cs` scripts, wait for compilation to finish and check `read_console` before trying to add the script as a component to a `GameObject`.
- **Data-Driven:** Use `ScriptableObjects` for configuration (stats, weapons, waves, economy). The classes go in `Assets/_Project/Scripts/Runtime/Data/` and the `.asset` files in `Assets/_Project/Data/`, created via MCP.
- **Runtime Objects:** Objects instantiated at runtime are children of `_Dynamic` and use object pooling when spawned often.
- **Security:** Never read or expose `.env` files or local credentials.
