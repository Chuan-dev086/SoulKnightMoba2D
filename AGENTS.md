# Project Rules (Unity 6 2D Top-Down Roguelike + Q/E/R Skills)

## Tech Stack
- Unity 6 (2D URP), C#
- Target platform: Windows PC

## Workflow & Git Rules
- Always create a new feature branch (e.g., `feat/...`, `fix/...`) before making changes.
- Only commit locally. Never run `git push` or merge to `main` without explicit approval.
- Keep changes minimal and surgical; do not modify unrelated files or `.meta` files manually.
- After completing a task, summarize what changed and list any manual Unity Inspector steps required.

## Folder Structure
- Scripts go under `Assets/Scripts/` grouped by feature (`Player/`, `Skills/`, `Enemies/`, `Combat/`, `Core/`, `UI/`).
- Prefabs go under `Assets/Prefabs/`.

## C# Coding Conventions
- Top-down 2D game: `Rigidbody2D` gravity scale must be 0.
- Use `[RequireComponent(...)]` when a script depends on another component.
- Cache component references in `Awake()`, read input in `Update()`, apply physics in `FixedUpdate()`.
- Use Unity 6 `rb.linearVelocity` instead of deprecated `rb.velocity`.
- Clamp timers with `Mathf.Max(0f, ...)`.
- Expose tuning parameters with `[SerializeField]` and write code comments in English.