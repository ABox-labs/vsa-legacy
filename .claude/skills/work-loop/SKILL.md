---
name: work-loop
description: Start a role of the work loop of this repository (orchestrator, worker, merger) in the Claude desktop app. Use it when the user asks to start a run, to orchestrate a block of work with worker sessions, or names one of these roles.
argument-hint: orchestrator | worker | merger
---

# Work loop

This skill starts one role of the work loop. All files of the work loop are in this folder (`.claude/skills/work-loop/`), and they travel with the repository:

| File | Content |
|---|---|
| `SKILL.md` | The start of a role, and the tool names of the Claude desktop app |
| `workflow.md` | The flow, the terms, the general rules, the state line |
| `roles/orchestrator.md`, `roles/worker.md`, `roles/reviewer.md`, `roles/merger.md` | The rules of each role |

This file holds no rule. The rules are in `workflow.md` and `roles/`. The gates, the code guidelines and the build are documents of the repository: `docs/testing.md`, `docs/code.md`, `docs/build.md`.

The role is the argument: `$ARGUMENTS`. If it is empty, the role is `orchestrator`.

## Step 1: read the rules of the role

| Role | Read, in this order |
|---|---|
| `orchestrator` | `AGENTS.md`, `workflow.md`, `roles/orchestrator.md`, `docs/testing.md`. Then `roles/worker.md`, `roles/reviewer.md` and `roles/merger.md`, because you give work to those roles |
| `worker` | The `Rules:` line of the task text |
| `merger` | The `Rules:` line of the lane message |

Read them on the trunk branch, not on `main`. If the folder of the session is not on the trunk, use `git show origin/<trunk>:<path>`.

## Step 2: do the role

Follow the role file. The orchestrator starts with the section "The files and the tools of a run", then makes the implementation plan with the user.

The payload of a run (its goal, its plan, its decisions, its limits) is in the run folder. It is never in this skill or in the role files.

## The tools of the Claude desktop app

The role files do not name tools. These are the tools for this app. Load a tool with `ToolSearch` if its schema is not loaded.

| Need | Tool |
|---|---|
| Start a worker or the merger | `mcp__ccd_session__start_session` with `initiation: user_asked`, `context: fresh`, `model: opus`, `use_worktree: true` and the task text as the brief. It works only in a turn that a user message started |
| Start a session in another turn | The skill `core:spawn`, if it is installed. Then set the model with `mcp__ccd_session_mgmt__set_session_model` |
| Send a message to a session | `mcp__ccd_session_mgmt__send_message` to the `local_…` id. A worker and the merger send to the id of the `Reply to` line. Send it alone, with no other tool call in the same message |
| Read what a session does | `mcp__ccd_session_mgmt__list_events` |
| Review agent | The `Agent` tool with `model: opus`. Confirm a round with `SendMessage` to the same agent id |
| The 5-minute timer | `CronCreate`. Delete it with `CronDelete` at the end of the run |
| Keep the machine awake | `mcp__ccd_host__request_keep_awake` |
| Archive a session | `mcp__ccd_session_mgmt__set_remote_control` with `false`, then `mcp__ccd_session_mgmt__archive_session`, each in its own call |

- Never start a worker, a merger, a review agent or a subagent with the model Fable.
- If a tool refuses an action (for example a merge or an archive), do the other work first. Then tell the user which action waits.

## The run folder

Make the run folder outside the repository, beside the clone: `<parent of the clone>/runs/<date>-<name>/`. Give its files the names of `roles/orchestrator.md`.
