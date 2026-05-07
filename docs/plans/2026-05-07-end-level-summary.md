# End-Level Summary Implementation Plan

> **For Claude:** REQUIRED SUB-SKILL: Use superpowers:executing-plans to implement this plan task-by-task.

**Goal:** Set up the starter repository for a R.E.P.O. BepInEx mod that will show end-of-level summary stats.

**Architecture:** Start with documentation and repository hygiene before adding runtime code. The initial setup should describe the BepInEx/r2modman/Thunderstore assumptions, define the tracked stats, and keep generated build/package artifacts out of Git.

**Tech Stack:** C#, BepInEx 5 or compatible R.E.P.O. loader target, Harmony patching, r2modman, Thunderstore-style packaging.

---

### Task 1: Repository Ignore Rules

**Files:**
- Create: `.gitignore`

**Step 1: Create `.gitignore`**

Add ignore rules for:

```gitignore
# Build output
bin/
obj/
Build/
build/
dist/
release/
artifacts/

# IDE and editor files
.vs/
.vscode/
.idea/
*.user
*.suo
*.userosscache
*.sln.docstates

# C# / .NET
TestResults/
*.nupkg
*.snupkg
*.pdb

# Unity / BepInEx local runtime files
BepInEx/core/
BepInEx/cache/
BepInEx/config/
BepInEx/LogOutput.log
BepInEx/interop/
doorstop_config.ini
winhttp.dll

# r2modman / Thunderstore local artifacts
profile/
profiles/
plugins/
manifest.json.bak
*.zip

# OS files
.DS_Store
Thumbs.db
desktop.ini
```

**Step 2: Review ignored paths**

Run: `git status --short`

Expected: `.gitignore` is untracked or modified, and no generated local artifacts are accidentally included.

**Step 3: Commit**

```bash
git add .gitignore
git commit -m "chore: add repository gitignore"
```

---

### Task 2: README Starter Documentation

**Files:**
- Create: `README.md`

**Step 1: Create `README.md`**

Add concise documentation with:

```markdown
# REPO EndScreen

REPO EndScreen is a planned BepInEx mod for R.E.P.O. that adds an end-of-level summary screen for team and per-player performance.

## Planned Stats

- Damage done to enemies per player
- Enemies killed per player
- Valuables extracted per player once reliable attribution is verified
- Value lost per player from damaged valuables/items
- Deaths per player
- Damage taken per player
- Total valuables count
- Time spent in level

## Design Rules

- Track only stats backed by reliable game events or state.
- Do not guess player attribution when the game does not expose it.
- Show unsupported or team-only stats explicitly during development.
- Fail visibly during development when required hooks cannot be found.

## Modding Target

- Game: R.E.P.O.
- Loader: BepInEx
- Manager: r2modman
- Package style: Thunderstore-compatible modpack/mod package

## Development Status

This repository is currently in starter setup. Runtime hooks and UI implementation still need to be added.
```

**Step 2: Review README**

Run: `Get-Content README.md`

Expected: README clearly states the mod goal, target environment, planned stats, and attribution rules.

**Step 3: Commit**

```bash
git add README.md
git commit -m "docs: add starter readme"
```

---

### Task 3: Packaging Notes

**Files:**
- Modify: `README.md`

**Step 1: Add packaging section**

Append a short section:

```markdown
## r2modman / Thunderstore Notes

When packaging begins, the release archive should include the plugin DLL, `manifest.json`, `README.md`, and `icon.png` if publishing through Thunderstore-compatible tooling.

Do not commit local r2modman profile folders or copied game/BepInEx runtime files.
```

**Step 2: Review**

Run: `Get-Content README.md`

Expected: README contains a clear packaging note without claiming a working release exists.

**Step 3: Commit**

```bash
git add README.md
git commit -m "docs: add packaging notes"
```

---

### Task 4: Post-Change Review

**Files:**
- Review: `.gitignore`
- Review: `README.md`

**Step 1: Check status**

Run: `git status --short`

Expected: clean working tree.

**Step 2: Review against requirements**

Confirm:

- Requirement completeness: README and `.gitignore` exist and match the requested mod direction.
- Correctness: Stats match the approved list, including value lost instead of item damage.
- Side effects: Ignore rules do not hide likely source files.
- Performance impact: none; documentation/setup only.
- Security considerations: local runtime/profile files are ignored.
- Maintainability: README documents attribution rules and avoids unsupported claims.
