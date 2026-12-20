# AGENTS.md

Instructions for AI coding agents (and humans) that work in this repository. This file is an index: each topic has one home document in `docs/`, and this file gives only the pointer. This file is model-agnostic: do not add tool-specific files such as `CLAUDE.md`. The only exception is the skill folder `.claude/skills/work-loop/`: it holds the work loop (the flow, the rules of each role, and the tool names of the Claude desktop app). The files of that folder are not documents of `docs/`.

## Project

Umpire: a framework and a rule engine that check the architecture of an app. Its first architecture pack is VSA (Vertical Slice Architecture). The repository has the base infrastructure, the scaffolding and the architecture rules, for use as the start of new projects. The reference apps are in the consumer repos (`docs/consumers.md`). Umpire is a working name.

## Work

| Topic | Document |
|---|---|
| The flow of the work, the lanes, the general rules, the state line | `.claude/skills/work-loop/workflow.md` |
| The rules of each role: orchestrator, worker, review agent, merger | `.claude/skills/work-loop/roles/orchestrator.md`, `.claude/skills/work-loop/roles/worker.md`, `.claude/skills/work-loop/roles/reviewer.md`, `.claude/skills/work-loop/roles/merger.md` |
| The code guidelines for each change | `docs/code.md` |
| The pseudocode notation for snippets of a concept | `docs/pseudocode.md` |
| The gates, their commands and results, the kind of a new test | `docs/testing.md` |
| The check groups and what each trigger starts | `docs/checks.md` |
| Build output, `Umpire.slnx`, source mode, more than one session on one machine | `docs/build.md` |
| Test projects, fixtures, the local feed, the helpers of `tests/Shared` | `docs/test-projects.md` |

## Code

| Topic | Document |
|---|---|
| The terms | `docs/vocabulary.md` |
| Each path of the repository, the groups and their references, the shipped files | `docs/framework-layout.md` |
| The kinds of block and their entries | `docs/blocks.md` |
| Modules, slices, requests between modules, the roots of an app | `docs/slice-layout.md` |
| The app class, `AppBuilder<TApp>`, the hosts, the `Composer`, modules, settings, open generics | `docs/composition.md` |
| The message bus, pipelines, handlers, validators and hooks | `docs/handler-pipeline.md` |
| Presenters, views and scopes | `docs/presenter-events.md` |
| Persistence, tags, the JsInterop plugin | `docs/persistence.md`, `docs/tags.md`, `docs/js-interop.md` |
| Unity limits and the rules for the `netstandard2.0` projects | `docs/unity.md` |

## Check system

| Topic | Document |
|---|---|
| The requirements of each design decision, the runtime targets | `docs/requirements.md` |
| The definition API, binding, block folders, the checks of an app, `State/`, the engine codes | `docs/architecture-engine.md` |
| The engine app: jobs, operations, fact sources, how to add an operation or a job | `docs/engine-app.md` |
| The check model, and the files and records of `State/` | `docs/check-model.md`, `docs/data-model.md` |
| The rules, the code rules, how to add a rule | `docs/architecture-rules.md` |
| A pack variant of an app | `docs/pack-variants.md` |
| The findings of the T3 work | `docs/t3-findings.md` |

## Release and tools

| Topic | Document |
|---|---|
| Releases, the packages of an app, the consumer repos | `docs/consumers.md` |
| The first app, and the `umpire` tool with its templates | `docs/getting-started.md`, `docs/scaffolding.md` |

## Rules for each change

Follow `docs/code.md`.
